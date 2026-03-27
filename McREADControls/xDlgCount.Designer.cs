namespace Enterprise.Controls
{
    partial class xDlgCount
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
            this.components = new System.ComponentModel.Container();
            this.simpleButtonOK = new DevExpress.XtraEditors.SimpleButton();
            this.layoutControl1 = new Enterprise.Controls.DerivedClasses.McLayoutControl();
            this.calcEditStockOnHand = new DevExpress.XtraEditors.CalcEdit();
            this.checkEditIsIgnoreCost = new DevExpress.XtraEditors.CheckEdit();
            this.checkEditIsAllowNoPrice = new DevExpress.XtraEditors.CheckEdit();
            this.calcEditUnitCost = new DevExpress.XtraEditors.CalcEdit();
            this.calcEditRetailPrice = new DevExpress.XtraEditors.CalcEdit();
            this.labelControlStockDescription = new DevExpress.XtraEditors.LabelControl();
            this.lookUpEdit1 = new DevExpress.XtraEditors.LookUpEdit();
            this.calcEditUnitPrice = new DevExpress.XtraEditors.CalcEdit();
            this.radioGroupOrderType = new DevExpress.XtraEditors.RadioGroup();
            this.simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            this.calcEditQty = new DevExpress.XtraEditors.SpinEdit();
            this.spinEditPercentDiscount = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlItemLookup = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemQuantity = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAccept = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDiscard = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemOrderMode = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemStockDesc = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemUnitCost = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSuggestedRetailPrice = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemIgnoreCost = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemStockOnHand = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemUnitPrice = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAllowNoPrice = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemDiscount = new DevExpress.XtraLayout.LayoutControlItem();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditStockOnHand.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsIgnoreCost.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsAllowNoPrice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditUnitCost.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditRetailPrice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditUnitPrice.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupOrderType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditQty.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditPercentDiscount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLookup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOrderMode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemStockDesc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSuggestedRetailPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIgnoreCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemStockOnHand)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAllowNoPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButtonOK
            // 
            this.simpleButtonOK.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonOK.Appearance.Options.UseFont = true;
            this.simpleButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonOK.Location = new System.Drawing.Point(12, 356);
            this.simpleButtonOK.MinimumSize = new System.Drawing.Size(0, 100);
            this.simpleButtonOK.Name = "simpleButtonOK";
            this.simpleButtonOK.Size = new System.Drawing.Size(328, 100);
            this.simpleButtonOK.StyleController = this.layoutControl1;
            this.simpleButtonOK.TabIndex = 5;
            this.simpleButtonOK.Text = "Accept";
            this.simpleButtonOK.Click += new System.EventHandler(this.simpleButtonOK_Click);
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.calcEditStockOnHand);
            this.layoutControl1.Controls.Add(this.checkEditIsIgnoreCost);
            this.layoutControl1.Controls.Add(this.checkEditIsAllowNoPrice);
            this.layoutControl1.Controls.Add(this.calcEditUnitCost);
            this.layoutControl1.Controls.Add(this.calcEditRetailPrice);
            this.layoutControl1.Controls.Add(this.labelControlStockDescription);
            this.layoutControl1.Controls.Add(this.lookUpEdit1);
            this.layoutControl1.Controls.Add(this.calcEditUnitPrice);
            this.layoutControl1.Controls.Add(this.radioGroupOrderType);
            this.layoutControl1.Controls.Add(this.simpleButtonCancel);
            this.layoutControl1.Controls.Add(this.simpleButtonOK);
            this.layoutControl1.Controls.Add(this.calcEditQty);
            this.layoutControl1.Controls.Add(this.spinEditPercentDiscount);
            this.layoutControl1.CurrentLayoutControlItem = null;
            this.layoutControl1.DefaulLayoutXmlFile = null;
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemLookup});
            this.layoutControl1.IsResizing = false;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(5);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1270, 0, 650, 399);
            this.layoutControl1.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControl1.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControl1.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.layoutControl1.OptionsSerialization.RestoreGroupEnabled = true;
            this.layoutControl1.OptionsSerialization.RestoreGroupPadding = true;
            this.layoutControl1.OptionsSerialization.RestoreGroupSpacing = true;
            this.layoutControl1.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.layoutControl1.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControl1.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.layoutControl1.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.layoutControl1.OptionsSerialization.RestoreRootGroupPadding = true;
            this.layoutControl1.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.layoutControl1.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.layoutControl1.ParentFormName = null;
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(712, 468);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            this.layoutControl1.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.layoutControl1_PopupMenuShowing);
            // 
            // calcEditStockOnHand
            // 
            this.calcEditStockOnHand.Location = new System.Drawing.Point(200, 41);
            this.calcEditStockOnHand.Name = "calcEditStockOnHand";
            this.calcEditStockOnHand.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditStockOnHand.Properties.Appearance.Options.UseFont = true;
            this.calcEditStockOnHand.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditStockOnHand.Size = new System.Drawing.Size(95, 48);
            this.calcEditStockOnHand.StyleController = this.layoutControl1;
            this.calcEditStockOnHand.TabIndex = 16;
            // 
            // checkEditIsIgnoreCost
            // 
            this.checkEditIsIgnoreCost.Location = new System.Drawing.Point(12, 110);
            this.checkEditIsIgnoreCost.Name = "checkEditIsIgnoreCost";
            this.checkEditIsIgnoreCost.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditIsIgnoreCost.Properties.Appearance.Options.UseFont = true;
            this.checkEditIsIgnoreCost.Properties.Caption = "Ignore Cost";
            this.checkEditIsIgnoreCost.Size = new System.Drawing.Size(323, 20);
            this.checkEditIsIgnoreCost.StyleController = this.layoutControl1;
            this.checkEditIsIgnoreCost.TabIndex = 15;
            this.checkEditIsIgnoreCost.CheckedChanged += new System.EventHandler(this.checkEditIsIgnoreCost_CheckedChanged);
            // 
            // checkEditIsAllowNoPrice
            // 
            this.checkEditIsAllowNoPrice.Location = new System.Drawing.Point(339, 110);
            this.checkEditIsAllowNoPrice.Name = "checkEditIsAllowNoPrice";
            this.checkEditIsAllowNoPrice.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditIsAllowNoPrice.Properties.Appearance.Options.UseFont = true;
            this.checkEditIsAllowNoPrice.Properties.Caption = "Allow No Price";
            this.checkEditIsAllowNoPrice.Size = new System.Drawing.Size(361, 20);
            this.checkEditIsAllowNoPrice.StyleController = this.layoutControl1;
            this.checkEditIsAllowNoPrice.TabIndex = 14;
            this.checkEditIsAllowNoPrice.CheckedChanged += new System.EventHandler(this.checkEditIsAllowNoPrice_CheckedChanged);
            // 
            // calcEditUnitCost
            // 
            this.calcEditUnitCost.Location = new System.Drawing.Point(200, 134);
            this.calcEditUnitCost.Name = "calcEditUnitCost";
            this.calcEditUnitCost.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditUnitCost.Properties.Appearance.Options.UseFont = true;
            this.calcEditUnitCost.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditUnitCost.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditUnitCost.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditUnitCost.Size = new System.Drawing.Size(140, 48);
            this.calcEditUnitCost.StyleController = this.layoutControl1;
            this.calcEditUnitCost.TabIndex = 13;
            // 
            // calcEditRetailPrice
            // 
            this.calcEditRetailPrice.Location = new System.Drawing.Point(200, 190);
            this.calcEditRetailPrice.Name = "calcEditRetailPrice";
            this.calcEditRetailPrice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditRetailPrice.Properties.Appearance.Options.UseFont = true;
            this.calcEditRetailPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditRetailPrice.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditRetailPrice.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditRetailPrice.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditRetailPrice.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditRetailPrice.Properties.MaskSettings.Set("mask", "n3");
            this.calcEditRetailPrice.Size = new System.Drawing.Size(140, 48);
            this.calcEditRetailPrice.StyleController = this.layoutControl1;
            this.calcEditRetailPrice.TabIndex = 11;
            this.calcEditRetailPrice.EditValueChanged += new System.EventHandler(this.calcEditRetailPrice_EditValueChanged);
            // 
            // labelControlStockDescription
            // 
            this.labelControlStockDescription.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControlStockDescription.Appearance.Options.UseFont = true;
            this.labelControlStockDescription.Appearance.Options.UseTextOptions = true;
            this.labelControlStockDescription.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.labelControlStockDescription.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.labelControlStockDescription.Location = new System.Drawing.Point(12, 12);
            this.labelControlStockDescription.Name = "labelControlStockDescription";
            this.labelControlStockDescription.Size = new System.Drawing.Size(688, 25);
            this.labelControlStockDescription.StyleController = this.layoutControl1;
            this.labelControlStockDescription.TabIndex = 10;
            this.labelControlStockDescription.Text = "Item Description";
            this.labelControlStockDescription.TextChanged += new System.EventHandler(this.labelControlStockDescription_TextChanged);
            // 
            // lookUpEdit1
            // 
            this.lookUpEdit1.Location = new System.Drawing.Point(187, 12);
            this.lookUpEdit1.Name = "lookUpEdit1";
            this.lookUpEdit1.Properties.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEdit1.Properties.Appearance.Options.UseFont = true;
            this.lookUpEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEdit1.Properties.NullText = "";
            this.lookUpEdit1.Size = new System.Drawing.Size(167, 30);
            this.lookUpEdit1.StyleController = this.layoutControl1;
            this.lookUpEdit1.TabIndex = 9;
            this.lookUpEdit1.UseWaitCursor = true;
            // 
            // calcEditUnitPrice
            // 
            this.calcEditUnitPrice.Location = new System.Drawing.Point(532, 134);
            this.calcEditUnitPrice.Name = "calcEditUnitPrice";
            this.calcEditUnitPrice.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditUnitPrice.Properties.Appearance.Options.UseFont = true;
            this.calcEditUnitPrice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditUnitPrice.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditUnitPrice.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditUnitPrice.Properties.EditFormat.FormatString = "{0:n2}";
            this.calcEditUnitPrice.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditUnitPrice.Size = new System.Drawing.Size(168, 52);
            this.calcEditUnitPrice.StyleController = this.layoutControl1;
            this.calcEditUnitPrice.TabIndex = 8;
            this.calcEditUnitPrice.ToolTip = "Unit Price";
            // 
            // radioGroupOrderType
            // 
            this.radioGroupOrderType.Location = new System.Drawing.Point(12, 242);
            this.radioGroupOrderType.Name = "radioGroupOrderType";
            this.radioGroupOrderType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupOrderType.Properties.Appearance.Options.UseFont = true;
            this.radioGroupOrderType.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "Dine-IN"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Take-OUT")});
            this.radioGroupOrderType.Size = new System.Drawing.Size(688, 110);
            this.radioGroupOrderType.StyleController = this.layoutControl1;
            this.radioGroupOrderType.TabIndex = 7;
            this.radioGroupOrderType.SelectedIndexChanged += new System.EventHandler(this.radioGroupOrderType_SelectedIndexChanged);
            // 
            // simpleButtonCancel
            // 
            this.simpleButtonCancel.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonCancel.Appearance.Options.UseFont = true;
            this.simpleButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.simpleButtonCancel.Location = new System.Drawing.Point(344, 356);
            this.simpleButtonCancel.MinimumSize = new System.Drawing.Size(0, 100);
            this.simpleButtonCancel.Name = "simpleButtonCancel";
            this.simpleButtonCancel.Size = new System.Drawing.Size(356, 100);
            this.simpleButtonCancel.StyleController = this.layoutControl1;
            this.simpleButtonCancel.TabIndex = 6;
            this.simpleButtonCancel.Text = "Discard";
            this.simpleButtonCancel.Click += new System.EventHandler(this.simpleButtonCancel_Click);
            // 
            // calcEditQty
            // 
            this.calcEditQty.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.calcEditQty.Location = new System.Drawing.Point(487, 41);
            this.calcEditQty.MinimumSize = new System.Drawing.Size(0, 100);
            this.calcEditQty.Name = "calcEditQty";
            this.calcEditQty.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditQty.Properties.Appearance.Options.UseFont = true;
            this.calcEditQty.Properties.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditQty.Properties.AppearanceFocused.Options.UseFont = true;
            this.calcEditQty.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditQty.Properties.DisplayFormat.FormatString = "{0:n0}";
            this.calcEditQty.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditQty.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Default;
            this.calcEditQty.Properties.SpinStyle = DevExpress.XtraEditors.Controls.SpinStyles.Horizontal;
            this.calcEditQty.Size = new System.Drawing.Size(213, 52);
            this.calcEditQty.StyleController = this.layoutControl1;
            this.calcEditQty.TabIndex = 4;
            this.calcEditQty.ToolTip = "Quantity";
            this.calcEditQty.MouseDown += new System.Windows.Forms.MouseEventHandler(this.calcEditQty_MouseDown);
            // 
            // spinEditPercentDiscount
            // 
            this.spinEditPercentDiscount.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditPercentDiscount.Location = new System.Drawing.Point(532, 190);
            this.spinEditPercentDiscount.Name = "spinEditPercentDiscount";
            this.spinEditPercentDiscount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.spinEditPercentDiscount.Properties.Appearance.Options.UseFont = true;
            this.spinEditPercentDiscount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditPercentDiscount.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Default;
            this.spinEditPercentDiscount.Properties.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.spinEditPercentDiscount.Size = new System.Drawing.Size(168, 48);
            this.spinEditPercentDiscount.StyleController = this.layoutControl1;
            this.spinEditPercentDiscount.TabIndex = 12;
            this.spinEditPercentDiscount.EditValueChanged += new System.EventHandler(this.spinEditPercentDiscount_EditValueChanged);
            // 
            // layoutControlItemLookup
            // 
            this.layoutControlItemLookup.Control = this.lookUpEdit1;
            this.layoutControlItemLookup.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemLookup.Name = "layoutControlItemLookup";
            this.layoutControlItemLookup.Size = new System.Drawing.Size(346, 34);
            this.layoutControlItemLookup.Text = "Look Up";
            this.layoutControlItemLookup.TextSize = new System.Drawing.Size(117, 13);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemQuantity,
            this.layoutControlItemAccept,
            this.layoutControlItemDiscard,
            this.emptySpaceItem1,
            this.layoutControlItemOrderMode,
            this.layoutControlItemStockDesc,
            this.layoutControlItemUnitCost,
            this.layoutControlItemSuggestedRetailPrice,
            this.layoutControlItemIgnoreCost,
            this.layoutControlItemStockOnHand,
            this.layoutControlItemUnitPrice,
            this.layoutControlItemAllowNoPrice,
            this.layoutControlItemDiscount});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(712, 468);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemQuantity
            // 
            this.layoutControlItemQuantity.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemQuantity.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemQuantity.Control = this.calcEditQty;
            this.layoutControlItemQuantity.Location = new System.Drawing.Point(287, 29);
            this.layoutControlItemQuantity.Name = "layoutControlItemQuantity";
            this.layoutControlItemQuantity.Size = new System.Drawing.Size(405, 56);
            this.layoutControlItemQuantity.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.SupportHorzAlignment;
            this.layoutControlItemQuantity.Text = "Quantity";
            this.layoutControlItemQuantity.TextSize = new System.Drawing.Size(176, 29);
            // 
            // layoutControlItemAccept
            // 
            this.layoutControlItemAccept.Control = this.simpleButtonOK;
            this.layoutControlItemAccept.Location = new System.Drawing.Point(0, 344);
            this.layoutControlItemAccept.Name = "layoutControlItemAccept";
            this.layoutControlItemAccept.Size = new System.Drawing.Size(332, 104);
            this.layoutControlItemAccept.TextVisible = false;
            // 
            // layoutControlItemDiscard
            // 
            this.layoutControlItemDiscard.Control = this.simpleButtonCancel;
            this.layoutControlItemDiscard.Location = new System.Drawing.Point(332, 344);
            this.layoutControlItemDiscard.Name = "layoutControlItemDiscard";
            this.layoutControlItemDiscard.Size = new System.Drawing.Size(360, 104);
            this.layoutControlItemDiscard.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 85);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(692, 13);
            // 
            // layoutControlItemOrderMode
            // 
            this.layoutControlItemOrderMode.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemOrderMode.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemOrderMode.Control = this.radioGroupOrderType;
            this.layoutControlItemOrderMode.Location = new System.Drawing.Point(0, 230);
            this.layoutControlItemOrderMode.Name = "layoutControlItemOrderMode";
            this.layoutControlItemOrderMode.Size = new System.Drawing.Size(692, 114);
            this.layoutControlItemOrderMode.Text = "Order Type";
            this.layoutControlItemOrderMode.TextVisible = false;
            // 
            // layoutControlItemStockDesc
            // 
            this.layoutControlItemStockDesc.Control = this.labelControlStockDescription;
            this.layoutControlItemStockDesc.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemStockDesc.Name = "layoutControlItemStockDesc";
            this.layoutControlItemStockDesc.Size = new System.Drawing.Size(692, 29);
            this.layoutControlItemStockDesc.TextVisible = false;
            // 
            // layoutControlItemUnitCost
            // 
            this.layoutControlItemUnitCost.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemUnitCost.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemUnitCost.Control = this.calcEditUnitCost;
            this.layoutControlItemUnitCost.Location = new System.Drawing.Point(0, 122);
            this.layoutControlItemUnitCost.Name = "layoutControlItemUnitCost";
            this.layoutControlItemUnitCost.Size = new System.Drawing.Size(332, 56);
            this.layoutControlItemUnitCost.Text = "Unit Cost";
            this.layoutControlItemUnitCost.TextSize = new System.Drawing.Size(176, 29);
            // 
            // layoutControlItemSuggestedRetailPrice
            // 
            this.layoutControlItemSuggestedRetailPrice.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemSuggestedRetailPrice.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemSuggestedRetailPrice.Control = this.calcEditRetailPrice;
            this.layoutControlItemSuggestedRetailPrice.Location = new System.Drawing.Point(0, 178);
            this.layoutControlItemSuggestedRetailPrice.Name = "layoutControlItemSuggestedRetailPrice";
            this.layoutControlItemSuggestedRetailPrice.Size = new System.Drawing.Size(332, 52);
            this.layoutControlItemSuggestedRetailPrice.Text = "Retail Price";
            this.layoutControlItemSuggestedRetailPrice.TextSize = new System.Drawing.Size(176, 29);
            // 
            // layoutControlItemIgnoreCost
            // 
            this.layoutControlItemIgnoreCost.Control = this.checkEditIsIgnoreCost;
            this.layoutControlItemIgnoreCost.Location = new System.Drawing.Point(0, 98);
            this.layoutControlItemIgnoreCost.Name = "layoutControlItemIgnoreCost";
            this.layoutControlItemIgnoreCost.Size = new System.Drawing.Size(327, 24);
            this.layoutControlItemIgnoreCost.TextVisible = false;
            // 
            // layoutControlItemStockOnHand
            // 
            this.layoutControlItemStockOnHand.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemStockOnHand.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemStockOnHand.Control = this.calcEditStockOnHand;
            this.layoutControlItemStockOnHand.Location = new System.Drawing.Point(0, 29);
            this.layoutControlItemStockOnHand.Name = "layoutControlItemStockOnHand";
            this.layoutControlItemStockOnHand.Size = new System.Drawing.Size(287, 56);
            this.layoutControlItemStockOnHand.Text = "Stock On Hand";
            this.layoutControlItemStockOnHand.TextSize = new System.Drawing.Size(176, 29);
            // 
            // layoutControlItemUnitPrice
            // 
            this.layoutControlItemUnitPrice.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemUnitPrice.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemUnitPrice.Control = this.calcEditUnitPrice;
            this.layoutControlItemUnitPrice.Location = new System.Drawing.Point(332, 122);
            this.layoutControlItemUnitPrice.Name = "layoutControlItemUnitPrice";
            this.layoutControlItemUnitPrice.Size = new System.Drawing.Size(360, 56);
            this.layoutControlItemUnitPrice.Text = "Unit Price";
            this.layoutControlItemUnitPrice.TextSize = new System.Drawing.Size(176, 29);
            this.layoutControlItemUnitPrice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemAllowNoPrice
            // 
            this.layoutControlItemAllowNoPrice.Control = this.checkEditIsAllowNoPrice;
            this.layoutControlItemAllowNoPrice.Location = new System.Drawing.Point(327, 98);
            this.layoutControlItemAllowNoPrice.Name = "layoutControlItemAllowNoPrice";
            this.layoutControlItemAllowNoPrice.Size = new System.Drawing.Size(365, 24);
            this.layoutControlItemAllowNoPrice.TextVisible = false;
            // 
            // layoutControlItemDiscount
            // 
            this.layoutControlItemDiscount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemDiscount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemDiscount.Control = this.spinEditPercentDiscount;
            this.layoutControlItemDiscount.Location = new System.Drawing.Point(332, 178);
            this.layoutControlItemDiscount.Name = "layoutControlItemDiscount";
            this.layoutControlItemDiscount.Size = new System.Drawing.Size(360, 52);
            this.layoutControlItemDiscount.Text = "Discount (%)";
            this.layoutControlItemDiscount.TextSize = new System.Drawing.Size(176, 29);
            // 
            // xDlgCount
            // 
            this.AcceptButton = this.simpleButtonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.simpleButtonCancel;
            this.ClientSize = new System.Drawing.Size(712, 468);
            this.Controls.Add(this.layoutControl1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "xDlgCount";
            this.Text = "Quantity Dialog";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xDlgCount_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.DoubleClick += new System.EventHandler(this.xDlgCount_DoubleClick);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xDlgCount_KeyDown);
            this.Resize += new System.EventHandler(this.xDlgCount_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.calcEditStockOnHand.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsIgnoreCost.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsAllowNoPrice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditUnitCost.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditRetailPrice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditUnitPrice.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupOrderType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditQty.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditPercentDiscount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLookup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOrderMode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemStockDesc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSuggestedRetailPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIgnoreCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemStockOnHand)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAllowNoPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DerivedClasses.McLayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonOK;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemQuantity;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemAccept;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDiscard;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraEditors.RadioGroup radioGroupOrderType;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemOrderMode;
        private DevExpress.XtraEditors.CalcEdit calcEditUnitPrice;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemUnitPrice;
        private DevExpress.XtraEditors.LookUpEdit lookUpEdit1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemLookup;
        private DevExpress.XtraEditors.LabelControl labelControlStockDescription;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemStockDesc;
        private DevExpress.XtraEditors.CalcEdit calcEditRetailPrice;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemSuggestedRetailPrice;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDiscount;
        private DevExpress.XtraEditors.SpinEdit spinEditPercentDiscount;
        public DevExpress.XtraEditors.SpinEdit calcEditQty;
        private DevExpress.XtraEditors.CalcEdit calcEditUnitCost;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemUnitCost;
        private DevExpress.XtraEditors.CheckEdit checkEditIsAllowNoPrice;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemAllowNoPrice;
        private DevExpress.XtraEditors.CheckEdit checkEditIsIgnoreCost;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemIgnoreCost;
        private DevExpress.XtraEditors.CalcEdit calcEditStockOnHand;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemStockOnHand;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
    }
}