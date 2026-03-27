namespace Enterprise.Controls
{
    partial class xDlgAmount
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.checkEditPartnerAccountPrompt = new DevExpress.XtraEditors.CheckEdit();
            this.textEditRemarks = new DevExpress.XtraEditors.TextEdit();
            this.radioGroupAmountSide = new DevExpress.XtraEditors.RadioGroup();
            this.simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonOK = new DevExpress.XtraEditors.SimpleButton();
            this.calcEditAmount = new DevExpress.XtraEditors.CalcEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemOrderMode = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemParticulars = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPartneriAccount = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditPartnerAccountPrompt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupAmountSide.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOrderMode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParticulars)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPartneriAccount)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.checkEditPartnerAccountPrompt);
            this.layoutControl1.Controls.Add(this.textEditRemarks);
            this.layoutControl1.Controls.Add(this.radioGroupAmountSide);
            this.layoutControl1.Controls.Add(this.simpleButtonCancel);
            this.layoutControl1.Controls.Add(this.simpleButtonOK);
            this.layoutControl1.Controls.Add(this.calcEditAmount);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(832, 179, 650, 400);
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(777, 413);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // checkEditPartnerAccountPrompt
            // 
            this.checkEditPartnerAccountPrompt.Location = new System.Drawing.Point(12, 40);
            this.checkEditPartnerAccountPrompt.Name = "checkEditPartnerAccountPrompt";
            this.checkEditPartnerAccountPrompt.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditPartnerAccountPrompt.Properties.Appearance.Options.UseFont = true;
            this.checkEditPartnerAccountPrompt.Properties.Caption = "checkEdit1";
            this.checkEditPartnerAccountPrompt.Size = new System.Drawing.Size(753, 27);
            this.checkEditPartnerAccountPrompt.StyleController = this.layoutControl1;
            this.checkEditPartnerAccountPrompt.TabIndex = 9;
            this.checkEditPartnerAccountPrompt.Visible = false;
            this.checkEditPartnerAccountPrompt.CheckedChanged += new System.EventHandler(this.checkEditPartnerAccountPrompt_CheckedChanged);
            // 
            // textEditRemarks
            // 
            this.textEditRemarks.Location = new System.Drawing.Point(118, 12);
            this.textEditRemarks.Name = "textEditRemarks";
            this.textEditRemarks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditRemarks.Properties.Appearance.Options.UseFont = true;
            this.textEditRemarks.Size = new System.Drawing.Size(647, 24);
            this.textEditRemarks.StyleController = this.layoutControl1;
            this.textEditRemarks.TabIndex = 8;
            this.textEditRemarks.EditValueChanged += new System.EventHandler(this.textEditRemarks_EditValueChanged);
            // 
            // radioGroupAmountSide
            // 
            this.radioGroupAmountSide.Location = new System.Drawing.Point(12, 190);
            this.radioGroupAmountSide.Name = "radioGroupAmountSide";
            this.radioGroupAmountSide.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupAmountSide.Properties.Appearance.Options.UseFont = true;
            this.radioGroupAmountSide.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "Debit"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Credit")});
            this.radioGroupAmountSide.Size = new System.Drawing.Size(753, 107);
            this.radioGroupAmountSide.StyleController = this.layoutControl1;
            this.radioGroupAmountSide.TabIndex = 7;
            this.radioGroupAmountSide.SelectedIndexChanged += new System.EventHandler(this.radioGroupOrderType_SelectedIndexChanged);
            this.radioGroupAmountSide.EditValueChanged += new System.EventHandler(this.radioGroupAmountSide_EditValueChanged);
            // 
            // simpleButtonCancel
            // 
            this.simpleButtonCancel.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonCancel.Appearance.Options.UseFont = true;
            this.simpleButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.simpleButtonCancel.Location = new System.Drawing.Point(390, 301);
            this.simpleButtonCancel.MinimumSize = new System.Drawing.Size(0, 100);
            this.simpleButtonCancel.Name = "simpleButtonCancel";
            this.simpleButtonCancel.Size = new System.Drawing.Size(375, 100);
            this.simpleButtonCancel.StyleController = this.layoutControl1;
            this.simpleButtonCancel.TabIndex = 6;
            this.simpleButtonCancel.Text = "Discard";
            this.simpleButtonCancel.Click += new System.EventHandler(this.simpleButtonCancel_Click);
            // 
            // simpleButtonOK
            // 
            this.simpleButtonOK.Appearance.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonOK.Appearance.Options.UseFont = true;
            this.simpleButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonOK.Location = new System.Drawing.Point(12, 301);
            this.simpleButtonOK.MinimumSize = new System.Drawing.Size(0, 100);
            this.simpleButtonOK.Name = "simpleButtonOK";
            this.simpleButtonOK.Size = new System.Drawing.Size(374, 100);
            this.simpleButtonOK.StyleController = this.layoutControl1;
            this.simpleButtonOK.TabIndex = 5;
            this.simpleButtonOK.Text = "Accept";
            this.simpleButtonOK.Click += new System.EventHandler(this.simpleButtonOK_Click);
            // 
            // calcEditAmount
            // 
            this.calcEditAmount.Location = new System.Drawing.Point(111, 71);
            this.calcEditAmount.MinimumSize = new System.Drawing.Size(0, 100);
            this.calcEditAmount.Name = "calcEditAmount";
            this.calcEditAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditAmount.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditAmount.Properties.AppearanceDropDown.Options.UseFont = true;
            this.calcEditAmount.Properties.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditAmount.Properties.AppearanceFocused.Options.UseFont = true;
            this.calcEditAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditAmount.Properties.DisplayFormat.FormatString = "{0:n3}";
            this.calcEditAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditAmount.Size = new System.Drawing.Size(654, 100);
            this.calcEditAmount.StyleController = this.layoutControl1;
            this.calcEditAmount.TabIndex = 4;
            this.calcEditAmount.EditValueChanged += new System.EventHandler(this.calcEdit1_EditValueChanged);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemAmount,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.emptySpaceItem1,
            this.layoutControlItemOrderMode,
            this.layoutControlItemParticulars,
            this.layoutControlItemPartneriAccount});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(777, 413);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemAmount
            // 
            this.layoutControlItemAmount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAmount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAmount.Control = this.calcEditAmount;
            this.layoutControlItemAmount.Location = new System.Drawing.Point(0, 59);
            this.layoutControlItemAmount.Name = "layoutControlItemAmount";
            this.layoutControlItemAmount.Size = new System.Drawing.Size(757, 104);
            this.layoutControlItemAmount.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.SupportHorzAlignment;
            this.layoutControlItemAmount.Text = "Amount";
            this.layoutControlItemAmount.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItemAmount.TextSize = new System.Drawing.Size(94, 29);
            this.layoutControlItemAmount.TextToControlDistance = 5;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.simpleButtonOK;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 289);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(378, 104);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.simpleButtonCancel;
            this.layoutControlItem3.Location = new System.Drawing.Point(378, 289);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(379, 104);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 163);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(757, 15);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItemOrderMode
            // 
            this.layoutControlItemOrderMode.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemOrderMode.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemOrderMode.Control = this.radioGroupAmountSide;
            this.layoutControlItemOrderMode.Location = new System.Drawing.Point(0, 178);
            this.layoutControlItemOrderMode.Name = "layoutControlItemOrderMode";
            this.layoutControlItemOrderMode.Size = new System.Drawing.Size(757, 111);
            this.layoutControlItemOrderMode.Text = "Order Type";
            this.layoutControlItemOrderMode.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItemOrderMode.TextVisible = false;
            // 
            // layoutControlItemParticulars
            // 
            this.layoutControlItemParticulars.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemParticulars.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemParticulars.Control = this.textEditRemarks;
            this.layoutControlItemParticulars.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemParticulars.Name = "layoutControlItemParticulars";
            this.layoutControlItemParticulars.Size = new System.Drawing.Size(757, 28);
            this.layoutControlItemParticulars.Text = "Particulars";
            this.layoutControlItemParticulars.TextSize = new System.Drawing.Size(102, 23);
            // 
            // layoutControlItemPartneriAccount
            // 
            this.layoutControlItemPartneriAccount.Control = this.checkEditPartnerAccountPrompt;
            this.layoutControlItemPartneriAccount.Location = new System.Drawing.Point(0, 28);
            this.layoutControlItemPartneriAccount.Name = "layoutControlItemPartneriAccount";
            this.layoutControlItemPartneriAccount.Size = new System.Drawing.Size(757, 31);
            this.layoutControlItemPartneriAccount.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItemPartneriAccount.TextVisible = false;
            this.layoutControlItemPartneriAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // xDlgAmount
            // 
            this.AcceptButton = this.simpleButtonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.simpleButtonCancel;
            this.ClientSize = new System.Drawing.Size(777, 413);
            this.Controls.Add(this.layoutControl1);
            this.KeyPreview = true;
            this.Name = "xDlgAmount";
            this.Text = "Amount  Dialog";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkEditPartnerAccountPrompt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupAmountSide.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOrderMode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParticulars)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPartneriAccount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonOK;
        private DevExpress.XtraEditors.CalcEdit calcEditAmount;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemOrderMode;
        private DevExpress.XtraEditors.TextEdit textEditRemarks;
        protected internal DevExpress.XtraLayout.LayoutControlItem layoutControlItemAmount;
        protected internal DevExpress.XtraEditors.RadioGroup radioGroupAmountSide;
        protected internal DevExpress.XtraLayout.LayoutControlItem layoutControlItemParticulars;
        private DevExpress.XtraEditors.CheckEdit checkEditPartnerAccountPrompt;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemPartneriAccount;
    }
}