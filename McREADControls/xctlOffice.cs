using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Types.Generated.XPO.Timekeeping;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using DevExpress.Xpo.DB.Helpers;
using McREAD.Utilities.Database;
using DevExpress.Xpo.Metadata;
using DevExpress.PivotGrid.PivotTable;

namespace Enterprise.Controls
{
    public partial class xctlOffice : DerivedClasses.McControl
    {
        public xctlOffice()
        {
            InitializeComponent();
        }

        private void lookUpEditPreparedBy_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                DataViewRecord value = sndr.EditValue as DataViewRecord;
                if (value != null)
                {
                    if (value["EmployeeName"] != null)
                        this.textEditPreparedByName.EditValue = value["EmployeeName"].ToString();
                    if (value["Designation"] != null)
                        this.textEditPreparedByDesignation.EditValue = value["Designation"].ToString();
                }
            }
        }

        private void lookUpEditNotedByEmployeeID_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                DataViewRecord value = sndr.EditValue as DataViewRecord;
                if (value != null)
                {
                    if (value["EmployeeName"] != null)
                        this.textEditNotedByName.EditValue = value["EmployeeName"].ToString();
                    if (value["Designation"] != null)
                        this.textEditPreparedByDesignation.EditValue = value["Designation"].ToString();
                }
            }
        }

        private void lookUpEditApprovedBy_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            if (sndr.EditValue != null)
            {
                DataViewRecord value = sndr.EditValue as DataViewRecord;
                if (value != null)
                {
                    if (value["EmployeeName"] != null)
                        this.textEditApprovedByName.EditValue = value["EmployeeName"].ToString();
                    if (value["Designation"] != null)
                        this.textEditPreparedByDesignation.EditValue = value["Designation"].ToString();
                }
            }
        }

        Office_tk currentOffice;

        public Office_tk CurrentOffice
        {
            get { return currentOffice; }
            set
            {
                currentOffice = value;
            }
        }

        public Office_tk SaveOffice()
        {
            if (this.textEditOfficeCode.EditValue != null)
            {
                if (CurrentOffice == null)
                {             

                    CurrentOffice = new Office_tk();
                    CurrentOffice.OfficeCode = this.textEditOfficeCode.EditValue.ToString();
                }

                if (this.textEditShortname.EditValue != null)
                    CurrentOffice.ShortName = this.textEditShortname.EditValue.ToString();

                if (this.textEditOfficeName.EditValue != null)
                    CurrentOffice.OfficeName = this.textEditOfficeName.EditValue.ToString();
                if (this.textEditPreparedByName.EditValue != null)
                    CurrentOffice.PreparedBy = this.textEditPreparedByName.EditValue.ToString();
                if (this.textEditPreparedByDesignation.EditValue != null)
                    CurrentOffice.PreparedByPosition = this.textEditPreparedByDesignation.EditValue.ToString();
                if (this.textEditNotedByName.EditValue != null)
                    CurrentOffice.NotedBy = this.textEditNotedByName.EditValue.ToString();
                if (this.textEditNotedByDesignation.EditValue != null)
                    CurrentOffice.NotedByPosition = this.textEditNotedByDesignation.EditValue.ToString();
                if (this.lookUpEditNotedByEmployeeID.EditValue!=null)
                    if (!string.IsNullOrEmpty(this.lookUpEditNotedByEmployeeID.EditValue.ToString()))
                    CurrentOffice.NotedByEmpId = Convert.ToInt32( this.lookUpEditNotedByEmployeeID.EditValue);

                if (this.textEditApprovedByName.EditValue != null)
                    CurrentOffice.ApprovedBy = this.textEditApprovedByName.EditValue.ToString();
                if (this.textEditApprovedByDesignation.EditValue != null)
                    CurrentOffice.ApprovedByPosition = this.textEditApprovedByDesignation.EditValue.ToString();

                if (this.spinEditDeviceDeptID.EditValue != null)
                    CurrentOffice.DeviceDeptId = Convert.ToInt32(this.spinEditDeviceDeptID.EditValue);

                if (this.textEditAddress.EditValue != null)
                    CurrentOffice.Address = this.textEditAddress.EditValue.ToString();

                CurrentOffice.IsCMDelegated = checkEditCMDelegated.Checked;
                CurrentOffice.IsActive = checkEditIsActive.Checked;
                CurrentOffice.IsVisible = checkEditIsVisible.Checked;
                CurrentOffice.IsPayrollIncluded = checkEditIsPayrollIncluded.Checked;


                //// Get the metadata for the XPO class
                //XPClassInfo classInfo = CurrentOffice.Session.GetClassInfo(typeof(Office_tk));

                //// Get the mapped table name
                //string tableName = classInfo.Table.Name;

                //// Enable IDENTITY_INSERT
                //CurrentOffice.Session.ExecuteNonQuery($"SET IDENTITY_INSERT {tableName} ON");


                CurrentOffice.Save();
                CurrentOffice.Reload();

                Enterprise.Types.GeneratedTypes.XPO.Branch branch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByOfficeCode(CurrentOffice.OfficeCode);
                //CurrentOffice.Session.ExecuteNonQuery($"SET IDENTITY_INSERT {tableName} OFF");
                if (branch == null)
                {
                    branch = new Enterprise.Types.GeneratedTypes.XPO.Branch(CurrentOffice.Session);
                    branch.CompanyId= Enterprise.Controls.Globals.DefaultCompany.CompanyId;
                    branch.OfficeCode = CurrentOffice.OfficeCode;
                    branch.BranchName = CurrentOffice.OfficeName;
                    if (CurrentOffice.Address != null)
                        branch.BranchAddress = CurrentOffice.Address;
                    branch.Save();
                    branch.Reload();
                }
                else
                {
                    branch.BranchName = CurrentOffice.OfficeName;
                    if (CurrentOffice.Address != null)
                        branch.BranchAddress = CurrentOffice.Address;
                    branch.Save();
                    branch.Reload();
                }


                return CurrentOffice;
            }
            return CurrentOffice;
            
        }

        public void LoadOfficeControls()
        {
            if (CurrentOffice != null)
            {
                this.textEditOfficeCode.EditValue = CurrentOffice.OfficeCode;

                if (this.CurrentOffice.ShortName != null)
                    this.textEditShortname.EditValue = this.CurrentOffice.ShortName;

                if (this.CurrentOffice.OfficeName != null)
                    this.textEditOfficeName.EditValue = this.CurrentOffice.OfficeName;
                if (this.CurrentOffice.PreparedBy != null)
                    this.textEditPreparedByName.EditValue = this.CurrentOffice.PreparedBy;
                if (this.CurrentOffice.PreparedByPosition != null)
                    this.textEditPreparedByDesignation.EditValue = this.CurrentOffice.PreparedByPosition;
                if (this.CurrentOffice.NotedBy != null)
                    this.textEditNotedByName.EditValue = this.CurrentOffice.NotedBy;
                if (this.CurrentOffice.NotedByPosition != null)
                    this.textEditNotedByDesignation.EditValue = this.CurrentOffice.NotedByPosition;
                if (this.CurrentOffice.ApprovedBy != null)
                    this.textEditApprovedByName.EditValue = this.CurrentOffice.ApprovedBy;
                if (this.CurrentOffice.ApprovedByPosition != null)
                    this.textEditApprovedByDesignation.EditValue = this.CurrentOffice.ApprovedByPosition;
                if (this.CurrentOffice.Address != null)
                    this.textEditAddress.EditValue = this.CurrentOffice.Address;
                if (this.CurrentOffice.DeviceDeptId != null)
                    this.spinEditDeviceDeptID.EditValue = this.CurrentOffice.DeviceDeptId;
                if (this.CurrentOffice.OfficeCode != null)
                    this.textEditOfficeCode.EditValue = this.CurrentOffice.OfficeCode;
                

                this.spinEditDeviceDeptID.EditValue = currentOffice.DeviceDeptId;

                checkEditCMDelegated.Checked = CurrentOffice.IsCMDelegated;
                checkEditIsActive.Checked = (bool)CurrentOffice.IsActive;
                checkEditIsVisible.Checked = (bool)CurrentOffice.IsVisible;
                checkEditIsPayrollIncluded.Checked = CurrentOffice.IsPayrollIncluded;


            }

        }

        public void MarkReadOnly(bool status = true)
        {
            this.textEditOfficeCode.Properties.ReadOnly = status;

            this.textEditShortname.Properties.ReadOnly = status;

            this.textEditOfficeName.Properties.ReadOnly = status;
            this.textEditPreparedByName.Properties.ReadOnly = status;
            this.textEditPreparedByDesignation.Properties.ReadOnly = status;
            this.textEditNotedByName.Properties.ReadOnly = status;
            this.textEditNotedByDesignation.Properties.ReadOnly = status;
            this.textEditApprovedByName.Properties.ReadOnly = status;
            this.textEditApprovedByDesignation.Properties.ReadOnly = status;

            this.spinEditDeviceDeptID.Properties.ReadOnly = status;

            checkEditCMDelegated.Properties.ReadOnly = status;
            checkEditIsActive.Properties.ReadOnly = status;
            checkEditIsVisible.Properties.ReadOnly = status;
            checkEditIsPayrollIncluded.Properties.ReadOnly = status;

        }


        #region "LayoutMethods"


        public void RestoreLayout(XtraForm frm)
        {
            this.layoutControl.RestoreLayout(frm.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder);
            //McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frm.Name,   this.layoutControlHeader);

        }
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
           this.layoutControl.RestoreLayout(frmName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            //McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName,  this.layoutControlHeader);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName, this.layoutControlHeader);
        }
        public void SaveLayout(XtraForm frm)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frm.Name, this.layoutControlHeader);

        }

        #endregion

        private void lookUpEditPreparedBy_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.SaveGridLayout(this.Name);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.textEditOfficeName = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemOfficeName = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.textEditShortname = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemAlias = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditPreparedByName = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemPreparedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditPreparedByDesignation = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemPreparedByDesignation = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditNotedByName = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemNotedByName = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditNotedByDesignation = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemNotedByDesignation = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditApprovedByName = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemApprovedByName = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditApprovedByDesignation = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemApprovedByDesignation = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditAddress = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemOfficeAddress = new DevExpress.XtraLayout.LayoutControlItem();
            this.textEditOfficeCode = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemOfficeCode = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPreparedByEmpId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditPreparedBy = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.xpDataViewEmployee = new DevExpress.Xpo.XPDataView(this.components);
            this.mcSearchLookUpEdit1View = new Enterprise.Controls.DerivedClasses.McGridView();
            this.layoutControlItemNotedBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditNotedByEmployeeID = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.layoutControlItemApprovedByEmpId = new DevExpress.XtraLayout.LayoutControlItem();
            this.lookUpEditApprovedBy = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView2 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.textEditEmailAddress = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlItemOfficeEmailAddress = new DevExpress.XtraLayout.LayoutControlItem();
            this.spinEditDeviceDeptID = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlItemDeviceDeptId = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditIsActive = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditIsVisible = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditCMDelegated = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.checkEditIsPayrollIncluded = new DevExpress.XtraEditors.CheckEdit();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditOfficeName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditShortname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAlias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPreparedByName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPreparedByDesignation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedByDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditNotedByName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedByName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditNotedByDesignation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedByDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApprovedByName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApprovedByDesignation.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByDesignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditOfficeCode.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedByEmpId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditNotedByEmployeeID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByEmpId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditApprovedBy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditEmailAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeEmailAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditDeviceDeptID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDeviceDeptId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsVisible.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditCMDelegated.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsPayrollIncluded.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemOfficeName,
            this.emptySpaceItem1,
            this.layoutControlItemPreparedBy,
            this.layoutControlItemPreparedByDesignation,
            this.layoutControlItemNotedByName,
            this.layoutControlItemNotedByDesignation,
            this.layoutControlItemApprovedByName,
            this.layoutControlItemApprovedByDesignation,
            this.layoutControlItemOfficeAddress,
            this.layoutControlItemOfficeCode,
            this.layoutControlItemAlias,
            this.layoutControlItemPreparedByEmpId,
            this.layoutControlItemNotedBy,
            this.layoutControlItemApprovedByEmpId,
            this.layoutControlItemOfficeEmailAddress,
            this.layoutControlItemDeviceDeptId,
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem4});
            this.Root.Size = new System.Drawing.Size(608, 395);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.checkEditIsPayrollIncluded);
            this.layoutControl.Controls.Add(this.checkEditCMDelegated);
            this.layoutControl.Controls.Add(this.checkEditIsVisible);
            this.layoutControl.Controls.Add(this.checkEditIsActive);
            this.layoutControl.Controls.Add(this.spinEditDeviceDeptID);
            this.layoutControl.Controls.Add(this.textEditEmailAddress);
            this.layoutControl.Controls.Add(this.textEditOfficeCode);
            this.layoutControl.Controls.Add(this.textEditAddress);
            this.layoutControl.Controls.Add(this.textEditApprovedByDesignation);
            this.layoutControl.Controls.Add(this.textEditApprovedByName);
            this.layoutControl.Controls.Add(this.textEditNotedByDesignation);
            this.layoutControl.Controls.Add(this.textEditNotedByName);
            this.layoutControl.Controls.Add(this.textEditPreparedByDesignation);
            this.layoutControl.Controls.Add(this.textEditPreparedByName);
            this.layoutControl.Controls.Add(this.textEditShortname);
            this.layoutControl.Controls.Add(this.textEditOfficeName);
            this.layoutControl.Controls.Add(this.lookUpEditPreparedBy);
            this.layoutControl.Controls.Add(this.lookUpEditNotedByEmployeeID);
            this.layoutControl.Controls.Add(this.lookUpEditApprovedBy);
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
            this.layoutControl.Size = new System.Drawing.Size(608, 395);
            // 
            // textEditOfficeName
            // 
            this.textEditOfficeName.Location = new System.Drawing.Point(145, 12);
            this.textEditOfficeName.Name = "textEditOfficeName";
            this.textEditOfficeName.Size = new System.Drawing.Size(451, 20);
            this.textEditOfficeName.StyleController = this.layoutControl;
            this.textEditOfficeName.TabIndex = 4;
            // 
            // layoutControlItemOfficeName
            // 
            this.layoutControlItemOfficeName.Control = this.textEditOfficeName;
            this.layoutControlItemOfficeName.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemOfficeName.Name = "layoutControlItemOfficeName";
            this.layoutControlItemOfficeName.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemOfficeName.Text = "Office Name";
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 360);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(588, 15);
            // 
            // textEditShortname
            // 
            this.textEditShortname.Location = new System.Drawing.Point(462, 36);
            this.textEditShortname.Name = "textEditShortname";
            this.textEditShortname.Size = new System.Drawing.Size(134, 20);
            this.textEditShortname.StyleController = this.layoutControl;
            this.textEditShortname.TabIndex = 5;
            // 
            // layoutControlItemAlias
            // 
            this.layoutControlItemAlias.Control = this.textEditShortname;
            this.layoutControlItemAlias.Location = new System.Drawing.Point(317, 24);
            this.layoutControlItemAlias.Name = "layoutControlItemAlias";
            this.layoutControlItemAlias.Size = new System.Drawing.Size(271, 24);
            this.layoutControlItemAlias.Text = "Shortname";
            // 
            // textEditPreparedByName
            // 
            this.textEditPreparedByName.Location = new System.Drawing.Point(145, 132);
            this.textEditPreparedByName.Name = "textEditPreparedByName";
            this.textEditPreparedByName.Size = new System.Drawing.Size(451, 20);
            this.textEditPreparedByName.StyleController = this.layoutControl;
            this.textEditPreparedByName.TabIndex = 6;
            // 
            // layoutControlItemPreparedBy
            // 
            this.layoutControlItemPreparedBy.Control = this.textEditPreparedByName;
            this.layoutControlItemPreparedBy.Location = new System.Drawing.Point(0, 120);
            this.layoutControlItemPreparedBy.Name = "layoutControlItemPreparedBy";
            this.layoutControlItemPreparedBy.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemPreparedBy.Text = "Prepared By Name";
            // 
            // textEditPreparedByDesignation
            // 
            this.textEditPreparedByDesignation.Location = new System.Drawing.Point(145, 156);
            this.textEditPreparedByDesignation.Name = "textEditPreparedByDesignation";
            this.textEditPreparedByDesignation.Size = new System.Drawing.Size(451, 20);
            this.textEditPreparedByDesignation.StyleController = this.layoutControl;
            this.textEditPreparedByDesignation.TabIndex = 7;
            // 
            // layoutControlItemPreparedByDesignation
            // 
            this.layoutControlItemPreparedByDesignation.Control = this.textEditPreparedByDesignation;
            this.layoutControlItemPreparedByDesignation.Location = new System.Drawing.Point(0, 144);
            this.layoutControlItemPreparedByDesignation.Name = "layoutControlItemPreparedByDesignation";
            this.layoutControlItemPreparedByDesignation.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemPreparedByDesignation.Text = "Prepared By Designation";
            // 
            // textEditNotedByName
            // 
            this.textEditNotedByName.Location = new System.Drawing.Point(145, 204);
            this.textEditNotedByName.Name = "textEditNotedByName";
            this.textEditNotedByName.Size = new System.Drawing.Size(451, 20);
            this.textEditNotedByName.StyleController = this.layoutControl;
            this.textEditNotedByName.TabIndex = 8;
            // 
            // layoutControlItemNotedByName
            // 
            this.layoutControlItemNotedByName.Control = this.textEditNotedByName;
            this.layoutControlItemNotedByName.Location = new System.Drawing.Point(0, 192);
            this.layoutControlItemNotedByName.Name = "layoutControlItemNotedByName";
            this.layoutControlItemNotedByName.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemNotedByName.Text = "Noted By Name";
            // 
            // textEditNotedByDesignation
            // 
            this.textEditNotedByDesignation.Location = new System.Drawing.Point(145, 228);
            this.textEditNotedByDesignation.Name = "textEditNotedByDesignation";
            this.textEditNotedByDesignation.Size = new System.Drawing.Size(451, 20);
            this.textEditNotedByDesignation.StyleController = this.layoutControl;
            this.textEditNotedByDesignation.TabIndex = 9;
            // 
            // layoutControlItemNotedByDesignation
            // 
            this.layoutControlItemNotedByDesignation.Control = this.textEditNotedByDesignation;
            this.layoutControlItemNotedByDesignation.Location = new System.Drawing.Point(0, 216);
            this.layoutControlItemNotedByDesignation.Name = "layoutControlItemNotedByDesignation";
            this.layoutControlItemNotedByDesignation.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemNotedByDesignation.Text = "Noted By Designation";
            // 
            // textEditApprovedByName
            // 
            this.textEditApprovedByName.Location = new System.Drawing.Point(145, 276);
            this.textEditApprovedByName.Name = "textEditApprovedByName";
            this.textEditApprovedByName.Size = new System.Drawing.Size(451, 20);
            this.textEditApprovedByName.StyleController = this.layoutControl;
            this.textEditApprovedByName.TabIndex = 10;
            // 
            // layoutControlItemApprovedByName
            // 
            this.layoutControlItemApprovedByName.Control = this.textEditApprovedByName;
            this.layoutControlItemApprovedByName.Location = new System.Drawing.Point(0, 264);
            this.layoutControlItemApprovedByName.Name = "layoutControlItemApprovedByName";
            this.layoutControlItemApprovedByName.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemApprovedByName.Text = "Approved By Name";
            // 
            // textEditApprovedByDesignation
            // 
            this.textEditApprovedByDesignation.Location = new System.Drawing.Point(145, 300);
            this.textEditApprovedByDesignation.Name = "textEditApprovedByDesignation";
            this.textEditApprovedByDesignation.Size = new System.Drawing.Size(451, 20);
            this.textEditApprovedByDesignation.StyleController = this.layoutControl;
            this.textEditApprovedByDesignation.TabIndex = 11;
            // 
            // layoutControlItemApprovedByDesignation
            // 
            this.layoutControlItemApprovedByDesignation.Control = this.textEditApprovedByDesignation;
            this.layoutControlItemApprovedByDesignation.Location = new System.Drawing.Point(0, 288);
            this.layoutControlItemApprovedByDesignation.Name = "layoutControlItemApprovedByDesignation";
            this.layoutControlItemApprovedByDesignation.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemApprovedByDesignation.Text = "Approved By Designation";
            // 
            // textEditAddress
            // 
            this.textEditAddress.Location = new System.Drawing.Point(145, 60);
            this.textEditAddress.Name = "textEditAddress";
            this.textEditAddress.Size = new System.Drawing.Size(451, 20);
            this.textEditAddress.StyleController = this.layoutControl;
            this.textEditAddress.TabIndex = 12;
            // 
            // layoutControlItemOfficeAddress
            // 
            this.layoutControlItemOfficeAddress.Control = this.textEditAddress;
            this.layoutControlItemOfficeAddress.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItemOfficeAddress.Name = "layoutControlItemOfficeAddress";
            this.layoutControlItemOfficeAddress.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemOfficeAddress.Text = "Office Address";
            // 
            // textEditOfficeCode
            // 
            this.textEditOfficeCode.Location = new System.Drawing.Point(145, 36);
            this.textEditOfficeCode.Name = "textEditOfficeCode";
            this.textEditOfficeCode.Size = new System.Drawing.Size(180, 20);
            this.textEditOfficeCode.StyleController = this.layoutControl;
            this.textEditOfficeCode.TabIndex = 13;
            // 
            // layoutControlItemOfficeCode
            // 
            this.layoutControlItemOfficeCode.Control = this.textEditOfficeCode;
            this.layoutControlItemOfficeCode.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItemOfficeCode.Name = "layoutControlItemOfficeCode";
            this.layoutControlItemOfficeCode.Size = new System.Drawing.Size(317, 24);
            this.layoutControlItemOfficeCode.Text = "Office Code";
            // 
            // layoutControlItemPreparedByEmpId
            // 
            this.layoutControlItemPreparedByEmpId.Control = this.lookUpEditPreparedBy;
            this.layoutControlItemPreparedByEmpId.Location = new System.Drawing.Point(0, 96);
            this.layoutControlItemPreparedByEmpId.Name = "layoutControlItemPreparedByEmpId";
            this.layoutControlItemPreparedByEmpId.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemPreparedByEmpId.Text = "Prepared By Employee";
            // 
            // lookUpEditPreparedBy
            // 
            this.lookUpEditPreparedBy.EditValue = "";
            this.lookUpEditPreparedBy.Location = new System.Drawing.Point(145, 108);
            this.lookUpEditPreparedBy.Name = "lookUpEditPreparedBy";
            this.lookUpEditPreparedBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPreparedBy.Properties.DataSource = this.xpDataViewEmployee;
            this.lookUpEditPreparedBy.Properties.DisplayMember = "EmployeeName";
            this.lookUpEditPreparedBy.Properties.NullText = "";
            this.lookUpEditPreparedBy.Properties.PopupView = this.mcSearchLookUpEdit1View;
            this.lookUpEditPreparedBy.Properties.ValueMember = "EmployeeId";
            this.lookUpEditPreparedBy.Size = new System.Drawing.Size(451, 20);
            this.lookUpEditPreparedBy.StyleController = this.layoutControl;
            this.lookUpEditPreparedBy.TabIndex = 14;
            this.lookUpEditPreparedBy.Popup += new System.EventHandler(this.lookUpEditPreparedBy_Popup);
            this.lookUpEditPreparedBy.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditPreparedBy_CloseUp);
            this.lookUpEditPreparedBy.EditValueChanged += new System.EventHandler(this.lookUpEditPreparedBy_EditValueChanged);
            // 
            // xpDataViewEmployee
            // 
            this.xpDataViewEmployee.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("EmployeeId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("EmployeeName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Designation", typeof(string))});
            // 
            // mcSearchLookUpEdit1View
            // 
            this.mcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcSearchLookUpEdit1View.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEdit1View.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcSearchLookUpEdit1View.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcSearchLookUpEdit1View.GridViewVisibleWidth = 0;
            this.mcSearchLookUpEdit1View.IsLandscape = false;
            this.mcSearchLookUpEdit1View.IsLayoutChanged = false;
            this.mcSearchLookUpEdit1View.Name = "mcSearchLookUpEdit1View";
            this.mcSearchLookUpEdit1View.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.Columns.StoreAppearance = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreAllOptions = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreAppearance = true;
            this.mcSearchLookUpEdit1View.OptionsLayout.StoreFormatRules = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.EnableGroupRowMenu = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowFooterItem = true;
            this.mcSearchLookUpEdit1View.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcSearchLookUpEdit1View.OptionsPrint.AutoWidth = false;
            this.mcSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcSearchLookUpEdit1View.OptionsView.ColumnAutoWidth = false;
            this.mcSearchLookUpEdit1View.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcSearchLookUpEdit1View.OptionsView.RowAutoHeight = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowFooter = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupedColumns = true;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            this.mcSearchLookUpEdit1View.OptionsView.ShowViewCaption = true;
            this.mcSearchLookUpEdit1View.ParentFormName = null;
            this.mcSearchLookUpEdit1View.ReportName = null;
            this.mcSearchLookUpEdit1View.session = null;
            this.mcSearchLookUpEdit1View.SourceViewName = null;
            this.mcSearchLookUpEdit1View.ViewSubTitle = null;
            this.mcSearchLookUpEdit1View.ViewTitle = null;
            this.mcSearchLookUpEdit1View.XMLGridLayoutPath = null;
            // 
            // layoutControlItemNotedBy
            // 
            this.layoutControlItemNotedBy.Control = this.lookUpEditNotedByEmployeeID;
            this.layoutControlItemNotedBy.Location = new System.Drawing.Point(0, 168);
            this.layoutControlItemNotedBy.Name = "layoutControlItemNotedBy";
            this.layoutControlItemNotedBy.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemNotedBy.Text = "Noted By EmpIoyee";
            // 
            // lookUpEditNotedByEmployeeID
            // 
            this.lookUpEditNotedByEmployeeID.EditValue = "";
            this.lookUpEditNotedByEmployeeID.Location = new System.Drawing.Point(145, 180);
            this.lookUpEditNotedByEmployeeID.Name = "lookUpEditNotedByEmployeeID";
            this.lookUpEditNotedByEmployeeID.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditNotedByEmployeeID.Properties.DataSource = this.xpDataViewEmployee;
            this.lookUpEditNotedByEmployeeID.Properties.DisplayMember = "EmployeeName";
            this.lookUpEditNotedByEmployeeID.Properties.PopupView = this.mcGridView1;
            this.lookUpEditNotedByEmployeeID.Properties.ValueMember = "EmployeeId";
            this.lookUpEditNotedByEmployeeID.Size = new System.Drawing.Size(451, 20);
            this.lookUpEditNotedByEmployeeID.StyleController = this.layoutControl;
            this.lookUpEditNotedByEmployeeID.TabIndex = 15;
            this.lookUpEditNotedByEmployeeID.Popup += new System.EventHandler(this.lookUpEditNotedByEmployeeID_Popup);
            this.lookUpEditNotedByEmployeeID.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditNotedByEmployeeID_CloseUp);
            this.lookUpEditNotedByEmployeeID.EditValueChanged += new System.EventHandler(this.lookUpEditNotedByEmployeeID_EditValueChanged);
            // 
            // mcGridView1
            // 
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView1.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView1.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView1.GridViewVisibleWidth = 0;
            this.mcGridView1.IsLandscape = false;
            this.mcGridView1.IsLayoutChanged = false;
            this.mcGridView1.Name = "mcGridView1";
            this.mcGridView1.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView1.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreAllOptions = true;
            this.mcGridView1.OptionsLayout.StoreAppearance = true;
            this.mcGridView1.OptionsLayout.StoreFormatRules = true;
            this.mcGridView1.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView1.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView1.OptionsMenu.ShowFooterItem = true;
            this.mcGridView1.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView1.OptionsPrint.AutoWidth = false;
            this.mcGridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView1.OptionsView.ColumnAutoWidth = false;
            this.mcGridView1.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView1.OptionsView.RowAutoHeight = true;
            this.mcGridView1.OptionsView.ShowFooter = true;
            this.mcGridView1.OptionsView.ShowGroupedColumns = true;
            this.mcGridView1.OptionsView.ShowGroupPanel = false;
            this.mcGridView1.OptionsView.ShowViewCaption = true;
            this.mcGridView1.ParentFormName = null;
            this.mcGridView1.ReportName = null;
            this.mcGridView1.session = null;
            this.mcGridView1.SourceViewName = null;
            this.mcGridView1.ViewSubTitle = null;
            this.mcGridView1.ViewTitle = null;
            this.mcGridView1.XMLGridLayoutPath = null;
            // 
            // layoutControlItemApprovedByEmpId
            // 
            this.layoutControlItemApprovedByEmpId.Control = this.lookUpEditApprovedBy;
            this.layoutControlItemApprovedByEmpId.Location = new System.Drawing.Point(0, 240);
            this.layoutControlItemApprovedByEmpId.Name = "layoutControlItemApprovedByEmpId";
            this.layoutControlItemApprovedByEmpId.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemApprovedByEmpId.Text = "Approved By EmpIoyee";
            // 
            // lookUpEditApprovedBy
            // 
            this.lookUpEditApprovedBy.EditValue = "";
            this.lookUpEditApprovedBy.Location = new System.Drawing.Point(145, 252);
            this.lookUpEditApprovedBy.Name = "lookUpEditApprovedBy";
            this.lookUpEditApprovedBy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditApprovedBy.Properties.DataSource = this.xpDataViewEmployee;
            this.lookUpEditApprovedBy.Properties.DisplayMember = "EmployeeName";
            this.lookUpEditApprovedBy.Properties.PopupView = this.mcGridView2;
            this.lookUpEditApprovedBy.Properties.ValueMember = "EmployeeId";
            this.lookUpEditApprovedBy.Size = new System.Drawing.Size(451, 20);
            this.lookUpEditApprovedBy.StyleController = this.layoutControl;
            this.lookUpEditApprovedBy.TabIndex = 16;
            this.lookUpEditApprovedBy.Popup += new System.EventHandler(this.lookUpEditApprovedBy_Popup);
            this.lookUpEditApprovedBy.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditApprovedBy_CloseUp);
            this.lookUpEditApprovedBy.EditValueChanged += new System.EventHandler(this.lookUpEditApprovedBy_EditValueChanged);
            // 
            // mcGridView2
            // 
            this.mcGridView2.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView2.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView2.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView2.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView2.GridViewVisibleWidth = 0;
            this.mcGridView2.IsLandscape = false;
            this.mcGridView2.IsLayoutChanged = false;
            this.mcGridView2.Name = "mcGridView2";
            this.mcGridView2.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView2.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView2.OptionsLayout.StoreAllOptions = true;
            this.mcGridView2.OptionsLayout.StoreAppearance = true;
            this.mcGridView2.OptionsLayout.StoreFormatRules = true;
            this.mcGridView2.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView2.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView2.OptionsMenu.ShowFooterItem = true;
            this.mcGridView2.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView2.OptionsPrint.AutoWidth = false;
            this.mcGridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView2.OptionsView.ColumnAutoWidth = false;
            this.mcGridView2.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView2.OptionsView.RowAutoHeight = true;
            this.mcGridView2.OptionsView.ShowFooter = true;
            this.mcGridView2.OptionsView.ShowGroupedColumns = true;
            this.mcGridView2.OptionsView.ShowGroupPanel = false;
            this.mcGridView2.OptionsView.ShowViewCaption = true;
            this.mcGridView2.ParentFormName = null;
            this.mcGridView2.ReportName = null;
            this.mcGridView2.session = null;
            this.mcGridView2.SourceViewName = null;
            this.mcGridView2.ViewSubTitle = null;
            this.mcGridView2.ViewTitle = null;
            this.mcGridView2.XMLGridLayoutPath = null;
            // 
            // textEditEmailAddress
            // 
            this.textEditEmailAddress.Location = new System.Drawing.Point(145, 84);
            this.textEditEmailAddress.Name = "textEditEmailAddress";
            this.textEditEmailAddress.Size = new System.Drawing.Size(451, 20);
            this.textEditEmailAddress.StyleController = this.layoutControl;
            this.textEditEmailAddress.TabIndex = 17;
            // 
            // layoutControlItemOfficeEmailAddress
            // 
            this.layoutControlItemOfficeEmailAddress.Control = this.textEditEmailAddress;
            this.layoutControlItemOfficeEmailAddress.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItemOfficeEmailAddress.Name = "layoutControlItemOfficeEmailAddress";
            this.layoutControlItemOfficeEmailAddress.Size = new System.Drawing.Size(588, 24);
            this.layoutControlItemOfficeEmailAddress.Text = "Office Email Address";
            // 
            // spinEditDeviceDeptID
            // 
            this.spinEditDeviceDeptID.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spinEditDeviceDeptID.Location = new System.Drawing.Point(145, 324);
            this.spinEditDeviceDeptID.Name = "spinEditDeviceDeptID";
            this.spinEditDeviceDeptID.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinEditDeviceDeptID.Size = new System.Drawing.Size(156, 20);
            this.spinEditDeviceDeptID.StyleController = this.layoutControl;
            this.spinEditDeviceDeptID.TabIndex = 18;
            // 
            // layoutControlItemDeviceDeptId
            // 
            this.layoutControlItemDeviceDeptId.Control = this.spinEditDeviceDeptID;
            this.layoutControlItemDeviceDeptId.Location = new System.Drawing.Point(0, 312);
            this.layoutControlItemDeviceDeptId.Name = "layoutControlItemDeviceDeptId";
            this.layoutControlItemDeviceDeptId.Size = new System.Drawing.Size(293, 24);
            this.layoutControlItemDeviceDeptId.Text = "Device Dept ID#";
            // 
            // checkEditIsActive
            // 
            this.checkEditIsActive.Location = new System.Drawing.Point(305, 324);
            this.checkEditIsActive.Name = "checkEditIsActive";
            this.checkEditIsActive.Properties.Caption = "Active";
            this.checkEditIsActive.Size = new System.Drawing.Size(143, 20);
            this.checkEditIsActive.StyleController = this.layoutControl;
            this.checkEditIsActive.TabIndex = 19;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.checkEditIsActive;
            this.layoutControlItem1.Location = new System.Drawing.Point(293, 312);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(147, 24);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // checkEditIsVisible
            // 
            this.checkEditIsVisible.Location = new System.Drawing.Point(452, 324);
            this.checkEditIsVisible.Name = "checkEditIsVisible";
            this.checkEditIsVisible.Properties.Caption = "Visible";
            this.checkEditIsVisible.Size = new System.Drawing.Size(144, 20);
            this.checkEditIsVisible.StyleController = this.layoutControl;
            this.checkEditIsVisible.TabIndex = 20;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.checkEditIsVisible;
            this.layoutControlItem2.Location = new System.Drawing.Point(440, 312);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(148, 24);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // checkEditCMDelegated
            // 
            this.checkEditCMDelegated.Location = new System.Drawing.Point(12, 348);
            this.checkEditCMDelegated.Name = "checkEditCMDelegated";
            this.checkEditCMDelegated.Properties.Caption = "CM Delegated";
            this.checkEditCMDelegated.Size = new System.Drawing.Size(289, 20);
            this.checkEditCMDelegated.StyleController = this.layoutControl;
            this.checkEditCMDelegated.TabIndex = 21;
            this.checkEditCMDelegated.ToolTip = "City Mayor Delegated";
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.checkEditCMDelegated;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 336);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(293, 24);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // checkEditIsPayrollIncluded
            // 
            this.checkEditIsPayrollIncluded.Location = new System.Drawing.Point(305, 348);
            this.checkEditIsPayrollIncluded.Name = "checkEditIsPayrollIncluded";
            this.checkEditIsPayrollIncluded.Properties.Caption = "Payroll";
            this.checkEditIsPayrollIncluded.Size = new System.Drawing.Size(291, 20);
            this.checkEditIsPayrollIncluded.StyleController = this.layoutControl;
            this.checkEditIsPayrollIncluded.TabIndex = 22;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.checkEditIsPayrollIncluded;
            this.layoutControlItem4.Location = new System.Drawing.Point(293, 336);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(295, 24);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // xctlOffice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "xctlOffice";
            this.Size = new System.Drawing.Size(608, 395);
            this.Load += new System.EventHandler(this.xctlOffice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditOfficeName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditShortname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAlias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPreparedByName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPreparedByDesignation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedByDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditNotedByName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedByName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditNotedByDesignation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedByDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApprovedByName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditApprovedByDesignation.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByDesignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditOfficeCode.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPreparedByEmpId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPreparedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemNotedBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditNotedByEmployeeID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemApprovedByEmpId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditApprovedBy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditEmailAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemOfficeEmailAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditDeviceDeptID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemDeviceDeptId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsActive.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsVisible.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditCMDelegated.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditIsPayrollIncluded.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            this.ResumeLayout(false);

        }

        private void lookUpEditPreparedBy_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.RestoreGridLayout(this.Name);
        }

        private void lookUpEditNotedByEmployeeID_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.SaveGridLayout(this.Name);
        }

        private void lookUpEditNotedByEmployeeID_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.RestoreGridLayout(this.Name);
        }

        private void lookUpEditApprovedBy_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.SaveGridLayout(this.Name);
        }

        private void lookUpEditApprovedBy_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.RestoreGridLayout(this.Name);
        }

        private void xctlOffice_Load(object sender, EventArgs e)
        {

        }
    }
}

