namespace Enterprise.Controls.Forms
{
    partial class xdlgLogin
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
            DevExpress.Utils.SuperToolTip superToolTip1 = new DevExpress.Utils.SuperToolTip();
            DevExpress.Utils.ToolTipItem toolTipItem1 = new DevExpress.Utils.ToolTipItem();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.checkEditMemorizedPassword = new DevExpress.XtraEditors.CheckEdit();
            this.textEditReTypePassword = new DevExpress.XtraEditors.TextEdit();
            this.simpleButtonExit = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonLogin = new DevExpress.XtraEditors.SimpleButton();
            this.textEditPassword = new DevExpress.XtraEditors.TextEdit();
            this.textEditUsername = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemUsername = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPassword = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemButtonLogin = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemButtonExit = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItemReTypePassword = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemKeepPassword = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemKeepPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.checkEditMemorizedPassword);
            this.layoutControl1.Controls.Add(this.textEditReTypePassword);
            this.layoutControl1.Controls.Add(this.simpleButtonExit);
            this.layoutControl1.Controls.Add(this.simpleButtonLogin);
            this.layoutControl1.Controls.Add(this.textEditPassword);
            this.layoutControl1.Controls.Add(this.textEditUsername);
            this.layoutControl1.Location = new System.Drawing.Point(77, 55);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(532, 80, 472, 350);
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(419, 178);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.TabStop = false;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // checkEditMemorizedPassword
            // 
            this.checkEditMemorizedPassword.DataBindings.Add(new System.Windows.Forms.Binding("EditValue", global::Enterprise.Controls.Properties.Settings.Default, "IsKeepUsernamePassword", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.checkEditMemorizedPassword.Location = new System.Drawing.Point(12, 114);
            this.checkEditMemorizedPassword.Name = "checkEditMemorizedPassword";
            this.checkEditMemorizedPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditMemorizedPassword.Properties.Appearance.Options.UseFont = true;
            this.checkEditMemorizedPassword.Properties.Caption = "Keep Username/Password";
            this.checkEditMemorizedPassword.Size = new System.Drawing.Size(374, 23);
            this.checkEditMemorizedPassword.StyleController = this.layoutControl1;
            toolTipItem1.Text = "Supply Password On Next Login";
            superToolTip1.Items.Add(toolTipItem1);
            this.checkEditMemorizedPassword.SuperTip = superToolTip1;
            this.checkEditMemorizedPassword.TabIndex = 5;
            this.checkEditMemorizedPassword.CheckStateChanged += new System.EventHandler(this.checkEditMemorizedPassword_CheckStateChanged);
            // 
            // textEditReTypePassword
            // 
            this.textEditReTypePassword.Location = new System.Drawing.Point(228, 80);
            this.textEditReTypePassword.Name = "textEditReTypePassword";
            this.textEditReTypePassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReTypePassword.Properties.Appearance.Options.UseFont = true;
            this.textEditReTypePassword.Properties.PasswordChar = '*';
            this.textEditReTypePassword.Size = new System.Drawing.Size(158, 30);
            this.textEditReTypePassword.StyleController = this.layoutControl1;
            this.textEditReTypePassword.TabIndex = 4;
            // 
            // simpleButtonExit
            // 
            this.simpleButtonExit.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonExit.Appearance.Options.UseFont = true;
            this.simpleButtonExit.DialogResult = System.Windows.Forms.DialogResult.No;
            this.simpleButtonExit.Location = new System.Drawing.Point(201, 151);
            this.simpleButtonExit.Name = "simpleButtonExit";
            this.simpleButtonExit.Size = new System.Drawing.Size(185, 31);
            this.simpleButtonExit.StyleController = this.layoutControl1;
            this.simpleButtonExit.TabIndex = 3;
            this.simpleButtonExit.Text = "Exit";
            this.simpleButtonExit.Click += new System.EventHandler(this.simpleButtonExit_Click);
            // 
            // simpleButtonLogin
            // 
            this.simpleButtonLogin.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonLogin.Appearance.Options.UseFont = true;
            this.simpleButtonLogin.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonLogin.Location = new System.Drawing.Point(12, 151);
            this.simpleButtonLogin.Name = "simpleButtonLogin";
            this.simpleButtonLogin.Size = new System.Drawing.Size(185, 31);
            this.simpleButtonLogin.StyleController = this.layoutControl1;
            this.simpleButtonLogin.TabIndex = 2;
            this.simpleButtonLogin.Text = "Login";
            this.simpleButtonLogin.Click += new System.EventHandler(this.simpleButtonLogin_Click);
            // 
            // textEditPassword
            // 
            this.textEditPassword.EditValue = "";
            this.textEditPassword.Location = new System.Drawing.Point(228, 46);
            this.textEditPassword.Name = "textEditPassword";
            this.textEditPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPassword.Properties.Appearance.Options.UseFont = true;
            this.textEditPassword.Properties.PasswordChar = '*';
            this.textEditPassword.Size = new System.Drawing.Size(158, 30);
            this.textEditPassword.StyleController = this.layoutControl1;
            this.textEditPassword.TabIndex = 1;
            this.textEditPassword.ToolTip = "enter password";
            // 
            // textEditUsername
            // 
            this.textEditUsername.Location = new System.Drawing.Point(228, 12);
            this.textEditUsername.Name = "textEditUsername";
            this.textEditUsername.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditUsername.Properties.Appearance.Options.UseFont = true;
            this.textEditUsername.Size = new System.Drawing.Size(158, 30);
            this.textEditUsername.StyleController = this.layoutControl1;
            this.textEditUsername.TabIndex = 0;
            this.textEditUsername.ToolTip = "enter username";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemUsername,
            this.layoutControlItemPassword,
            this.layoutControlItemButtonLogin,
            this.layoutControlItemButtonExit,
            this.emptySpaceItem2,
            this.layoutControlItemReTypePassword,
            this.layoutControlItemKeepPassword,
            this.emptySpaceItem3});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Size = new System.Drawing.Size(398, 194);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemUsername
            // 
            this.layoutControlItemUsername.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemUsername.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemUsername.Control = this.textEditUsername;
            this.layoutControlItemUsername.CustomizationFormText = "Username";
            this.layoutControlItemUsername.Location = new System.Drawing.Point(54, 0);
            this.layoutControlItemUsername.Name = "layoutControlItemUsername";
            this.layoutControlItemUsername.Size = new System.Drawing.Size(324, 34);
            this.layoutControlItemUsername.Text = "Username";
            this.layoutControlItemUsername.TextSize = new System.Drawing.Size(157, 24);
            // 
            // layoutControlItemPassword
            // 
            this.layoutControlItemPassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPassword.Control = this.textEditPassword;
            this.layoutControlItemPassword.CustomizationFormText = "Password";
            this.layoutControlItemPassword.Location = new System.Drawing.Point(54, 34);
            this.layoutControlItemPassword.Name = "layoutControlItemPassword";
            this.layoutControlItemPassword.Size = new System.Drawing.Size(324, 34);
            this.layoutControlItemPassword.Text = "Password";
            this.layoutControlItemPassword.TextSize = new System.Drawing.Size(157, 24);
            // 
            // layoutControlItemButtonLogin
            // 
            this.layoutControlItemButtonLogin.Control = this.simpleButtonLogin;
            this.layoutControlItemButtonLogin.CustomizationFormText = "ButtonLogin";
            this.layoutControlItemButtonLogin.Location = new System.Drawing.Point(0, 139);
            this.layoutControlItemButtonLogin.Name = "layoutControlItemButtonLogin";
            this.layoutControlItemButtonLogin.Size = new System.Drawing.Size(189, 35);
            this.layoutControlItemButtonLogin.TextVisible = false;
            // 
            // layoutControlItemButtonExit
            // 
            this.layoutControlItemButtonExit.Control = this.simpleButtonExit;
            this.layoutControlItemButtonExit.CustomizationFormText = "Exit";
            this.layoutControlItemButtonExit.Location = new System.Drawing.Point(189, 139);
            this.layoutControlItemButtonExit.Name = "layoutControlItemButtonExit";
            this.layoutControlItemButtonExit.Size = new System.Drawing.Size(189, 35);
            this.layoutControlItemButtonExit.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(54, 102);
            // 
            // layoutControlItemReTypePassword
            // 
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReTypePassword.Control = this.textEditReTypePassword;
            this.layoutControlItemReTypePassword.Location = new System.Drawing.Point(54, 68);
            this.layoutControlItemReTypePassword.Name = "layoutControlItemReTypePassword";
            this.layoutControlItemReTypePassword.Size = new System.Drawing.Size(324, 34);
            this.layoutControlItemReTypePassword.Text = "ReType Password";
            this.layoutControlItemReTypePassword.TextSize = new System.Drawing.Size(157, 24);
            this.layoutControlItemReTypePassword.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // layoutControlItemKeepPassword
            // 
            this.layoutControlItemKeepPassword.Control = this.checkEditMemorizedPassword;
            this.layoutControlItemKeepPassword.CustomizationFormText = "KeepPassword";
            this.layoutControlItemKeepPassword.Location = new System.Drawing.Point(0, 102);
            this.layoutControlItemKeepPassword.Name = "layoutControlItemKeepPassword";
            this.layoutControlItemKeepPassword.Size = new System.Drawing.Size(378, 27);
            this.layoutControlItemKeepPassword.TextVisible = false;
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.CustomizationFormText = "emptySpaceItem3";
            this.emptySpaceItem3.Location = new System.Drawing.Point(0, 129);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(378, 10);
            // 
            // xdlgLogin
            // 
            this.AcceptButton = this.simpleButtonLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 263);
            this.Controls.Add(this.layoutControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "xdlgLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login Dialog";
            this.Load += new System.EventHandler(this.xdlgLogin_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xdlgLogin_KeyDown);
            this.Controls.SetChildIndex(this.layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemKeepPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        protected DevExpress.XtraLayout.LayoutControl layoutControl1;
        protected DevExpress.XtraEditors.SimpleButton simpleButtonLogin;
        protected DevExpress.XtraEditors.TextEdit textEditPassword;
        protected DevExpress.XtraEditors.TextEdit textEditUsername;
        protected DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        protected DevExpress.XtraEditors.SimpleButton simpleButtonExit;
        protected DevExpress.XtraLayout.LayoutControlItem layoutControlItemUsername;
        protected DevExpress.XtraLayout.LayoutControlItem layoutControlItemPassword;
        protected DevExpress.XtraLayout.LayoutControlItem layoutControlItemButtonLogin;
        protected DevExpress.XtraLayout.LayoutControlItem layoutControlItemButtonExit;
        protected DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        protected DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        protected DevExpress.XtraEditors.TextEdit textEditReTypePassword;
        protected DevExpress.XtraLayout.LayoutControlItem layoutControlItemReTypePassword;
        protected DevExpress.XtraEditors.CheckEdit checkEditMemorizedPassword;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemKeepPassword;
    }
}