using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls
{
    public partial class xctlCostCenter : Enterprise.Controls.DerivedClasses.McControl
    {
        public xctlCostCenter()
        {
            InitializeComponent();
        }


        public CostCenter SelectedCostCenter
        {
            get;
            set;
        }

        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }

        private void xctlEntityType1_OnBranchSelectedEvent(object sender, EventArgs e)
        {

        }

        private void xctlEntityType1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {

        }


        public void LoadCostCenter()
        {
            if (!this.IsInDesignMode())
            {
                if (string.IsNullOrEmpty(SelectedHostBranchIds))
                {
                    this.xpDataViewCostCenter.WhereClause = "HostBranchId=" + Globals.DefaultBranch.BranchId;
                }
                else
                {
                    this.xpDataViewCostCenter.WhereClause = "HostBranchId IN (" + SelectedHostBranchIds + ")";
                }
                this.lookUpEditParentCostCenter.Properties.DataSource = this.xpDataViewCostCenter;
            }
        }

        public void DisplayCostCenter()
        {
            if (SelectedCostCenter == null)
            {
                this.textEditCostCenterName.EditValue = SelectedCostCenter.CostCenterName;
                this.lookUpEditParentCostCenter.EditValue = SelectedCostCenter.ParentCostCenterId;
                this.checkEditIsActive.Checked = SelectedCostCenter.IsActive;

                if (SelectedCostCenter.CustomerId != null)
                {
                    xctlEntityType1.SetCustomerId(SelectedCostCenter.CustomerId);
                }




            }
        }


        public void SaveCostCenter()
        {
            if (SelectedCostCenter == null) {
                SelectedCostCenter = new CostCenter(new DevExpress.Xpo.Session());
            }
            if (textEditCostCenterName.EditValue != null)
            {
                SelectedCostCenter.CostCenterName = textEditCostCenterName.EditValue.ToString();
            }
            if (lookUpEditParentCostCenter.EditValue!= null) {

                SelectedCostCenter.ParentCostCenterId = Convert.ToInt32(lookUpEditParentCostCenter.EditValue);
            }
            if (xctlEntityType1.CustomerId!= null)
            {
                SelectedCostCenter.CustomerId = xctlEntityType1.CustomerId;
            }
            SelectedCostCenter.IsActive = checkEditIsActive.Checked;
            SelectedCostCenter.HostBranchId = Globals.DefaultBranch.BranchId;
            SelectedCostCenter.Save();
            SelectedCostCenter.Reload();
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.xpDataViewCostCenter = new Enterprise.Controls.InheritedControls.XPDataView();
            this.textEditCostCenterName = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemCostCenter = new DevExpress.XtraLayout.LayoutControlItem();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.lookUpEditParentCostCenter = new DevExpress.XtraEditors.LookUpEdit();
            this.layoutControlItemParentCostCenter = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItemIsActive = new DevExpress.XtraLayout.LayoutControlItem();
            this.xctlEntityType1 = new Enterprise.Controls.xctlEntityType();
            this.layoutControlItemEntityType = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCostCenterName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditParentCostCenter.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParentCostCenter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsActive)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem1,
            this.layoutControlItemParentCostCenter,
            this.layoutControlItemCostCenter,
            this.layoutControlItemIsActive,
            this.layoutControlItemEntityType});
            this.Root.Size = new System.Drawing.Size(674, 259);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.xctlEntityType1);
            this.layoutControl.Controls.Add(this.checkEditIsActive);
            this.layoutControl.Controls.Add(this.lookUpEditParentCostCenter);
            this.layoutControl.Controls.Add(this.textEditCostCenterName);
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
            this.layoutControl.Size = new System.Drawing.Size(674, 259);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 162);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(654, 77);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // xpDataViewCostCenter
            // 
            this.xpDataViewCostCenter.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("CostCenterId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("CostCenterName", typeof(string))});
            this.xpDataViewCostCenter.session = null;
            this.xpDataViewCostCenter.ViewName = "CostCenterView";
            this.xpDataViewCostCenter.WhereClause = null;
            // 
            // textEditCostCenterName
            // 
            this.textEditCostCenterName.Location = new System.Drawing.Point(114, 12);
            this.textEditCostCenterName.Name = "textEditCostCenterName";
            this.textEditCostCenterName.Size = new System.Drawing.Size(548, 20);
            this.textEditCostCenterName.StyleController = this.layoutControl;
            this.textEditCostCenterName.TabIndex = 8;
            // 
            // layoutControlItemCostCenter
            // 
            this.layoutControlItemCostCenter.Control = this.textEditCostCenterName;
            this.layoutControlItemCostCenter.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemCostCenter.Name = "layoutControlItemCostCenter";
            this.layoutControlItemCostCenter.Size = new System.Drawing.Size(654, 24);
            this.layoutControlItemCostCenter.Text = "Cost Center Name";
            this.layoutControlItemCostCenter.TextSize = new System.Drawing.Size(90, 13);
            // 
            // lookUpEditParentCostCenter
            // 
            this.lookUpEditParentCostCenter.Location = new System.Drawing.Point(114, 36);
            this.lookUpEditParentCostCenter.Name = "lookUpEditParentCostCenter";
            this.lookUpEditParentCostCenter.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditParentCostCenter.Properties.DataSource = this.xpDataViewCostCenter;
            this.lookUpEditParentCostCenter.Properties.DisplayMember = "CostCenterName";
            this.lookUpEditParentCostCenter.Properties.NullText = "";
            this.lookUpEditParentCostCenter.Properties.ValueMember = "CostCenterId";
            this.lookUpEditParentCostCenter.Size = new System.Drawing.Size(548, 20);
            this.lookUpEditParentCostCenter.StyleController = this.layoutControl;
            this.lookUpEditParentCostCenter.TabIndex = 9;
            // 
            // layoutControlItemParentCostCenter
            // 
            this.layoutControlItemParentCostCenter.Control = this.lookUpEditParentCostCenter;
            this.layoutControlItemParentCostCenter.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItemParentCostCenter.Name = "layoutControlItemParentCostCenter";
            this.layoutControlItemParentCostCenter.Size = new System.Drawing.Size(654, 24);
            this.layoutControlItemParentCostCenter.Text = "Parent CostCenter";
            this.layoutControlItemParentCostCenter.TextSize = new System.Drawing.Size(90, 13);
            // 
            // checkEditIsActive
            // 
            this.checkEditIsActive.Location = new System.Drawing.Point(12, 60);
            this.checkEditIsActive.Name = "checkEditIsActive";
            this.checkEditIsActive.Properties.Caption = "Is Active";
            this.checkEditIsActive.Size = new System.Drawing.Size(650, 20);
            this.checkEditIsActive.StyleController = this.layoutControl;
            this.checkEditIsActive.TabIndex = 10;
            // 
            // layoutControlItemIsActive
            // 
            this.layoutControlItemIsActive.Control = this.checkEditIsActive;
            this.layoutControlItemIsActive.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItemIsActive.Name = "layoutControlItemIsActive";
            this.layoutControlItemIsActive.Size = new System.Drawing.Size(654, 24);
            this.layoutControlItemIsActive.Text = "Is Active";
            this.layoutControlItemIsActive.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItemIsActive.TextVisible = false;
            // 
            // xctlEntityType1
            // 
            this.xctlEntityType1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.xctlEntityType1.Appearance.Options.UseBackColor = true;
            this.xctlEntityType1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlEntityType1.BranchId = null;
            this.xctlEntityType1.ClientId = null;
            this.xctlEntityType1.ContactId = null;
            this.xctlEntityType1.CustomerId = null;
            this.xctlEntityType1.CustomerName = null;
            this.xctlEntityType1.IsBranch = false;
            this.xctlEntityType1.IsClient = false;
            this.xctlEntityType1.IsContact = false;
            this.xctlEntityType1.IsCustomer = false;
            this.xctlEntityType1.IsDoNotRestoreLayout = false;
            this.xctlEntityType1.IsMember = false;
            this.xctlEntityType1.IsPersonnel = false;
            this.xctlEntityType1.IsProvider = false;
            this.xctlEntityType1.IsSubsidiary = false;
            this.xctlEntityType1.Location = new System.Drawing.Point(12, 84);
            this.xctlEntityType1.MemberId = null;
            this.xctlEntityType1.Name = "xctlEntityType1";
            this.xctlEntityType1.PersonnelId = null;
            this.xctlEntityType1.ProviderId = null;
            this.xctlEntityType1.Session = null;
            this.xctlEntityType1.Size = new System.Drawing.Size(650, 86);
            this.xctlEntityType1.SubsidiaryAccountId = null;
            this.xctlEntityType1.TabIndex = 11;
            this.xctlEntityType1.VoucherHeaderName = null;
            this.xctlEntityType1.WhereClause = null;
            // 
            // layoutControlItemEntityType
            // 
            this.layoutControlItemEntityType.Control = this.xctlEntityType1;
            this.layoutControlItemEntityType.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItemEntityType.Name = "layoutControlItemEntityType";
            this.layoutControlItemEntityType.Size = new System.Drawing.Size(654, 90);
            this.layoutControlItemEntityType.Text = "Entity Type";
            this.layoutControlItemEntityType.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItemEntityType.TextVisible = false;
            // 
            // xctlCostCenter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.Name = "xctlCostCenter";
            this.Size = new System.Drawing.Size(674, 259);
            this.Load += new System.EventHandler(this.xctlCostCenter_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditCostCenterName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditParentCostCenter.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemParentCostCenter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsActive)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemEntityType)).EndInit();
            this.ResumeLayout(false);

        }

        private void xctlCostCenter_Load(object sender, EventArgs e)
        {
            LoadCostCenter();
        }
    }
}
