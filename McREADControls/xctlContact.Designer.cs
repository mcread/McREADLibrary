namespace Enterprise.Controls
{
    partial class xctlContact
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
            Enterprise.Types.NameInfo nameInfo2 = new Enterprise.Types.NameInfo();
            this.checkEditIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.lookUpEditHomeBranch = new DevExpress.XtraEditors.LookUpEdit();
            this.xpDataViewBranches = new DevExpress.Xpo.XPDataView(this.components);
            this.checkEditIsSalesAgent = new DevExpress.XtraEditors.CheckEdit();
            this.xctlContactInfo1 = new Enterprise.Controls.xctlContactInfo();
            this.xctlNameInfo1 = new Enterprise.Controls.xctlNameInfo();
            this.imageEditPhoto = new DevExpress.XtraEditors.PictureEdit();
            this.imageEditSignature = new DevExpress.XtraEditors.PictureEdit();
            this.layoutControlItemPersonnelStatus = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemHomeBranch = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemIsSalesAgent = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAddressDetails = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemNameInfo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPhotograph = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemSignature = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditHomeBranch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranches)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsSalesAgent.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageEditPhoto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageEditSignature.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnelStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHomeBranch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsSalesAgent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddressDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPhotograph)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSignature)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemPersonnelStatus,
            this.layoutControlItemAddressDetails,
            this.layoutControlItemNameInfo,
            this.layoutControlItemPhotograph,
            this.layoutControlItemHomeBranch,
            this.layoutControlItemSignature});
            this.Root.Size = new System.Drawing.Size(804, 420);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.xctlNameInfo1);
            this.layoutControl.Controls.Add(this.imageEditSignature);
            this.layoutControl.Controls.Add(this.imageEditPhoto);
            this.layoutControl.Controls.Add(this.xctlContactInfo1);
            this.layoutControl.Controls.Add(this.checkEditIsSalesAgent);
            this.layoutControl.Controls.Add(this.lookUpEditHomeBranch);
            this.layoutControl.Controls.Add(this.checkEditIsActive);
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemIsSalesAgent});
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
            this.layoutControl.Size = new System.Drawing.Size(804, 420);
            // 
            // checkEditIsActive
            // 
            this.checkEditIsActive.Location = new System.Drawing.Point(104, 12);
            this.checkEditIsActive.Name = "checkEditIsActive";
            this.checkEditIsActive.Properties.Caption = "Is Active";
            this.checkEditIsActive.Size = new System.Drawing.Size(688, 20);
            this.checkEditIsActive.StyleController = this.layoutControl;
            this.checkEditIsActive.TabIndex = 10;
            // 
            // lookUpEditHomeBranch
            // 
            this.lookUpEditHomeBranch.Location = new System.Drawing.Point(104, 382);
            this.lookUpEditHomeBranch.Name = "lookUpEditHomeBranch";
            this.lookUpEditHomeBranch.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditHomeBranch.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditHomeBranch.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditHomeBranch.Properties.DataSource = this.xpDataViewBranches;
            this.lookUpEditHomeBranch.Properties.DisplayMember = "BranchCode";
            this.lookUpEditHomeBranch.Properties.NullText = "";
            this.lookUpEditHomeBranch.Properties.NullValuePrompt = "Select Home Branch";
            this.lookUpEditHomeBranch.Properties.ValueMember = "BranchId";
            this.lookUpEditHomeBranch.Size = new System.Drawing.Size(688, 26);
            this.lookUpEditHomeBranch.StyleController = this.layoutControl;
            this.lookUpEditHomeBranch.TabIndex = 9;
            this.lookUpEditHomeBranch.EditValueChanged += new System.EventHandler(this.lookUpEditHomeBranch_EditValueChanged);
            // 
            // xpDataViewBranches
            // 
            this.xpDataViewBranches.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("BranchId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("BranchCode", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("BranchName", typeof(string))});
            // 
            // checkEditIsSalesAgent
            // 
            this.checkEditIsSalesAgent.Location = new System.Drawing.Point(551, 382);
            this.checkEditIsSalesAgent.Name = "checkEditIsSalesAgent";
            this.checkEditIsSalesAgent.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditIsSalesAgent.Properties.Appearance.Options.UseFont = true;
            this.checkEditIsSalesAgent.Properties.Caption = "Is Sales Agent";
            this.checkEditIsSalesAgent.Size = new System.Drawing.Size(241, 23);
            this.checkEditIsSalesAgent.StyleController = this.layoutControl;
            this.checkEditIsSalesAgent.TabIndex = 7;
            // 
            // xctlContactInfo1
            // 
            this.xctlContactInfo1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlContactInfo1.BarangayID = 0;
            this.xctlContactInfo1.Barangays = null;
            this.xctlContactInfo1.BranchIdColumn = null;
            this.xctlContactInfo1.CityTownID = 0;
            this.xctlContactInfo1.contactInfo = null;
            this.xctlContactInfo1.DateColumn = null;
            this.xctlContactInfo1.EndDate = new System.DateTime(((long)(0)));
            this.xctlContactInfo1.IsAppendMode = false;
            this.xctlContactInfo1.IsEditMode = false;
            this.xctlContactInfo1.IsInCustomization = false;
            this.xctlContactInfo1.IsNotEmpty = false;
            this.xctlContactInfo1.IsRestoreFromCommon = false;
            this.xctlContactInfo1.IsSaveToCommon = false;
            this.xctlContactInfo1.Location = new System.Drawing.Point(225, 110);
            this.xctlContactInfo1.Margin = new System.Windows.Forms.Padding(6);
            this.xctlContactInfo1.Name = "xctlContactInfo1";
            this.xctlContactInfo1.ParentFormName = null;
            this.xctlContactInfo1.ProvinceID = 0;
            this.xctlContactInfo1.Provinces = null;
            this.xctlContactInfo1.SelectedHostBranchIds = null;
            this.xctlContactInfo1.Session = null;
            this.xctlContactInfo1.Size = new System.Drawing.Size(567, 268);
            this.xctlContactInfo1.StartDate = new System.DateTime(((long)(0)));
            this.xctlContactInfo1.strAND = null;
            this.xctlContactInfo1.strRange = null;
            this.xctlContactInfo1.strWhere = null;
            this.xctlContactInfo1.SubDivisions = null;
            this.xctlContactInfo1.TabIndex = 5;
            this.xctlContactInfo1.TownCities = null;
            this.xctlContactInfo1.XML_LayoutPath = null;
            // 
            // xctlNameInfo1
            // 
            this.xctlNameInfo1.BranchIdColumn = null;
            this.xctlNameInfo1.DateColumn = null;
            this.xctlNameInfo1.EndDate = new System.DateTime(((long)(0)));
            this.xctlNameInfo1.FirstName = null;
            this.xctlNameInfo1.IsInCustomization = false;
            this.xctlNameInfo1.IsRestoreFromCommon = false;
            this.xctlNameInfo1.IsSaveToCommon = false;
            this.xctlNameInfo1.LastName = null;
            this.xctlNameInfo1.Location = new System.Drawing.Point(104, 36);
            this.xctlNameInfo1.Margin = new System.Windows.Forms.Padding(4);
            this.xctlNameInfo1.MiddleName = null;
            this.xctlNameInfo1.Name = "xctlNameInfo1";
            nameInfo2.CommandText = null;
            nameInfo2.ConnectionString = null;
            nameInfo2.FirstName = null;
            nameInfo2.LastName = null;
            nameInfo2.MiddleName = null;
            nameInfo2.NamePrefix = null;
            nameInfo2.NameSuffix = null;
            this.xctlNameInfo1.NameDetails = nameInfo2;
            this.xctlNameInfo1.NameSuffix = null;
            this.xctlNameInfo1.NickName = null;
            this.xctlNameInfo1.ParentFormName = null;
            this.xctlNameInfo1.SelectedHostBranchIds = null;
            this.xctlNameInfo1.Size = new System.Drawing.Size(688, 54);
            this.xctlNameInfo1.StartDate = new System.DateTime(((long)(0)));
            this.xctlNameInfo1.strAND = null;
            this.xctlNameInfo1.strRange = null;
            this.xctlNameInfo1.strWhere = null;
            this.xctlNameInfo1.TabIndex = 4;
            this.xctlNameInfo1.TitleOfCourtesy = null;
            this.xctlNameInfo1.XML_LayoutPath = null;
            this.xctlNameInfo1.Leave += new System.EventHandler(this.xctlNameInfo1_Leave);
            // 
            // imageEditPhoto
            // 
            this.imageEditPhoto.EditValue = "";
            this.imageEditPhoto.Location = new System.Drawing.Point(12, 110);
            this.imageEditPhoto.Name = "imageEditPhoto";
            this.imageEditPhoto.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.imageEditPhoto.Properties.ShowEditMenuItem = DevExpress.Utils.DefaultBoolean.True;
            this.imageEditPhoto.Properties.ShowScrollBars = true;
            this.imageEditPhoto.Properties.ShowZoomSubMenu = DevExpress.Utils.DefaultBoolean.True;
            this.imageEditPhoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze;
            this.imageEditPhoto.Size = new System.Drawing.Size(209, 157);
            this.imageEditPhoto.StyleController = this.layoutControl;
            this.imageEditPhoto.TabIndex = 8;
            this.imageEditPhoto.TabStop = true;
            this.imageEditPhoto.EditValueChanged += new System.EventHandler(this.imageEditPhoto_Properties_EditValueChanged);
            // 
            // imageEditSignature
            // 
            this.imageEditSignature.Location = new System.Drawing.Point(12, 287);
            this.imageEditSignature.Name = "imageEditSignature";
            this.imageEditSignature.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.imageEditSignature.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze;
            this.imageEditSignature.Size = new System.Drawing.Size(209, 91);
            this.imageEditSignature.StyleController = this.layoutControl;
            this.imageEditSignature.TabIndex = 6;
            this.imageEditSignature.TabStop = true;
            // 
            // layoutControlItemPersonnelStatus
            // 
            this.layoutControlItemPersonnelStatus.Control = this.checkEditIsActive;
            this.layoutControlItemPersonnelStatus.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemPersonnelStatus.Name = "layoutControlItemPersonnelStatus";
            this.layoutControlItemPersonnelStatus.Size = new System.Drawing.Size(784, 24);
            this.layoutControlItemPersonnelStatus.Text = "Personnel Status";
            // 
            // layoutControlItemHomeBranch
            // 
            this.layoutControlItemHomeBranch.Control = this.lookUpEditHomeBranch;
            this.layoutControlItemHomeBranch.Location = new System.Drawing.Point(0, 370);
            this.layoutControlItemHomeBranch.Name = "layoutControlItemHomeBranch";
            this.layoutControlItemHomeBranch.Size = new System.Drawing.Size(784, 30);
            this.layoutControlItemHomeBranch.Text = "Home Branch";
            // 
            // layoutControlItemIsSalesAgent
            // 
            this.layoutControlItemIsSalesAgent.Control = this.checkEditIsSalesAgent;
            this.layoutControlItemIsSalesAgent.Location = new System.Drawing.Point(435, 370);
            this.layoutControlItemIsSalesAgent.Name = "layoutControlItemIsSalesAgent";
            this.layoutControlItemIsSalesAgent.Size = new System.Drawing.Size(349, 30);
            this.layoutControlItemIsSalesAgent.Text = "Marketing Affiliation";
            // 
            // layoutControlItemAddressDetails
            // 
            this.layoutControlItemAddressDetails.Control = this.xctlContactInfo1;
            this.layoutControlItemAddressDetails.Location = new System.Drawing.Point(213, 82);
            this.layoutControlItemAddressDetails.Name = "layoutControlItemAddressDetails";
            this.layoutControlItemAddressDetails.Size = new System.Drawing.Size(571, 288);
            this.layoutControlItemAddressDetails.Text = "Contact Details";
            this.layoutControlItemAddressDetails.TextLocation = DevExpress.Utils.Locations.Top;
            // 
            // layoutControlItemNameInfo
            // 
            this.layoutControlItemNameInfo.Control = this.xctlNameInfo1;
            this.layoutControlItemNameInfo.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItemNameInfo.Name = "layoutControlItemNameInfo";
            this.layoutControlItemNameInfo.Size = new System.Drawing.Size(784, 58);
            this.layoutControlItemNameInfo.Text = "Name Info";
            // 
            // layoutControlItemPhotograph
            // 
            this.layoutControlItemPhotograph.Control = this.imageEditPhoto;
            this.layoutControlItemPhotograph.Location = new System.Drawing.Point(0, 82);
            this.layoutControlItemPhotograph.Name = "layoutControlItemPhotograph";
            this.layoutControlItemPhotograph.Size = new System.Drawing.Size(213, 177);
            this.layoutControlItemPhotograph.Text = "Photograph";
            this.layoutControlItemPhotograph.TextLocation = DevExpress.Utils.Locations.Top;
            // 
            // layoutControlItemSignature
            // 
            this.layoutControlItemSignature.Control = this.imageEditSignature;
            this.layoutControlItemSignature.Location = new System.Drawing.Point(0, 259);
            this.layoutControlItemSignature.Name = "layoutControlItemSignature";
            this.layoutControlItemSignature.Size = new System.Drawing.Size(213, 111);
            this.layoutControlItemSignature.Text = "Signature";
            this.layoutControlItemSignature.TextLocation = DevExpress.Utils.Locations.Top;
            // 
            // xctlContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "xctlContact";
            this.Size = new System.Drawing.Size(804, 420);
            this.Load += new System.EventHandler(this.xctlContactInfo1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditHomeBranch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewBranches)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsSalesAgent.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageEditPhoto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageEditSignature.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPersonnelStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemHomeBranch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsSalesAgent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddressDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNameInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPhotograph)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemSignature)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public xctlContactInfo xctlContactInfo1;
        public xctlNameInfo xctlNameInfo1;
        public DevExpress.XtraEditors.CheckEdit checkEditIsSalesAgent;
        private DevExpress.Xpo.XPDataView xpDataViewBranches;
        public DevExpress.XtraEditors.PictureEdit imageEditPhoto;
        public DevExpress.XtraEditors.PictureEdit imageEditSignature;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemPersonnelStatus;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemAddressDetails;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemNameInfo;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemPhotograph;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemIsSalesAgent;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemHomeBranch;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemSignature;
        public DevExpress.XtraEditors.CheckEdit checkEditIsActive;
        public DevExpress.XtraEditors.LookUpEdit lookUpEditHomeBranch;
    }
}
