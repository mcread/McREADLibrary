namespace Enterprise.Controls
{
    partial class xctlCashReceiptDocument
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
            this.radioGroupCashDocType = new DevExpress.XtraEditors.RadioGroup();
            this.layoutControlItemCashDocType = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditDocNo = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemDocumentNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.xpDataViewCashReceiptDocumerntType = new DevExpress.Xpo.XPDataView(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCashDocType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashDocType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocumentNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCashReceiptDocumerntType)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemCashDocType});
            this.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.Root.Size = new System.Drawing.Size(521, 219);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.textEditDocNo);
            this.layoutControl.Controls.Add(this.radioGroupCashDocType);
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemDocumentNumber});
            this.layoutControl.Margin = new System.Windows.Forms.Padding(2);
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(712, 58, 975, 600);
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
            this.layoutControl.Size = new System.Drawing.Size(521, 219);
            // 
            // radioGroupCashDocType
            // 
            this.radioGroupCashDocType.Location = new System.Drawing.Point(2, 2);
            this.radioGroupCashDocType.Name = "radioGroupCashDocType";
            this.radioGroupCashDocType.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupCashDocType.Properties.Appearance.Options.UseFont = true;
            this.radioGroupCashDocType.Properties.ItemsLayout = DevExpress.XtraEditors.RadioGroupItemsLayout.Flow;
            this.radioGroupCashDocType.Properties.MouseHover += new System.EventHandler(this.radioGroupCashDocType_Properties_MouseHover);
            this.radioGroupCashDocType.Size = new System.Drawing.Size(517, 215);
            this.radioGroupCashDocType.StyleController = this.layoutControl;
            this.radioGroupCashDocType.TabIndex = 4;
            this.radioGroupCashDocType.SelectedIndexChanged += new System.EventHandler(this.radioGroupCashDocType_SelectedIndexChanged);
            this.radioGroupCashDocType.EditValueChanged += new System.EventHandler(this.radioGroupCashDocType_EditValueChanged);
            this.radioGroupCashDocType.MouseHover += new System.EventHandler(this.radioGroupCashDocType_MouseHover);
            // 
            // layoutControlItemCashDocType
            // 
            this.layoutControlItemCashDocType.Control = this.radioGroupCashDocType;
            this.layoutControlItemCashDocType.CustomizationFormText = "CashDocType";
            this.layoutControlItemCashDocType.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemCashDocType.Name = "layoutControlItemCashDocType";
            this.layoutControlItemCashDocType.Size = new System.Drawing.Size(521, 219);
            this.layoutControlItemCashDocType.Text = "Cash Doc Type";
            this.layoutControlItemCashDocType.TextVisible = false;
            // 
            // textEditDocNo
            // 
            this.textEditDocNo.Location = new System.Drawing.Point(304, 28);
            this.textEditDocNo.Name = "textEditDocNo";
            this.textEditDocNo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditDocNo.Properties.Appearance.Options.UseFont = true;
            this.textEditDocNo.Size = new System.Drawing.Size(205, 28);
            this.textEditDocNo.StyleController = this.layoutControl;
            this.textEditDocNo.TabIndex = 5;
            // 
            // layoutControlItemDocumentNumber
            // 
            this.layoutControlItemDocumentNumber.Control = this.textEditDocNo;
            this.layoutControlItemDocumentNumber.Location = new System.Drawing.Point(292, 0);
            this.layoutControlItemDocumentNumber.Name = "layoutControlItemDocumentNumber";
            this.layoutControlItemDocumentNumber.Size = new System.Drawing.Size(209, 199);
            this.layoutControlItemDocumentNumber.Text = "Document Number";
            this.layoutControlItemDocumentNumber.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemDocumentNumber.TextSize = new System.Drawing.Size(88, 13);
            // 
            // xpDataViewCashReceiptDocumerntType
            // 
            this.xpDataViewCashReceiptDocumerntType.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DocumentTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DocCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("IsActive", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("IsCashReceiptDocument", typeof(bool))});
            // 
            // xctlCashReceiptDocument
            // 
            this.Appearance.BackColor = System.Drawing.Color.LightGray;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "xctlCashReceiptDocument";
            this.Size = new System.Drawing.Size(521, 219);
            this.Load += new System.EventHandler(this.xctlCashReceiptDocument_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupCashDocType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCashDocType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditDocNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDocumentNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCashReceiptDocumerntType)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.RadioGroup radioGroupCashDocType;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemCashDocType;
        private DevExpress.XtraEditors.TextEdit textEditDocNo;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemDocumentNumber;
        private DevExpress.Xpo.XPDataView xpDataViewCashReceiptDocumerntType;
    }
}
