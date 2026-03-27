namespace Enterprise.Controls
{
    partial class xctlCheckInfo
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
            this.bankCodesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset1 = new Enterprise.Controls.EnterpriseDataset();
            this.bankBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.documentInfoViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CheckRegisterBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.checkRegisterTableAdapter1 = new Enterprise.Controls.EnterpriseDatasetTableAdapters.CheckRegisterTableAdapter();
            this.bankCodesTableAdapter1 = new Enterprise.Controls.EnterpriseDatasetTableAdapters.BankCodesTableAdapter();
            this.documentInfoViewTableAdapter1 = new Enterprise.Controls.EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter();
            this.bankTableAdapter1 = new Enterprise.Controls.EnterpriseDatasetTableAdapters.BankTableAdapter();
            this.accountingDataset1 = new Enterprise.Controls.Datasets.AccountingDataset();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.cashPositionTableAdapter = new Enterprise.Controls.Datasets.AccountingDatasetTableAdapters.CashPositionTableAdapter();
            this.checkWithNoVoucherTableAdapter = new Enterprise.Controls.Datasets.AccountingDatasetTableAdapters.CheckWithNoVoucherTableAdapter();
            this.layoutControlCheckInfo = new Enterprise.Controls.DerivedClasses.McLayoutControl();
            this.textEditBankBalance = new DevExpress.XtraEditors.TextEdit();
            this.lookUpEditBankCode = new DevExpress.XtraEditors.LookUpEdit();
            this.dateEditDateCredited = new DevExpress.XtraEditors.DateEdit();
            this.lookUpEditBank = new DevExpress.XtraEditors.LookUpEdit();
            this.textEditCheckNo = new DevExpress.XtraEditors.TextEdit();
            this.dateEditCheckDate = new DevExpress.XtraEditors.DateEdit();
            this.calEditCheckAmount = new DevExpress.XtraEditors.CalcEdit();
            this.textEditPayee = new DevExpress.XtraEditors.TextEdit();
            this.textEditReference = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBank = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPayee = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDateCredited = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBankCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemReference = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemBankBalance = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.bankCodesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankBindingSource)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CheckRegisterBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCheckInfo)).BeginInit();
            this.layoutControlCheckInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditBankBalance.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBankCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateCredited.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateCredited.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBank.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCheckNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCheckDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCheckDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calEditCheckAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPayee.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPayee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateCredited)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankBalance)).BeginInit();
            this.SuspendLayout();
            // 
            // bankCodesBindingSource
            // 
            this.bankCodesBindingSource.DataMember = "BankCodes";
            this.bankCodesBindingSource.DataSource = this.enterpriseDataset1;
            // 
            // enterpriseDataset1
            // 
            this.enterpriseDataset1.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset1.EnforceConstraints = false;
            this.enterpriseDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bankBindingSource
            // 
            this.bankBindingSource.DataMember = "Bank";
            this.bankBindingSource.DataSource = this.enterpriseDataset1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(182, 31);
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Items.AddRange(new object[] {
            "Supplier",
            "Customer",
            "Contact",
            "Personnel"});
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 23);
            // 
            // documentInfoViewBindingSource
            // 
            this.documentInfoViewBindingSource.DataMember = "DocumentInfoView";
            this.documentInfoViewBindingSource.DataSource = this.enterpriseDataset1;
            // 
            // CheckRegisterBindingSource
            // 
            this.CheckRegisterBindingSource.DataMember = "CheckRegister";
            this.CheckRegisterBindingSource.DataSource = this.enterpriseDataset1;
            // 
            // checkRegisterTableAdapter1
            // 
            this.checkRegisterTableAdapter1.ClearBeforeFill = true;
            // 
            // bankCodesTableAdapter1
            // 
            this.bankCodesTableAdapter1.ClearBeforeFill = true;
            // 
            // documentInfoViewTableAdapter1
            // 
            this.documentInfoViewTableAdapter1.ClearBeforeFill = true;
            // 
            // bankTableAdapter1
            // 
            this.bankTableAdapter1.ClearBeforeFill = true;
            // 
            // accountingDataset1
            // 
            this.accountingDataset1.DataSetName = "AccountingDataset";
            this.accountingDataset1.EnforceConstraints = false;
            this.accountingDataset1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataMember = "CheckWithNoVoucher";
            this.bindingSource1.DataSource = this.accountingDataset1;
            // 
            // cashPositionTableAdapter
            // 
            this.cashPositionTableAdapter.ClearBeforeFill = true;
            // 
            // checkWithNoVoucherTableAdapter
            // 
            this.checkWithNoVoucherTableAdapter.ClearBeforeFill = true;
            // 
            // layoutControlCheckInfo
            // 
            this.layoutControlCheckInfo.Controls.Add(this.textEditBankBalance);
            this.layoutControlCheckInfo.Controls.Add(this.lookUpEditBankCode);
            this.layoutControlCheckInfo.Controls.Add(this.dateEditDateCredited);
            this.layoutControlCheckInfo.Controls.Add(this.lookUpEditBank);
            this.layoutControlCheckInfo.Controls.Add(this.textEditCheckNo);
            this.layoutControlCheckInfo.Controls.Add(this.dateEditCheckDate);
            this.layoutControlCheckInfo.Controls.Add(this.calEditCheckAmount);
            this.layoutControlCheckInfo.Controls.Add(this.textEditPayee);
            this.layoutControlCheckInfo.Controls.Add(this.textEditReference);
            this.layoutControlCheckInfo.CurrentLayoutControlItem = null;
            this.layoutControlCheckInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlCheckInfo.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemBankBalance,
            this.layoutControlItemReference,
            this.layoutControlItemDateCredited,
            this.layoutControlItemBankCode});
            this.layoutControlCheckInfo.IsResizing = false;
            this.layoutControlCheckInfo.Location = new System.Drawing.Point(0, 0);
            this.layoutControlCheckInfo.Name = "layoutControlCheckInfo";
            this.layoutControlCheckInfo.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(278, 311, 250, 350);
            this.layoutControlCheckInfo.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControlCheckInfo.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControlCheckInfo.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControlCheckInfo.ParentFormName = null;
            this.layoutControlCheckInfo.Root = this.layoutControlGroup1;
            this.layoutControlCheckInfo.Size = new System.Drawing.Size(855, 169);
            this.layoutControlCheckInfo.TabIndex = 0;
            this.layoutControlCheckInfo.Text = "layoutControl1";
            this.layoutControlCheckInfo.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.layoutControlCheckInfo_PopupMenuShowing);
            // 
            // textEditBankBalance
            // 
            this.textEditBankBalance.Location = new System.Drawing.Point(476, 62);
            this.textEditBankBalance.Name = "textEditBankBalance";
            this.textEditBankBalance.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditBankBalance.Properties.Appearance.Options.UseFont = true;
            this.textEditBankBalance.Properties.Appearance.Options.UseTextOptions = true;
            this.textEditBankBalance.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.textEditBankBalance.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.textEditBankBalance.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.textEditBankBalance.Properties.ReadOnly = true;
            this.textEditBankBalance.Size = new System.Drawing.Size(172, 26);
            this.textEditBankBalance.StyleController = this.layoutControlCheckInfo;
            this.textEditBankBalance.TabIndex = 12;
            // 
            // lookUpEditBankCode
            // 
            this.lookUpEditBankCode.Location = new System.Drawing.Point(100, 62);
            this.lookUpEditBankCode.Name = "lookUpEditBankCode";
            this.lookUpEditBankCode.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBankCode.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditBankCode.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBankCode.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditBankCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditBankCode.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BankCode", "Bank Code", 98, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditBankCode.Properties.DataSource = this.bankCodesBindingSource;
            this.lookUpEditBankCode.Properties.DisplayMember = "BankCode";
            this.lookUpEditBankCode.Properties.NullText = "";
            this.lookUpEditBankCode.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lookUpEditBankCode.Properties.ValueMember = "BankCode";
            this.lookUpEditBankCode.Size = new System.Drawing.Size(274, 26);
            this.lookUpEditBankCode.StyleController = this.layoutControlCheckInfo;
            this.lookUpEditBankCode.TabIndex = 10;
            this.lookUpEditBankCode.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.lookUpEditBankName_ProcessNewValue);
            // 
            // dateEditDateCredited
            // 
            this.dateEditDateCredited.EditValue = null;
            this.dateEditDateCredited.Location = new System.Drawing.Point(750, 62);
            this.dateEditDateCredited.Name = "dateEditDateCredited";
            this.dateEditDateCredited.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditDateCredited.Properties.Appearance.Options.UseFont = true;
            this.dateEditDateCredited.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditDateCredited.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditDateCredited.Properties.NullDate = "";
            this.dateEditDateCredited.Size = new System.Drawing.Size(103, 26);
            this.dateEditDateCredited.StyleController = this.layoutControlCheckInfo;
            this.dateEditDateCredited.TabIndex = 9;
            this.dateEditDateCredited.EditValueChanged += new System.EventHandler(this.dateEditDateCredited_EditValueChanged);
            // 
            // lookUpEditBank
            // 
            this.lookUpEditBank.Location = new System.Drawing.Point(100, 32);
            this.lookUpEditBank.Name = "lookUpEditBank";
            this.lookUpEditBank.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBank.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditBank.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBank.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditBank.Properties.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditBank.Properties.AppearanceDropDownHeader.Options.UseFont = true;
            this.lookUpEditBank.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditBank.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditBank.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BankName", "Bank Name", 90, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("BankId", "Bank Id", 77, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ProviderId", "Provider Id", 89, DevExpress.Utils.FormatType.Numeric, "", false, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("LastCheckNumber", "Last Check Number", 147, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.lookUpEditBank.Properties.DataSource = this.bankBindingSource;
            this.lookUpEditBank.Properties.DisplayMember = "AccountName";
            this.lookUpEditBank.Properties.NullText = "";
            this.lookUpEditBank.Properties.ValueMember = "BankId";
            this.lookUpEditBank.Properties.GetNotInListValue += new DevExpress.XtraEditors.Controls.GetNotInListValueEventHandler(this.lookUpEditBank_Properties_GetNotInListValue);
            this.lookUpEditBank.Size = new System.Drawing.Size(274, 26);
            this.lookUpEditBank.StyleController = this.layoutControlCheckInfo;
            this.lookUpEditBank.TabIndex = 6;
            this.lookUpEditBank.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.lookUpEditBank_ProcessNewValue);
            this.lookUpEditBank.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.lookUpEditBank_ButtonClick);
            this.lookUpEditBank.EditValueChanged += new System.EventHandler(this.lookUpEditBank_EditValueChanged);
            this.lookUpEditBank.EditValueChanging += new DevExpress.XtraEditors.Controls.ChangingEventHandler(this.lookUpEditBank_EditValueChanging);
            // 
            // textEditCheckNo
            // 
            this.textEditCheckNo.Location = new System.Drawing.Point(100, 62);
            this.textEditCheckNo.Name = "textEditCheckNo";
            this.textEditCheckNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditCheckNo.Properties.Appearance.Options.UseFont = true;
            this.textEditCheckNo.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.textEditCheckNo.Properties.MaskSettings.Set("allowBlankInput", true);
            this.textEditCheckNo.Properties.MaskSettings.Set("mask", "\\d+");
            this.textEditCheckNo.Size = new System.Drawing.Size(274, 26);
            this.textEditCheckNo.StyleController = this.layoutControlCheckInfo;
            this.textEditCheckNo.TabIndex = 5;
            this.textEditCheckNo.ToolTip = "Double Click to allow alphnumeric characters\r\n";
            this.textEditCheckNo.EditValueChanged += new System.EventHandler(this.textEdit1_EditValueChanged);
            this.textEditCheckNo.DoubleClick += new System.EventHandler(this.textEditCheckNo_DoubleClick);
            this.textEditCheckNo.Leave += new System.EventHandler(this.textEditCheckNo_Leave);
            // 
            // dateEditCheckDate
            // 
            this.dateEditCheckDate.EditValue = null;
            this.dateEditCheckDate.Location = new System.Drawing.Point(476, 32);
            this.dateEditCheckDate.Name = "dateEditCheckDate";
            this.dateEditCheckDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditCheckDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditCheckDate.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditCheckDate.Properties.AppearanceDropDown.Options.UseFont = true;
            this.dateEditCheckDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditCheckDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditCheckDate.Size = new System.Drawing.Size(377, 26);
            this.dateEditCheckDate.StyleController = this.layoutControlCheckInfo;
            this.dateEditCheckDate.TabIndex = 4;
            this.dateEditCheckDate.EditValueChanged += new System.EventHandler(this.dateEditCheckDate_EditValueChanged);
            // 
            // calEditCheckAmount
            // 
            this.calEditCheckAmount.Location = new System.Drawing.Point(476, 62);
            this.calEditCheckAmount.Name = "calEditCheckAmount";
            this.calEditCheckAmount.Properties.AllowFocused = false;
            this.calEditCheckAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calEditCheckAmount.Properties.Appearance.Options.UseFont = true;
            this.calEditCheckAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calEditCheckAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calEditCheckAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calEditCheckAmount.Properties.EditFormat.FormatString = "{0:n2}";
            this.calEditCheckAmount.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calEditCheckAmount.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.calEditCheckAmount.Size = new System.Drawing.Size(377, 26);
            this.calEditCheckAmount.StyleController = this.layoutControlCheckInfo;
            this.calEditCheckAmount.TabIndex = 7;
            this.calEditCheckAmount.TabStop = false;
            this.calEditCheckAmount.EditValueChanged += new System.EventHandler(this.textEdit2_EditValueChanged);
            // 
            // textEditPayee
            // 
            this.textEditPayee.EditValue = "";
            this.textEditPayee.Location = new System.Drawing.Point(100, 2);
            this.textEditPayee.Name = "textEditPayee";
            this.textEditPayee.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPayee.Properties.Appearance.Options.UseFont = true;
            this.textEditPayee.Properties.ContextMenuStrip = this.contextMenuStrip1;
            this.textEditPayee.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
            this.textEditPayee.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.textEditPayee.Properties.MaskSettings.Set("allowBlankInput", true);
            this.textEditPayee.Properties.MaskSettings.Set("mask", ".+");
            this.textEditPayee.Size = new System.Drawing.Size(753, 26);
            this.textEditPayee.StyleController = this.layoutControlCheckInfo;
            this.textEditPayee.TabIndex = 8;
            this.textEditPayee.TabStop = false;
            this.textEditPayee.EditValueChanged += new System.EventHandler(this.textEditPayee_EditValueChanged);
            // 
            // textEditReference
            // 
            this.textEditReference.Location = new System.Drawing.Point(476, 62);
            this.textEditReference.Name = "textEditReference";
            this.textEditReference.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReference.Properties.Appearance.Options.UseFont = true;
            this.textEditReference.Size = new System.Drawing.Size(377, 26);
            this.textEditReference.StyleController = this.layoutControlCheckInfo;
            this.textEditReference.TabIndex = 11;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemDate,
            this.layoutControlItemBank,
            this.layoutControlItemNumber,
            this.layoutControlItemAmount,
            this.layoutControlItemPayee});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(855, 169);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemDate
            // 
            this.layoutControlItemDate.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDate.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDate.Control = this.dateEditCheckDate;
            this.layoutControlItemDate.CustomizationFormText = "Check Date";
            this.layoutControlItemDate.Location = new System.Drawing.Point(376, 30);
            this.layoutControlItemDate.Name = "layoutControlItemDate";
            this.layoutControlItemDate.Size = new System.Drawing.Size(479, 30);
            this.layoutControlItemDate.Text = "Check Date";
            this.layoutControlItemDate.TextSize = new System.Drawing.Size(93, 16);
            // 
            // layoutControlItemBank
            // 
            this.layoutControlItemBank.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemBank.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemBank.Control = this.lookUpEditBank;
            this.layoutControlItemBank.CustomizationFormText = " Bank";
            this.layoutControlItemBank.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItemBank.Name = "layoutControlItemBank";
            this.layoutControlItemBank.Size = new System.Drawing.Size(376, 30);
            this.layoutControlItemBank.Text = "Paying Bank";
            this.layoutControlItemBank.TextSize = new System.Drawing.Size(93, 16);
            // 
            // layoutControlItemNumber
            // 
            this.layoutControlItemNumber.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemNumber.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemNumber.Control = this.textEditCheckNo;
            this.layoutControlItemNumber.CustomizationFormText = "Check Number";
            this.layoutControlItemNumber.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItemNumber.Name = "layoutControlItemNumber";
            this.layoutControlItemNumber.Size = new System.Drawing.Size(376, 109);
            this.layoutControlItemNumber.Text = "Check Number";
            this.layoutControlItemNumber.TextSize = new System.Drawing.Size(93, 16);
            // 
            // layoutControlItemAmount
            // 
            this.layoutControlItemAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAmount.Control = this.calEditCheckAmount;
            this.layoutControlItemAmount.CustomizationFormText = "Check Amount";
            this.layoutControlItemAmount.Location = new System.Drawing.Point(376, 60);
            this.layoutControlItemAmount.Name = "layoutControlItemAmount";
            this.layoutControlItemAmount.Size = new System.Drawing.Size(479, 109);
            this.layoutControlItemAmount.Text = "Check Amount";
            this.layoutControlItemAmount.TextSize = new System.Drawing.Size(93, 16);
            // 
            // layoutControlItemPayee
            // 
            this.layoutControlItemPayee.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPayee.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPayee.Control = this.textEditPayee;
            this.layoutControlItemPayee.CustomizationFormText = "Payee";
            this.layoutControlItemPayee.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemPayee.Name = "layoutControlItemPayee";
            this.layoutControlItemPayee.Size = new System.Drawing.Size(855, 30);
            this.layoutControlItemPayee.Text = "Payee";
            this.layoutControlItemPayee.TextSize = new System.Drawing.Size(93, 16);
            // 
            // layoutControlItemDateCredited
            // 
            this.layoutControlItemDateCredited.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDateCredited.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDateCredited.Control = this.dateEditDateCredited;
            this.layoutControlItemDateCredited.CustomizationFormText = "Date Credited";
            this.layoutControlItemDateCredited.Location = new System.Drawing.Point(650, 60);
            this.layoutControlItemDateCredited.Name = "layoutControlItemDateCredited";
            this.layoutControlItemDateCredited.Size = new System.Drawing.Size(205, 109);
            this.layoutControlItemDateCredited.Text = "Date Credited";
            this.layoutControlItemDateCredited.TextSize = new System.Drawing.Size(93, 16);
            this.layoutControlItemDateCredited.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemBankCode
            // 
            this.layoutControlItemBankCode.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemBankCode.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemBankCode.Control = this.lookUpEditBankCode;
            this.layoutControlItemBankCode.CustomizationFormText = "Paying Bank";
            this.layoutControlItemBankCode.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItemBankCode.Name = "layoutControlItemBankCode";
            this.layoutControlItemBankCode.Size = new System.Drawing.Size(376, 30);
            this.layoutControlItemBankCode.Text = "Paying Bank";
            this.layoutControlItemBankCode.TextSize = new System.Drawing.Size(93, 16);
            this.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemReference
            // 
            this.layoutControlItemReference.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReference.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReference.Control = this.textEditReference;
            this.layoutControlItemReference.Location = new System.Drawing.Point(376, 60);
            this.layoutControlItemReference.Name = "layoutControlItemReference";
            this.layoutControlItemReference.Size = new System.Drawing.Size(479, 30);
            this.layoutControlItemReference.Text = "Reference";
            this.layoutControlItemReference.TextSize = new System.Drawing.Size(93, 16);
            this.layoutControlItemReference.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemBankBalance
            // 
            this.layoutControlItemBankBalance.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemBankBalance.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemBankBalance.Control = this.textEditBankBalance;
            this.layoutControlItemBankBalance.Location = new System.Drawing.Point(376, 60);
            this.layoutControlItemBankBalance.Name = "layoutControlItemBankBalance";
            this.layoutControlItemBankBalance.Size = new System.Drawing.Size(274, 30);
            this.layoutControlItemBankBalance.Text = "Bank Balance";
            this.layoutControlItemBankBalance.TextSize = new System.Drawing.Size(93, 16);
            // 
            // xctlCheckInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControlCheckInfo);
            this.Name = "xctlCheckInfo";
            this.Size = new System.Drawing.Size(855, 169);
            this.Load += new System.EventHandler(this.xctlCVHeader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bankCodesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankBindingSource)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.documentInfoViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CheckRegisterBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountingDataset1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlCheckInfo)).EndInit();
            this.layoutControlCheckInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditBankBalance.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBankCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateCredited.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditDateCredited.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditBank.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCheckNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCheckDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditCheckDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calEditCheckAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPayee.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReference.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPayee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDateCredited)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReference)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemBankBalance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Enterprise.Controls.DerivedClasses.McLayoutControl layoutControlCheckInfo;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private System.Windows.Forms.BindingSource bankBindingSource;
        private EnterpriseDataset enterpriseDataset;
        private EnterpriseDatasetTableAdapters.BankTableAdapter bankTableAdapter;
        private System.Windows.Forms.BindingSource documentInfoViewBindingSource;
        private EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        public DevExpress.XtraEditors.LookUpEdit lookUpEditBank;
        public DevExpress.XtraEditors.TextEdit textEditCheckNo;
        public DevExpress.XtraEditors.DateEdit dateEditCheckDate;
        public DevExpress.XtraEditors.CalcEdit calEditCheckAmount;
        public DevExpress.XtraEditors.TextEdit textEditPayee;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemPayee;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemDate;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemBank;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemNumber;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemAmount;
        private System.Windows.Forms.BindingSource CheckRegisterBindingSource;
        private EnterpriseDatasetTableAdapters.CheckRegisterTableAdapter checkRegisterTableAdapter;
        public DevExpress.XtraEditors.DateEdit dateEditDateCredited;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemDateCredited;
        private System.Windows.Forms.BindingSource bankCodesBindingSource;
        private EnterpriseDatasetTableAdapters.BankCodesTableAdapter bankCodesTableAdapter;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemBankCode;
        public DevExpress.XtraEditors.LookUpEdit lookUpEditBankCode;
        private DevExpress.XtraEditors.TextEdit textEditReference;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemReference;
        private EnterpriseDataset enterpriseDataset1;
        private EnterpriseDatasetTableAdapters.CheckRegisterTableAdapter checkRegisterTableAdapter1;
        private EnterpriseDatasetTableAdapters.BankCodesTableAdapter bankCodesTableAdapter1;
        private EnterpriseDatasetTableAdapters.DocumentInfoViewTableAdapter documentInfoViewTableAdapter1;
        private EnterpriseDatasetTableAdapters.BankTableAdapter bankTableAdapter1;
        private Datasets.AccountingDataset accountingDataset1;
        private System.Windows.Forms.BindingSource bindingSource1;
        private Datasets.AccountingDatasetTableAdapters.CashPositionTableAdapter cashPositionTableAdapter;
        private Datasets.AccountingDatasetTableAdapters.CheckWithNoVoucherTableAdapter checkWithNoVoucherTableAdapter;
        private DevExpress.XtraEditors.TextEdit textEditBankBalance;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemBankBalance;
    }
}
