
namespace Enterprise.Controls
{
    partial class xctlLoggedUser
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.labelControlLoginTime = new DevExpress.XtraEditors.LabelControl();
            this.labelControlUserName = new DevExpress.XtraEditors.LabelControl();
            this.pictureEditLoggedUser = new DevExpress.XtraEditors.PictureEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemUsername = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditLoggedUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.labelControlLoginTime);
            this.layoutControl1.Controls.Add(this.labelControlUserName);
            this.layoutControl1.Controls.Add(this.pictureEditLoggedUser);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsView.IsReadOnly = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(366, 459);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // labelControlLoginTime
            // 
            this.labelControlLoginTime.Location = new System.Drawing.Point(154, 422);
            this.labelControlLoginTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.labelControlLoginTime.Name = "labelControlLoginTime";
            this.labelControlLoginTime.Size = new System.Drawing.Size(86, 19);
            this.labelControlLoginTime.StyleController = this.layoutControl1;
            this.labelControlLoginTime.TabIndex = 6;
            this.labelControlLoginTime.Text = "Login Time:";
            // 
            // labelControlUserName
            // 
            this.labelControlUserName.Location = new System.Drawing.Point(154, 397);
            this.labelControlUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.labelControlUserName.Name = "labelControlUserName";
            this.labelControlUserName.Size = new System.Drawing.Size(84, 19);
            this.labelControlUserName.StyleController = this.layoutControl1;
            this.labelControlUserName.TabIndex = 5;
            this.labelControlUserName.Text = "User Name:";
            // 
            // pictureEditLoggedUser
            // 
            this.pictureEditLoggedUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureEditLoggedUser.Location = new System.Drawing.Point(18, 18);
            this.pictureEditLoggedUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureEditLoggedUser.Name = "pictureEditLoggedUser";
            this.pictureEditLoggedUser.Properties.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.pictureEditLoggedUser.Properties.Appearance.Options.UseBackColor = true;
            this.pictureEditLoggedUser.Properties.ReadOnly = true;
            this.pictureEditLoggedUser.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEditLoggedUser.Properties.ShowEditMenuItem = DevExpress.Utils.DefaultBoolean.True;
            this.pictureEditLoggedUser.Properties.ShowZoomSubMenu = DevExpress.Utils.DefaultBoolean.True;
            this.pictureEditLoggedUser.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze;
            this.pictureEditLoggedUser.Size = new System.Drawing.Size(330, 373);
            this.pictureEditLoggedUser.StyleController = this.layoutControl1;
            this.pictureEditLoggedUser.TabIndex = 4;
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItemUsername,
            this.layoutControlItem3});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(366, 459);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.pictureEditLoggedUser;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(336, 379);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItemUsername
            // 
            this.layoutControlItemUsername.Control = this.labelControlUserName;
            this.layoutControlItemUsername.CustomizationFormText = "Username";
            this.layoutControlItemUsername.Location = new System.Drawing.Point(0, 379);
            this.layoutControlItemUsername.Name = "layoutControlItemUsername";
            this.layoutControlItemUsername.Size = new System.Drawing.Size(336, 25);
            this.layoutControlItemUsername.Text = "Logged Personnel:";
            this.layoutControlItemUsername.TextSize = new System.Drawing.Size(132, 19);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.labelControlLoginTime;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 404);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(336, 25);
            this.layoutControlItem3.Text = "Login Time:";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(132, 19);
            // 
            // xctlLoggedUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Controls.Add(this.layoutControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "xctlLoggedUser";
            this.Size = new System.Drawing.Size(366, 459);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditLoggedUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        public DevExpress.XtraEditors.LabelControl labelControlLoginTime;
        public DevExpress.XtraEditors.LabelControl labelControlUserName;
        public DevExpress.XtraEditors.PictureEdit pictureEditLoggedUser;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemUsername;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
    }
}
