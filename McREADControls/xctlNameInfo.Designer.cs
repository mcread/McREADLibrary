namespace Enterprise.Controls
{
    partial class xctlNameInfo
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
            //this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.textEditNickName = new DevExpress.XtraEditors.TextEdit();
            this.textEditSuffix = new DevExpress.XtraEditors.TextEdit();
            this.textEditLastname = new DevExpress.XtraEditors.TextEdit();
            this.textEditMiddleName = new DevExpress.XtraEditors.TextEdit();
            this.textEditFirstname = new DevExpress.XtraEditors.TextEdit();
            this.textEditTitleOfCourtesy = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemTitleOfCourtesy = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemFirstName = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemNameSuffix = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemMIddleName = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemLastName = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemNickName = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditNickName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSuffix.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditLastname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditMiddleName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditFirstname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditTitleOfCourtesy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTitleOfCourtesy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemFirstName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameSuffix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemMIddleName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLastName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNickName)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControlNameInfo
            // 
            this.layoutControl.Controls.Add(this.textEditNickName);
            this.layoutControl.Controls.Add(this.textEditSuffix);
            this.layoutControl.Controls.Add(this.textEditLastname);
            this.layoutControl.Controls.Add(this.textEditMiddleName);
            this.layoutControl.Controls.Add(this.textEditFirstname);
            this.layoutControl.Controls.Add(this.textEditTitleOfCourtesy);
            this.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemTitleOfCourtesy,
            this.layoutControlItemNickName});
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControlNameInfo";
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(653, 306, 650, 400);
            this.layoutControl.Root = this.layoutControlGroup1;
            this.layoutControl.Size = new System.Drawing.Size(882, 59);
            this.layoutControl.TabIndex = 0;
            this.layoutControl.Text = "layoutControl1";
            // 
            // textEditNickName
            // 
            this.textEditNickName.Location = new System.Drawing.Point(737, 20);
            this.textEditNickName.Name = "textEditNickName";
            this.textEditNickName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditNickName.Properties.Appearance.Options.UseFont = true;
            this.textEditNickName.Size = new System.Drawing.Size(143, 26);
            this.textEditNickName.StyleController = this.layoutControl;
            this.textEditNickName.TabIndex = 9;
            this.textEditNickName.Leave += new System.EventHandler(this.textEditNickName_Leave);
            // 
            // textEditSuffix
            // 
            this.textEditSuffix.Location = new System.Drawing.Point(684, 20);
            this.textEditSuffix.Name = "textEditSuffix";
            this.textEditSuffix.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditSuffix.Properties.Appearance.Options.UseFont = true;
            this.textEditSuffix.Size = new System.Drawing.Size(196, 26);
            this.textEditSuffix.StyleController = this.layoutControl;
            this.textEditSuffix.TabIndex = 8;
            //this.textEditSuffix.EditValueChanged += new System.EventHandler(this.textEditSuffix_EditValueChanged);
            this.textEditSuffix.Leave += new System.EventHandler(this.textEditSuffix_Leave);
            // 
            // textEditLastname
            // 
            this.textEditLastname.Location = new System.Drawing.Point(461, 20);
            this.textEditLastname.Name = "textEditLastname";
            this.textEditLastname.Properties.Appearance.BackColor = System.Drawing.Color.PapayaWhip;
            this.textEditLastname.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditLastname.Properties.Appearance.Options.UseBackColor = true;
            this.textEditLastname.Properties.Appearance.Options.UseFont = true;
            this.textEditLastname.Size = new System.Drawing.Size(219, 26);
            this.textEditLastname.StyleController = this.layoutControl;
            this.textEditLastname.TabIndex = 7;
            //this.textEditLastname.EditValueChanged += new System.EventHandler(this.textEditLastname_EditValueChanged);
            this.textEditLastname.Leave += new System.EventHandler(this.textEditLastname_Leave);
            // 
            // textEditMiddleName
            // 
            this.textEditMiddleName.Location = new System.Drawing.Point(244, 20);
            this.textEditMiddleName.Name = "textEditMiddleName";
            this.textEditMiddleName.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditMiddleName.Properties.Appearance.Options.UseFont = true;
            this.textEditMiddleName.Size = new System.Drawing.Size(213, 26);
            this.textEditMiddleName.StyleController = this.layoutControl;
            this.textEditMiddleName.TabIndex = 6;
            //this.textEditMiddleName.EditValueChanged += new System.EventHandler(this.textEditMiddleName_EditValueChanged);
            this.textEditMiddleName.Leave += new System.EventHandler(this.textEditMiddleName_Leave);
            // 
            // textEditFirstname
            // 
            this.textEditFirstname.Location = new System.Drawing.Point(2, 20);
            this.textEditFirstname.Name = "textEditFirstname";
            this.textEditFirstname.Properties.Appearance.BackColor = System.Drawing.Color.PapayaWhip;
            this.textEditFirstname.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditFirstname.Properties.Appearance.Options.UseBackColor = true;
            this.textEditFirstname.Properties.Appearance.Options.UseFont = true;
            this.textEditFirstname.Size = new System.Drawing.Size(238, 26);
            this.textEditFirstname.StyleController = this.layoutControl;
            this.textEditFirstname.TabIndex = 5;
            //this.textEditFirstname.EditValueChanged += new System.EventHandler(this.textEditFirstname_EditValueChanged);
            this.textEditFirstname.Leave += new System.EventHandler(this.textEditFirstname_Leave);
            // 
            // textEditTitleOfCourtesy
            // 
            this.textEditTitleOfCourtesy.Location = new System.Drawing.Point(2, 20);
            this.textEditTitleOfCourtesy.Name = "textEditTitleOfCourtesy";
            this.textEditTitleOfCourtesy.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditTitleOfCourtesy.Properties.Appearance.Options.UseFont = true;
            this.textEditTitleOfCourtesy.Size = new System.Drawing.Size(144, 26);
            this.textEditTitleOfCourtesy.StyleController = this.layoutControl;
            this.textEditTitleOfCourtesy.TabIndex = 4;
            this.textEditTitleOfCourtesy.Leave += new System.EventHandler(this.textEditTitleOfCourtesy_Leave);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemFirstName,
            this.layoutControlItemNameSuffix,
            this.layoutControlItemMIddleName,
            this.layoutControlItemLastName});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(882, 59);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemTitleOfCourtesy
            // 
            this.layoutControlItemTitleOfCourtesy.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTitleOfCourtesy.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTitleOfCourtesy.Control = this.textEditTitleOfCourtesy;
            this.layoutControlItemTitleOfCourtesy.CustomizationFormText = "Title Of Courtesy";
            this.layoutControlItemTitleOfCourtesy.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemTitleOfCourtesy.Name = "layoutControlItemTitleOfCourtesy";
            this.layoutControlItemTitleOfCourtesy.Size = new System.Drawing.Size(148, 59);
            this.layoutControlItemTitleOfCourtesy.Text = "Title Of Courtesy";
            this.layoutControlItemTitleOfCourtesy.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemTitleOfCourtesy.TextSize = new System.Drawing.Size(120, 19);
            // 
            // layoutControlItemFirstName
            // 
            this.layoutControlItemFirstName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemFirstName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemFirstName.Control = this.textEditFirstname;
            this.layoutControlItemFirstName.CustomizationFormText = "FirstName";
            this.layoutControlItemFirstName.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemFirstName.Name = "layoutControlItemFirstName";
            this.layoutControlItemFirstName.Size = new System.Drawing.Size(242, 59);
            this.layoutControlItemFirstName.Text = "FirstName";
            this.layoutControlItemFirstName.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemFirstName.TextSize = new System.Drawing.Size(58, 13);
            // 
            // layoutControlItemNameSuffix
            // 
            this.layoutControlItemNameSuffix.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemNameSuffix.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemNameSuffix.Control = this.textEditSuffix;
            this.layoutControlItemNameSuffix.CustomizationFormText = "Name Suffix";
            this.layoutControlItemNameSuffix.Location = new System.Drawing.Point(682, 0);
            this.layoutControlItemNameSuffix.Name = "layoutControlItemNameSuffix";
            this.layoutControlItemNameSuffix.Size = new System.Drawing.Size(200, 59);
            this.layoutControlItemNameSuffix.Text = "Name Suffix";
            this.layoutControlItemNameSuffix.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemNameSuffix.TextSize = new System.Drawing.Size(58, 13);
            // 
            // layoutControlItemMIddleName
            // 
            this.layoutControlItemMIddleName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemMIddleName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemMIddleName.Control = this.textEditMiddleName;
            this.layoutControlItemMIddleName.CustomizationFormText = "MiddleName";
            this.layoutControlItemMIddleName.Location = new System.Drawing.Point(242, 0);
            this.layoutControlItemMIddleName.Name = "layoutControlItemMIddleName";
            this.layoutControlItemMIddleName.Size = new System.Drawing.Size(217, 59);
            this.layoutControlItemMIddleName.Text = "MiddleName";
            this.layoutControlItemMIddleName.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemMIddleName.TextSize = new System.Drawing.Size(58, 13);
            // 
            // layoutControlItemLastName
            // 
            this.layoutControlItemLastName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemLastName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemLastName.Control = this.textEditLastname;
            this.layoutControlItemLastName.CustomizationFormText = "LastName";
            this.layoutControlItemLastName.Location = new System.Drawing.Point(459, 0);
            this.layoutControlItemLastName.Name = "layoutControlItemLastName";
            this.layoutControlItemLastName.Size = new System.Drawing.Size(223, 59);
            this.layoutControlItemLastName.Text = "LastName";
            this.layoutControlItemLastName.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemLastName.TextSize = new System.Drawing.Size(58, 13);
            // 
            // layoutControlItemNickName
            // 
            this.layoutControlItemNickName.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemNickName.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemNickName.Control = this.textEditNickName;
            this.layoutControlItemNickName.CustomizationFormText = "NickName";
            this.layoutControlItemNickName.Location = new System.Drawing.Point(735, 0);
            this.layoutControlItemNickName.Name = "layoutControlItemNickName";
            this.layoutControlItemNickName.Size = new System.Drawing.Size(147, 59);
            this.layoutControlItemNickName.Text = "NickName";
            this.layoutControlItemNickName.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemNickName.TextSize = new System.Drawing.Size(120, 19);
            // 
            // xctlNameInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControl);
            this.Name = "xctlNameInfo";
            this.Size = new System.Drawing.Size(882, 59);
            this.Load += new System.EventHandler(this.xctlNameInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditNickName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditSuffix.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditLastname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditMiddleName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditFirstname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditTitleOfCourtesy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTitleOfCourtesy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemFirstName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameSuffix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemMIddleName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemLastName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNickName)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textEditLastname;
        private DevExpress.XtraEditors.TextEdit textEditMiddleName;
        private DevExpress.XtraEditors.TextEdit textEditFirstname;
        private DevExpress.XtraEditors.TextEdit textEditTitleOfCourtesy;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemFirstName;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemNameSuffix;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemMIddleName;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemLastName;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemTitleOfCourtesy;
        private DevExpress.XtraEditors.TextEdit textEditNickName;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemNickName;
        public DevExpress.XtraEditors.TextEdit textEditSuffix;
        //public DevExpress.XtraLayout.LayoutControl layoutControl;
    }
}
