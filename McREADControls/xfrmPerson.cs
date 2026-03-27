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
    public partial class xfrmPerson : DevExpress.XtraEditors.XtraForm
    {
        public xfrmPerson()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
            {
                this.xctlContact1.xctlNameInfo1.RestoreLayout(this.xctlContact1.Name);
                this.xctlContact1.xctlContactInfo1.RestoreLayout(this.xctlContact1.Name);
                this.xctlContact1.RestoreLayout(this.Name);
            }
        }
        public Personnel Person
        {
            get;
            set;
        }

        bool IsPhotoPresent = false;
        public void LoadPerson(int personnelId)
        {
            Person = this.xctlContact1.xctlNameInfo1.DisplayAsPerson(personnelId);
            if (Person != null)
                if (Person.Signature != null)
                {
                    xctlContact1.imageEditSignature.EditValue = McREAD.Utilities.MoreFunctions.ByteArrayToImage(this.Person.Signature);
                }
            if (Person.Photo != null)
            {
                IsPhotoPresent = true;
                xctlContact1.imageEditPhoto.EditValue = McREAD.Utilities.MoreFunctions.ByteArrayToImage(Person.Photo);
            }

            this.xctlContact1.checkEditIsActive.Checked = Person.IsActive;
            this.xctlContact1.lookUpEditHomeBranch.EditValue = Person.BranchId;
            if (this.xctlContact1.xctlNameInfo1.person.ContactInfoId != null)
                this.xctlContact1.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(this.xctlContact1.xctlNameInfo1.person.ContactInfoId));

        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           this.Close();
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (MessageBox.Show("About to save", "Personnel Update", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    try
                    {
                        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                        Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;


                        xctlContact1.xctlContactInfo1.SaveContactInfo();
                        if (xctlContact1.xctlContactInfo1.contactInfo != null)
                            xctlContact1.xctlNameInfo1.contactInfoId = xctlContact1.xctlContactInfo1.contactInfo.ContactInfoId;
                        this.Person = xctlContact1.xctlNameInfo1.SaveAsPerson();

                        Enterprise.Controls.Globals.PersonnelLookUpRefresh();

                        if (xctlContact1.imageEditSignature.EditValue != null)
                        {
                            this.Person.Signature = McREAD.Utilities.MoreFunctions.ImageToByteArray(xctlContact1.imageEditSignature.EditValue as Image); // Functions.ConvertImageToByte(ref xctlContact1.imageEditSignature.EditValue as Image);
                                                                                                                                                         //this.Person.Save();
                        }

                        if (xctlContact1.imageEditPhoto.EditValue != null)
                        {
                            if (xctlContact1.IsPhotoPresent)
                                this.Person.Photo = McREAD.Utilities.MoreFunctions.ImageToByteArray(xctlContact1.imageEditPhoto.EditValue as Image); // Func tions.ConvertImageToByte(ref xctlContact1.imageEditSignature.EditValue as Image);
                        }
                        else
                            this.Person.Photo = null;

                        if (this.xctlContact1.HomeBranch != null)
                            this.Person.BranchId = this.xctlContact1.HomeBranch.BranchId;
                        this.Person.IsActive = this.xctlContact1.checkEditIsActive.Checked;
                        this.Person.Save();
                        this.Person.Reload();
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        this.Close();
                        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                        Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;


                    }
                    catch (Exception err)
                    {
                        Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                        Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                        Enterprise.Controls.Globals.LogError(err);
                        MessageBox.Show(err.Message);

                    }
                }
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
   
        }

        private void xfrmPerson_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.xctlContact1.xctlNameInfo1.SaveLayout(this.xctlContact1.Name);
            this.xctlContact1.xctlContactInfo1.SaveLayout(this.xctlContact1.Name);
            this.xctlContact1.SaveLayout(this.Name);
        }

        private void XctlContact1_Load(object sender, EventArgs e)
        {
            
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
