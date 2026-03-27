namespace Enterprise.Controls
{
    partial class xctlCashDisbursementDetail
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xctlCashDisbursementDetail));
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reloadChartOfAccountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enterTotalPaymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeItemFromListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enterpriseDatasetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAccountCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemSearchLookUpEditAccountId = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.xpDataViewChartOfAccount1 = new Enterprise.Controls.InheritedControls.xpDataViewChartOfAccount();
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountClassName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountFamilyName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSortOrder = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsVisible = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountShortName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIsCashReceiptItem = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDebit = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCalcEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colCredit = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colClientId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colContactId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCustomerId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPersonnelId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProviderId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAccountName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEditAccountId = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.chartOfAccountBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.accountTransactionDetailBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.chartOfAccountTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.ChartOfAccountTableAdapter();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.colIsSelected = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDatasetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditAccountId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewChartOfAccount1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditAccountId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOfAccountBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountTransactionDetailBindingSource)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.ContextMenuStrip = this.contextMenuStrip1;
            this.gridControl1.DataMember = "AccountTransactionDetail";
            this.gridControl1.DataSource = this.enterpriseDatasetBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEditAccountId,
            this.repositoryItemCalcEdit1,
            this.repositoryItemTextEdit1,
            this.repositoryItemSearchLookUpEditAccountId});
            this.gridControl1.Size = new System.Drawing.Size(1003, 393);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDeleteItem,
            this.clearItemsToolStripMenuItem,
            this.reloadChartOfAccountsToolStripMenuItem,
            this.enterTotalPaymentToolStripMenuItem,
            this.removeItemFromListToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(212, 114);
            // 
            // toolStripDeleteItem
            // 
            this.toolStripDeleteItem.Name = "toolStripDeleteItem";
            this.toolStripDeleteItem.Size = new System.Drawing.Size(211, 22);
            this.toolStripDeleteItem.Text = "Delete Selected Item/s";
            this.toolStripDeleteItem.Click += new System.EventHandler(this.toolStripDeleteItem_Click);
            // 
            // clearItemsToolStripMenuItem
            // 
            this.clearItemsToolStripMenuItem.Name = "clearItemsToolStripMenuItem";
            this.clearItemsToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.clearItemsToolStripMenuItem.Text = "Clear Items";
            this.clearItemsToolStripMenuItem.Click += new System.EventHandler(this.clearItemsToolStripMenuItem_Click);
            // 
            // reloadChartOfAccountsToolStripMenuItem
            // 
            this.reloadChartOfAccountsToolStripMenuItem.Name = "reloadChartOfAccountsToolStripMenuItem";
            this.reloadChartOfAccountsToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.reloadChartOfAccountsToolStripMenuItem.Text = "Reload Chart Of Accounts";
            this.reloadChartOfAccountsToolStripMenuItem.Click += new System.EventHandler(this.reloadChartOfAccountsToolStripMenuItem_Click);
            // 
            // enterTotalPaymentToolStripMenuItem
            // 
            this.enterTotalPaymentToolStripMenuItem.Name = "enterTotalPaymentToolStripMenuItem";
            this.enterTotalPaymentToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.enterTotalPaymentToolStripMenuItem.Text = "Enter Total Payment";
            this.enterTotalPaymentToolStripMenuItem.Click += new System.EventHandler(this.enterTotalPaymentToolStripMenuItem_Click);
            // 
            // removeItemFromListToolStripMenuItem
            // 
            this.removeItemFromListToolStripMenuItem.Name = "removeItemFromListToolStripMenuItem";
            this.removeItemFromListToolStripMenuItem.Size = new System.Drawing.Size(211, 22);
            this.removeItemFromListToolStripMenuItem.Text = "Remove item from list";
            this.removeItemFromListToolStripMenuItem.Click += new System.EventHandler(this.removeItemFromListToolStripMenuItem_Click);
            // 
            // enterpriseDatasetBindingSource
            // 
            this.enterpriseDatasetBindingSource.DataSource = this.enterpriseDataset;
            this.enterpriseDatasetBindingSource.Position = 0;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridView1.Appearance.Empty.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView1.Appearance.Empty.BackColor2 = System.Drawing.Color.SkyBlue;
            this.gridView1.Appearance.Empty.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.Empty.Options.UseBackColor = true;
            this.gridView1.Appearance.EvenRow.BackColor = System.Drawing.Color.Linen;
            this.gridView1.Appearance.EvenRow.BackColor2 = System.Drawing.Color.AntiqueWhite;
            this.gridView1.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.gridView1.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.FilterPanel.BackColor = System.Drawing.Color.DarkOrange;
            this.gridView1.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.FilterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.FocusedRow.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupButton.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupFooter.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.GroupFooter.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.BackColor = System.Drawing.Color.RoyalBlue;
            this.gridView1.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.gridView1.Appearance.GroupPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.GroupRow.BackColor = System.Drawing.Color.Wheat;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.GroupRow.Options.UseBackColor = true;
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Orange;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.LightSlateGray;
            this.gridView1.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridView1.Appearance.HorzLine.BackColor = System.Drawing.Color.Tan;
            this.gridView1.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridView1.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.gridView1.Appearance.OddRow.Options.UseBackColor = true;
            this.gridView1.Appearance.Preview.BackColor = System.Drawing.Color.Khaki;
            this.gridView1.Appearance.Preview.BackColor2 = System.Drawing.Color.Cornsilk;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 7.5F);
            this.gridView1.Appearance.Preview.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.gridView1.Appearance.Preview.Options.UseBackColor = true;
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.gridView1.Appearance.RowSeparator.Options.UseBackColor = true;
            this.gridView1.Appearance.SelectedRow.BackColor = System.Drawing.Color.Aqua;
            this.gridView1.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.VertLine.BackColor = System.Drawing.Color.Tan;
            this.gridView1.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAccountCode,
            this.colAccountId,
            this.colDebit,
            this.colCredit,
            this.colClientId,
            this.colContactId,
            this.colCustomerId,
            this.colPersonnelId,
            this.colProviderId,
            this.colAccountName,
            this.colIsSelected});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.EnableAppearanceOddRow = true;
            this.gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.PaintStyleName = "Skin";
            this.gridView1.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gridView1_InitNewRow);
            this.gridView1.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            this.gridView1.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            this.gridView1.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.gridView1_RowUpdated);
            // 
            // colAccountCode
            // 
            this.colAccountCode.FieldName = "AccountCode";
            this.colAccountCode.Name = "colAccountCode";
            this.colAccountCode.Width = 135;
            // 
            // colAccountId
            // 
            this.colAccountId.Caption = "Account Id";
            this.colAccountId.ColumnEdit = this.repositoryItemSearchLookUpEditAccountId;
            this.colAccountId.FieldName = "AccountId";
            this.colAccountId.Name = "colAccountId";
            this.colAccountId.Visible = true;
            this.colAccountId.VisibleIndex = 0;
            this.colAccountId.Width = 88;
            // 
            // repositoryItemSearchLookUpEditAccountId
            // 
            this.repositoryItemSearchLookUpEditAccountId.AutoHeight = false;
            this.repositoryItemSearchLookUpEditAccountId.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSearchLookUpEditAccountId.DataSource = this.xpDataViewChartOfAccount1;
            this.repositoryItemSearchLookUpEditAccountId.DisplayMember = "AccountName";
            this.repositoryItemSearchLookUpEditAccountId.Name = "repositoryItemSearchLookUpEditAccountId";
            this.repositoryItemSearchLookUpEditAccountId.NullText = "...";
            this.repositoryItemSearchLookUpEditAccountId.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.repositoryItemSearchLookUpEditAccountId.ValueMember = "AccountId";
            this.repositoryItemSearchLookUpEditAccountId.EditValueChanged += new System.EventHandler(this.repositoryItemSearchLookUpEditAccountId_EditValueChanged);
            this.repositoryItemSearchLookUpEditAccountId.DoubleClick += new System.EventHandler(this.repositoryItemLookUpEditAccountId_DoubleClick);
            // 
            // xpDataViewChartOfAccount1
            // 
            this.xpDataViewChartOfAccount1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("AccountId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("AccountName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountClassName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("AccountFamilyName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("SortOrder", typeof(short)),
            new DevExpress.Xpo.DataViewProperty("IsVisible", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("AccountShortName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsCashReceiptItem", typeof(bool))});
            this.xpDataViewChartOfAccount1.session = null;
            this.xpDataViewChartOfAccount1.Sorting.AddRange(new DevExpress.Xpo.SortProperty[] {
            new DevExpress.Xpo.SortProperty("[AccountName]", DevExpress.Xpo.DB.SortingDirection.Ascending)});
            this.xpDataViewChartOfAccount1.WhereClause = null;
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.DetailTip.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.Empty.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.EvenRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterCloseButton.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FixedLine.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedCell.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FooterPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupButton.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupFooter.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.HideSelectionRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.HorzLine.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.OddRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.Preview.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.RowSeparator.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.SelectedRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.TopNewRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.VertLine.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.ViewCaption.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.colAccountClassName,
            this.colAccountFamilyName,
            this.colIsActive,
            this.colSortOrder,
            this.colIsVisible,
            this.colAccountShortName,
            this.colIsCashReceiptItem});
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.FieldName = "AccountId";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 2;
            this.gridColumn1.Width = 81;
            // 
            // gridColumn2
            // 
            this.gridColumn2.FieldName = "AccountName";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 615;
            // 
            // colAccountClassName
            // 
            this.colAccountClassName.FieldName = "AccountClassName";
            this.colAccountClassName.Name = "colAccountClassName";
            this.colAccountClassName.Width = 173;
            // 
            // colAccountFamilyName
            // 
            this.colAccountFamilyName.FieldName = "AccountFamilyName";
            this.colAccountFamilyName.Name = "colAccountFamilyName";
            this.colAccountFamilyName.Visible = true;
            this.colAccountFamilyName.VisibleIndex = 1;
            this.colAccountFamilyName.Width = 168;
            // 
            // colIsActive
            // 
            this.colIsActive.FieldName = "IsActive";
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.Width = 40;
            // 
            // colSortOrder
            // 
            this.colSortOrder.FieldName = "SortOrder";
            this.colSortOrder.Name = "colSortOrder";
            this.colSortOrder.Width = 40;
            // 
            // colIsVisible
            // 
            this.colIsVisible.FieldName = "IsVisible";
            this.colIsVisible.Name = "colIsVisible";
            this.colIsVisible.Width = 40;
            // 
            // colAccountShortName
            // 
            this.colAccountShortName.FieldName = "AccountShortName";
            this.colAccountShortName.Name = "colAccountShortName";
            this.colAccountShortName.Width = 40;
            // 
            // colIsCashReceiptItem
            // 
            this.colIsCashReceiptItem.FieldName = "IsCashReceiptItem";
            this.colIsCashReceiptItem.Name = "colIsCashReceiptItem";
            this.colIsCashReceiptItem.Width = 45;
            // 
            // colDebit
            // 
            this.colDebit.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colDebit.DisplayFormat.FormatString = "{0:n2}";
            this.colDebit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colDebit.FieldName = "Debit";
            this.colDebit.Name = "colDebit";
            this.colDebit.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Debit", "{0:n2}")});
            this.colDebit.Width = 131;
            // 
            // repositoryItemCalcEdit1
            // 
            this.repositoryItemCalcEdit1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCalcEdit1.Appearance.Options.UseFont = true;
            this.repositoryItemCalcEdit1.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCalcEdit1.AppearanceDisabled.Options.UseFont = true;
            this.repositoryItemCalcEdit1.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCalcEdit1.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemCalcEdit1.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCalcEdit1.AppearanceFocused.Options.UseFont = true;
            this.repositoryItemCalcEdit1.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemCalcEdit1.AppearanceReadOnly.Options.UseFont = true;
            this.repositoryItemCalcEdit1.AutoHeight = false;
            this.repositoryItemCalcEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemCalcEdit1.Name = "repositoryItemCalcEdit1";
            // 
            // colCredit
            // 
            this.colCredit.Caption = "Amount";
            this.colCredit.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colCredit.DisplayFormat.FormatString = "{0:n2}";
            this.colCredit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCredit.FieldName = "Credit";
            this.colCredit.Name = "colCredit";
            this.colCredit.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Credit", "{0:n2}")});
            this.colCredit.Visible = true;
            this.colCredit.VisibleIndex = 2;
            this.colCredit.Width = 172;
            // 
            // colClientId
            // 
            this.colClientId.FieldName = "ClientId";
            this.colClientId.Name = "colClientId";
            // 
            // colContactId
            // 
            this.colContactId.FieldName = "ContactId";
            this.colContactId.Name = "colContactId";
            // 
            // colCustomerId
            // 
            this.colCustomerId.FieldName = "CustomerId";
            this.colCustomerId.Name = "colCustomerId";
            // 
            // colPersonnelId
            // 
            this.colPersonnelId.FieldName = "PersonnelId";
            this.colPersonnelId.Name = "colPersonnelId";
            // 
            // colProviderId
            // 
            this.colProviderId.FieldName = "ProviderId";
            this.colProviderId.Name = "colProviderId";
            // 
            // colAccountName
            // 
            this.colAccountName.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colAccountName.AppearanceCell.Options.UseFont = true;
            this.colAccountName.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colAccountName.AppearanceHeader.Options.UseFont = true;
            this.colAccountName.Caption = "Payment Item";
            this.colAccountName.FieldName = "AccountName";
            this.colAccountName.Name = "colAccountName";
            this.colAccountName.OptionsColumn.AllowEdit = false;
            this.colAccountName.Visible = true;
            this.colAccountName.VisibleIndex = 1;
            this.colAccountName.Width = 904;
            // 
            // repositoryItemLookUpEditAccountId
            // 
            this.repositoryItemLookUpEditAccountId.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditAccountId.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEditAccountId.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditAccountId.AppearanceDropDownHeader.Options.UseFont = true;
            this.repositoryItemLookUpEditAccountId.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditAccountId.AppearanceFocused.Options.UseFont = true;
            this.repositoryItemLookUpEditAccountId.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.repositoryItemLookUpEditAccountId.AppearanceReadOnly.Options.UseFont = true;
            this.repositoryItemLookUpEditAccountId.AutoHeight = false;
            this.repositoryItemLookUpEditAccountId.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEditAccountId.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F2), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "", null, null, DevExpress.Utils.ToolTipAnchor.Default)});
            this.repositoryItemLookUpEditAccountId.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AccountName", "Account Name", 92, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AccountId", "Account Id", 62, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEditAccountId.DataSource = this.xpDataViewChartOfAccount1;
            this.repositoryItemLookUpEditAccountId.DisplayMember = "AccountName";
            this.repositoryItemLookUpEditAccountId.DropDownRows = 20;
            this.repositoryItemLookUpEditAccountId.Name = "repositoryItemLookUpEditAccountId";
            this.repositoryItemLookUpEditAccountId.NullText = "";
            this.repositoryItemLookUpEditAccountId.ValueMember = "AccountId";
            this.repositoryItemLookUpEditAccountId.EditValueChanged += new System.EventHandler(this.repositoryItemLookUpEditAccountId_EditValueChanged);
            this.repositoryItemLookUpEditAccountId.DoubleClick += new System.EventHandler(this.repositoryItemLookUpEditAccountId_DoubleClick);
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.AutoHeight = false;
            this.repositoryItemTextEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemTextEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // chartOfAccountBindingSource
            // 
            this.chartOfAccountBindingSource.Sort = "AccountName";
            // 
            // accountTransactionDetailBindingSource
            // 
            this.accountTransactionDetailBindingSource.DataMember = "AccountTransactionDetail";
            this.accountTransactionDetailBindingSource.DataSource = this.enterpriseDataset;
            // 
            // chartOfAccountTableAdapter
            // 
            this.chartOfAccountTableAdapter.ClearBeforeFill = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripSplitButton1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 234);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(914, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.Visible = false;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 17);
            // 
            // toolStripSplitButton1
            // 
            this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.None;
            this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
            this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton1.Name = "toolStripSplitButton1";
            this.toolStripSplitButton1.Size = new System.Drawing.Size(16, 20);
            this.toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(0, 17);
            // 
            // colIsSelected
            // 
            this.colIsSelected.FieldName = "IsSelected";
            this.colIsSelected.Name = "colIsSelected";
            // 
            // xctlCashDisbursementDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.gridControl1);
            this.Name = "xctlCashDisbursementDetail";
            this.Size = new System.Drawing.Size(1003, 393);
            this.Load += new System.EventHandler(this.xctlAccountDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDatasetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEditAccountId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewChartOfAccount1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEditAccountId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOfAccountBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountTransactionDetailBindingSource)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource accountTransactionDetailBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEditAccountId;
        private Enterprise.Controls.EnterpriseDatasetTableAdapters.ChartOfAccountTableAdapter chartOfAccountTableAdapter;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEdit1;
        private System.Windows.Forms.BindingSource enterpriseDatasetBindingSource;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private DevExpress.XtraGrid.Columns.GridColumn colClientId;
        private DevExpress.XtraGrid.Columns.GridColumn colContactId;
        private DevExpress.XtraGrid.Columns.GridColumn colCustomerId;
        private DevExpress.XtraGrid.Columns.GridColumn colPersonnelId;
        private DevExpress.XtraGrid.Columns.GridColumn colProviderId;
        public DevExpress.XtraGrid.GridControl gridControl1;
        public DevExpress.XtraGrid.Columns.GridColumn colAccountId;
        public DevExpress.XtraGrid.Columns.GridColumn colDebit;
        public DevExpress.XtraGrid.Columns.GridColumn colCredit;
        public System.Windows.Forms.StatusStrip statusStrip1;
        public DevExpress.XtraGrid.Columns.GridColumn colAccountCode;
        public System.Windows.Forms.BindingSource chartOfAccountBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colAccountName;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripDeleteItem;
        private System.Windows.Forms.ToolStripMenuItem clearItemsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reloadChartOfAccountsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enterTotalPaymentToolStripMenuItem;
        public EnterpriseDataset enterpriseDataset;
        protected DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private System.Windows.Forms.ToolStripMenuItem removeItemFromListToolStripMenuItem;
        private InheritedControls.xpDataViewChartOfAccount xpDataViewChartOfAccount1;
        private DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit repositoryItemSearchLookUpEditAccountId;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn colAccountClassName;
        private DevExpress.XtraGrid.Columns.GridColumn colAccountFamilyName;
        private DevExpress.XtraGrid.Columns.GridColumn colIsActive;
        private DevExpress.XtraGrid.Columns.GridColumn colSortOrder;
        private DevExpress.XtraGrid.Columns.GridColumn colIsVisible;
        private DevExpress.XtraGrid.Columns.GridColumn colAccountShortName;
        private DevExpress.XtraGrid.Columns.GridColumn colIsCashReceiptItem;
        private DevExpress.XtraGrid.Columns.GridColumn colIsSelected;
    }
}
