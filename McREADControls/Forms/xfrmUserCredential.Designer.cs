namespace Enterprise.Controls.Forms 
{
    partial class xfrmUserCredential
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
            this.Session1 = new DevExpress.Xpo.Session(this.components);
            this.layoutControlItemAccessRole = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditAccessRole = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.xpView1 = new DevExpress.Xpo.XPView(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Session1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccessRole)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditAccessRole.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpView1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.lookUpEditAccessRole);
            this.layoutControl1.Location = new System.Drawing.Point(75, 19);
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(756, 14, 250, 350);
            this.layoutControl1.Size = new System.Drawing.Size(429, 205);
            this.layoutControl1.Controls.SetChildIndex(this.lookUpEditAccessRole, 0);
            this.layoutControl1.Controls.SetChildIndex(this.checkEditMemorizedPassword, 0);
            this.layoutControl1.Controls.SetChildIndex(this.textEditUsername, 0);
            this.layoutControl1.Controls.SetChildIndex(this.textEditPassword, 0);
            this.layoutControl1.Controls.SetChildIndex(this.simpleButtonLogin, 0);
            this.layoutControl1.Controls.SetChildIndex(this.simpleButtonExit, 0);
            this.layoutControl1.Controls.SetChildIndex(this.textEditReTypePassword, 0);
            // 
            // simpleButtonLogin
            // 
            this.simpleButtonLogin.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonLogin.Appearance.Options.UseFont = true;
            this.simpleButtonLogin.Location = new System.Drawing.Point(12, 156);
            this.simpleButtonLogin.Size = new System.Drawing.Size(177, 24);
            this.simpleButtonLogin.Text = "OK";
            // 
            // textEditPassword
            // 
            this.textEditPassword.EditValue = "edm";
            this.textEditPassword.Location = new System.Drawing.Point(195, 42);
            this.textEditPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPassword.Properties.Appearance.Options.UseFont = true;
            this.textEditPassword.Size = new System.Drawing.Size(96, 26);
            // 
            // textEditUsername
            // 
            this.textEditUsername.EditValue = "";
            this.textEditUsername.Location = new System.Drawing.Point(195, 12);
            this.textEditUsername.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditUsername.Properties.Appearance.Options.UseFont = true;
            this.textEditUsername.Properties.ReadOnly = true;
            this.textEditUsername.Size = new System.Drawing.Size(96, 26);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemAccessRole});
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Size = new System.Drawing.Size(429, 205);
            // 
            // simpleButtonExit
            // 
            this.simpleButtonExit.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonExit.Appearance.Options.UseFont = true;
            this.simpleButtonExit.Location = new System.Drawing.Point(193, 156);
            this.simpleButtonExit.Size = new System.Drawing.Size(224, 24);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItemUsername.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemUsername.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemUsername.Location = new System.Drawing.Point(53, 0);
            this.layoutControlItemUsername.Size = new System.Drawing.Size(230, 30);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItemPassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPassword.Location = new System.Drawing.Point(53, 30);
            this.layoutControlItemPassword.Size = new System.Drawing.Size(230, 30);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItemButtonLogin.Location = new System.Drawing.Point(0, 144);
            this.layoutControlItemButtonLogin.Size = new System.Drawing.Size(181, 41);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItemButtonExit.Location = new System.Drawing.Point(181, 144);
            this.layoutControlItemButtonExit.Size = new System.Drawing.Size(228, 41);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.Size = new System.Drawing.Size(53, 90);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.Location = new System.Drawing.Point(283, 0);
            this.emptySpaceItem3.Size = new System.Drawing.Size(126, 90);
            // 
            // defaultLookAndFeel1
            // 
            //this.defaultLookAndFeel1.LookAndFeel.SkinName = "Money Twins";
            // 
            // textEditReTypePassword
            // 
            this.textEditReTypePassword.Location = new System.Drawing.Point(195, 72);
            this.textEditReTypePassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReTypePassword.Properties.Appearance.Options.UseFont = true;
            this.textEditReTypePassword.Size = new System.Drawing.Size(96, 26);
            // 
            // layoutControlItemReTypePassword
            // 
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReTypePassword.Location = new System.Drawing.Point(53, 60);
            this.layoutControlItemReTypePassword.Size = new System.Drawing.Size(230, 30);
            this.layoutControlItemReTypePassword.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            // 
            // checkEditMemorizedPassword
            // 
            this.checkEditMemorizedPassword.Location = new System.Drawing.Point(12, 102);
            this.checkEditMemorizedPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditMemorizedPassword.Properties.Appearance.Options.UseFont = true;
            this.checkEditMemorizedPassword.Size = new System.Drawing.Size(405, 20);
            // 
            // layoutControlItemAccessRole
            // 
            this.layoutControlItemAccessRole.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemAccessRole.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemAccessRole.Control = this.lookUpEditAccessRole;
            this.layoutControlItemAccessRole.Location = new System.Drawing.Point(0, 114);
            this.layoutControlItemAccessRole.Name = "layoutControlItemAccessRole";
            this.layoutControlItemAccessRole.Size = new System.Drawing.Size(409, 30);
            this.layoutControlItemAccessRole.Text = "Access Role";
            this.layoutControlItemAccessRole.TextSize = new System.Drawing.Size(125, 19);
            // 
            // lookUpEditAccessRole
            // 
            this.lookUpEditAccessRole.EditValue = "";
            this.lookUpEditAccessRole.Location = new System.Drawing.Point(142, 126);
            this.lookUpEditAccessRole.Name = "lookUpEditAccessRole";
            this.lookUpEditAccessRole.Properties.AllowMultiSelect = true;
            this.lookUpEditAccessRole.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditAccessRole.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditAccessRole.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditAccessRole.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditAccessRole.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditAccessRole.Properties.DataSource = this.xpView1;
            this.lookUpEditAccessRole.Properties.DisplayMember = "Description";
            this.lookUpEditAccessRole.Properties.ValueMember = "AccessRoleId";
            this.lookUpEditAccessRole.Size = new System.Drawing.Size(275, 26);
            this.lookUpEditAccessRole.StyleController = this.layoutControl1;
            this.lookUpEditAccessRole.TabIndex = 6;
            this.lookUpEditAccessRole.Popup += new System.EventHandler(this.lookUpEditAccessRole_Popup);
            this.lookUpEditAccessRole.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditAccessRole_CloseUp);
            this.lookUpEditAccessRole.EditValueChanged += new System.EventHandler(this.lookUpEditAccessRole_EditValueChanged);
            // 
            // xpView1
            // 
            this.xpView1.ObjectType = typeof(Enterprise.Types.Generated.XPO.Enterprise.AccessRole);
            this.xpView1.Properties.AddRange(new DevExpress.Xpo.ViewProperty[] {
            new DevExpress.Xpo.ViewProperty("AccessRoleId", DevExpress.Xpo.SortDirection.None, "[AccessRoleId]", false, true),
            new DevExpress.Xpo.ViewProperty("Description", DevExpress.Xpo.SortDirection.None, "[Description]", false, true),
            new DevExpress.Xpo.ViewProperty("OptimisticLockField", DevExpress.Xpo.SortDirection.None, "[OptimisticLockField]", false, true),
            new DevExpress.Xpo.ViewProperty("GCRecord", DevExpress.Xpo.SortDirection.None, "[GCRecord]", false, true)});
            this.xpView1.Session = this.Session1;
            // 
            // xfrmUserCredential
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(586, 269);
            this.Name = "xfrmUserCredential";
            this.Text = "Login Credential";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xfrmUserCredential_FormClosing);
            this.Load += new System.EventHandler(this.xfrmUserCredential_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Session1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAccessRole)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditAccessRole.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.Xpo.XPView xpView1;
        private DevExpress.Xpo.Session Session1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemAccessRole;
        private DevExpress.XtraEditors.CheckedComboBoxEdit lookUpEditAccessRole;
    }
}
