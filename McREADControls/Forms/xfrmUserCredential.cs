using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using System.DirectoryServices;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmUserCredential : Enterprise.Controls.Forms.xdlgLogin
    {
        public string formName
        {
            get;
            set;
        }


        public xfrmUserCredential()
        {
            InitializeComponent();
        }
        public xfrmUserCredential(string formName)
        {
            this.formName = formName;
            InitializeComponent();
        }
        protected override void simpleButtonLogin_Click(object sender, EventArgs e)
        {
            bool isChangePassword = false;
            if (textEditPassword.Text != textEditReTypePassword.Text)
                MessageBox.Show("Password will not be changed");

            this.Personnel.Username = this.textEditUsername.Text.ToString();
            if (textEditPassword.Text == textEditReTypePassword.Text)
            {
                this.Personnel.Password = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString().Trim());
                isChangePassword = true;
            }
            if (this.lookUpEditAccessRole.EditValue != null)
            {
                if (!string.IsNullOrEmpty(this.lookUpEditAccessRole.EditValue.ToString()))
                {
                    this.Personnel.AccessRoleId = Convert.ToString(this.lookUpEditAccessRole.EditValue);
                    this.Personnel.Save();
                    this.Personnel.Reload();
                    if (this.Personnel.AccessRoleId.Contains(Convert.ToInt32(Enterprise.Controls.AccessRole.Admin).ToString()))
                    {
                        List<DirectoryEntry> userList = McREAD.Utilities.CFunctions.GetActiveMachineUsers();
                        foreach (DirectoryEntry user in userList)
                            if (user.Name.ToLower().Equals(this.Personnel.Username.Trim().ToLower()))
                            {
                                McREAD.Utilities.CFunctions.SetFolderPermission(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD", System.Security.AccessControl.FileSystemRights.FullControl, userName: Personnel.Username.Trim()); ;
                                MessageBox.Show("User " + user.Username + " was granted full permission to " + Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD");
                            }
                    }
                }
            }
            else
            {
                if (isChangePassword)
                {
                    this.Personnel.Save();
                    this.Personnel.Reload();
                }
            }

            MessageBox.Show("User Credential Changed Successfully");

        }

        public void ChangeCaption(string caption)
        {
            this.Text = caption;
        }

        public void UsernameFlagReadOnly(bool flag)
        {
            textEditUsername.Properties.ReadOnly = flag; ;
        }

        public override void xdlgLogin_Load(object sender, EventArgs e)
        {
            // GetAccessRoles();
            this.lookUpEditAccessRole.EditValue = this.Personnel.AccessRoleId;
            //this.lookUpEditAccessRole.Text = GetAccessRoles();
            if (Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)) || Enterprise.Controls.Globals.IsConfigure)
                this.layoutControlItemAccessRole.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            else
                this.layoutControlItemAccessRole.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        }
        public string GetAccessRoles()
        {
            var st = string.Empty;
            string sts = string.Empty;
            if (this.Personnel.AccessRoleId != null)
                foreach (ViewRecord item in this.xpView1)
                {                    //  foreach (string accessPrmission in mi)
                    //  {
                    if (this.Personnel.AccessRoleId.Contains(item["AccessRoleId"].ToString().Trim()))
                    {
                        st += item["AccessRoleId"].ToString();
                        sts += sts != string.Empty ? ", " : string.Empty + item["Description"].ToString();
                    }

                }


            return sts;
        }
        private void xfrmUserCredential_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
                this.SaveLayout();
        }

        private void lookUpEditAccessRole_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            // lookUpEditAccessRole.SaveGridLayout(this.Name);
        }

        private void lookUpEditAccessRole_Popup(object sender, EventArgs e)
        {
            //  lookUpEditAccessRole.RestoreGridLayout(this.Name);
        }

        private void xfrmUserCredential_Load(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }
        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            if (formName == string.Empty)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.formName, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void SaveLayout()
        {
            if (formName == string.Empty)
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.formName, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void lookUpEditAccessRole_EditValueChanged(object sender, EventArgs e)
        {
            // GetAccessRoles();
        }
    }
}
