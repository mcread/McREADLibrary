namespace Enterprise.Controls
{
    partial class xctlChargeToAccount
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
            this.layoutControlChargeToAccount = new DevExpress.XtraLayout.LayoutControl();
            this.radioGroupAdjust = new DevExpress.XtraEditors.RadioGroup();
            this.lookUpEditAccount = new DevExpress.XtraEditors.SearchLookUpEdit();
            this.searchLookUpEditAccountsView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemChargeToAccount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAccount = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlChargeToAccount)).BeginInit();
            this.layoutControlChargeToAccount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupAdjust.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditAccount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditAccountsView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemChargeToAccount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccount)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControlChargeToAccount
            // 
            this.layoutControlChargeToAccount.Controls.Add(this.radioGroupAdjust);
            this.layoutControlChargeToAccount.Controls.Add(this.lookUpEditAccount);
            this.layoutControlChargeToAccount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlChargeToAccount.Location = new System.Drawing.Point(0, 0);
            this.layoutControlChargeToAccount.Name = "layoutControlChargeToAccount";
            this.layoutControlChargeToAccount.Root = this.layoutControlGroup1;
            this.layoutControlChargeToAccount.Size = new System.Drawing.Size(812, 155);
            this.layoutControlChargeToAccount.TabIndex = 0;
            this.layoutControlChargeToAccount.Text = "layoutControl1";
            // 
            // radioGroupAdjust
            // 
            this.radioGroupAdjust.Location = new System.Drawing.Point(124, 12);
            this.radioGroupAdjust.Name = "radioGroupAdjust";
            this.radioGroupAdjust.Size = new System.Drawing.Size(676, 103);
            this.radioGroupAdjust.StyleController = this.layoutControlChargeToAccount;
            this.radioGroupAdjust.TabIndex = 4;
            this.radioGroupAdjust.SelectedIndexChanged += new System.EventHandler(this.radioGroupAdjust_SelectedIndexChanged);
            this.radioGroupAdjust.EditValueChanged += new System.EventHandler(this.radioGroupAdjust_EditValueChanged);
            // 
            // lookUpEditAccount
            // 
            this.lookUpEditAccount.Location = new System.Drawing.Point(124, 119);
            this.lookUpEditAccount.Name = "lookUpEditAccount";
            this.lookUpEditAccount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditAccount.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditAccount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditAccount.Properties.NullText = "none selected yet";
            this.lookUpEditAccount.Properties.View = this.searchLookUpEditAccountsView;
            this.lookUpEditAccount.Size = new System.Drawing.Size(676, 24);
            this.lookUpEditAccount.StyleController = this.layoutControlChargeToAccount;
            this.lookUpEditAccount.TabIndex = 5;
            this.lookUpEditAccount.Popup += new System.EventHandler(this.lookUpEditAccount_Popup);
            this.lookUpEditAccount.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditAccount_CloseUp);
            this.lookUpEditAccount.EditValueChanged += new System.EventHandler(this.lookUpEditAccount_EditValueChanged);
            // 
            // searchLookUpEditAccountsView
            // 
            this.searchLookUpEditAccountsView.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.DetailTip.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.Empty.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.EvenRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FilterCloseButton.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FilterPanel.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FixedLine.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FocusedCell.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FocusedRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.FooterPanel.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.GroupButton.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.GroupFooter.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.GroupPanel.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.GroupRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.HeaderPanel.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.HideSelectionRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.HorzLine.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.OddRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.Preview.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.Row.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.RowSeparator.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.SelectedRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.TopNewRow.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.VertLine.Options.UseFont = true;
            this.searchLookUpEditAccountsView.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditAccountsView.Appearance.ViewCaption.Options.UseFont = true;
            this.searchLookUpEditAccountsView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.searchLookUpEditAccountsView.Name = "searchLookUpEditAccountsView";
            this.searchLookUpEditAccountsView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.searchLookUpEditAccountsView.OptionsView.ShowGroupPanel = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemChargeToAccount,
            this.layoutControlItemAccount});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(812, 155);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemChargeToAccount
            // 
            this.layoutControlItemChargeToAccount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemChargeToAccount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemChargeToAccount.Control = this.radioGroupAdjust;
            this.layoutControlItemChargeToAccount.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemChargeToAccount.Name = "layoutControlItemChargeToAccount";
            this.layoutControlItemChargeToAccount.Size = new System.Drawing.Size(792, 107);
            this.layoutControlItemChargeToAccount.Text = "Charge To Account";
            this.layoutControlItemChargeToAccount.TextSize = new System.Drawing.Size(109, 16);
            // 
            // layoutControlItemAccount
            // 
            this.layoutControlItemAccount.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAccount.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAccount.Control = this.lookUpEditAccount;
            this.layoutControlItemAccount.Location = new System.Drawing.Point(0, 107);
            this.layoutControlItemAccount.Name = "layoutControlItemAccount";
            this.layoutControlItemAccount.Size = new System.Drawing.Size(792, 28);
            this.layoutControlItemAccount.Text = "Account Name";
            this.layoutControlItemAccount.TextSize = new System.Drawing.Size(109, 16);
            // 
            // xctlChargeToAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.layoutControlChargeToAccount);
            this.Name = "xctlChargeToAccount";
            this.Size = new System.Drawing.Size(812, 155);
            this.Load += new System.EventHandler(this.xctlChargeToAccount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlChargeToAccount)).EndInit();
            this.layoutControlChargeToAccount.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupAdjust.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditAccount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditAccountsView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemChargeToAccount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControlChargeToAccount;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.RadioGroup radioGroupAdjust;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemChargeToAccount;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemAccount;
        private DevExpress.XtraEditors.SearchLookUpEdit lookUpEditAccount;
        private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEditAccountsView;
    }
}
