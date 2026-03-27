using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO ;
using McREAD.Utilities;

namespace Enterprise.UI.Dialogs
{
    public partial class xfrmBiometricDeviceUser : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmBiometricDeviceUser()
        {
            InitializeComponent();
            RestoreLayout();
        }
        public Types.Generated.XPO.Timekeeping.Timekeeping_User Person
        {
            get;
            set;
        }
   
        public void LoadPerson(int personnelId)
        {
            this.xctlContact1.xctlNameInfo1.DisplayAsPerson(personnelId);
            if (Person!=null)
                if (Person.Photo != null)
                { }
            if (this.xctlContact1.xctlNameInfo1.person.ContactInfoId != null)
                this.xctlContact1.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(this.xctlContact1.xctlNameInfo1.person.ContactInfoId));

            
        }

       

        private void xfrmPerson_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        public void SaveLayout()
        {
            this.xctlContact1.xctlNameInfo1.SaveLayout(this.Name + "." + this.xctlContact1.Name);
            this.xctlContact1.xctlContactInfo1.SaveLayout(this.Name + "." + this.xctlContact1.Name);
            this.xctlContact1.SaveLayout(this.Name);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }

        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContact1.xctlNameInfo1.RestoreLayout(this.Name + "." + this.xctlContact1.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContact1.xctlContactInfo1.RestoreLayout(this.Name + "." + this.xctlContact1.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContact1.RestoreLayout(this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName.Trim() + "." + Application.ProductName.Trim() + "." + this.Name, this);

        }

        private void iSaveLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveLayout();
        }

        private void xfrmBiometricDeviceUser_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (textEditUserId.EditValue == null)
            {
                MessageBox.Show("User Id cannot be empty. Please enter user Id");
                return;
            }

            if (MessageBox.Show("About to save", "Biometric Device User Update", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            {
                xctlContact1.xctlContactInfo1.SaveContactInfo();
                if (xctlContact1.xctlContactInfo1.contactInfo != null)
                    xctlContact1.xctlNameInfo1.contactInfoId = xctlContact1.xctlContactInfo1.contactInfo.ContactInfoId;
                xctlContact1.xctlNameInfo1.SaveAsBiometricUser(Convert.ToInt32(this.textEditUserId.EditValue));
                Enterprise.Controls.Globals.PersonnelLookUpRefresh();
                // this.Person.Signature = Functions.ConvertImageToByte(ref xctlContact1.imageEditSignature.EditValue as Image);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }

        }

        private void xfrmBiometricDeviceUser_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }

        private void xfrmBiometricDeviceUser_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            RestoreLayout();
        }
    }
}
