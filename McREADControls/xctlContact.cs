using System;
using System.Collections.Generic;
using System.Linq;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Controls.Helpers;

namespace McREAD.Controls
{
    public partial class xctlContact : McREAD.Controls.DerivedClasses.McControl
    { 
        public xctlContact()
        {
            InitializeComponent();
            //this.layoutControl1.SetLayoutControlDefaultOptions();
        }


        public Branch HomeBranch
        {
            get { return homeBranch; }
            set
            {
                homeBranch = value;
            }
        }

        Branch homeBranch;
        public Contact contact;
        public ContactInfo contactinfo;
        public bool IsSalesAgent;

        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
           this.layoutControl.RestoreLayoutFromXML(frmName, HomeFolder: McREAD.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControl, HomeFolder: McREAD.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        private void xctlContactInfo1_Load(object sender, EventArgs e)
        {
            if (!Globals.IsInDesignMode())
            {
                this.xctlContactInfo1.LoadRefs();
                this.lookUpEditHomeBranch.Properties.DataSource = McREAD.Controls.Globals.BranchLookUp;
            }
        }

        private void lookUpEditHomeBranch_EditValueChanged(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.LookUpEdit obj = sender as DevExpress.XtraEditors.LookUpEdit;
            this.HomeBranch = Branch.GetByBranchId(Convert.ToInt32(obj.EditValue));
        }

        public bool IsPhotoPresent
        {
            get; set;
        }
        private void imageEditPhoto_Properties_EditValueChanged(object sender, EventArgs e)
        {
            IsPhotoPresent = true;
        }

        private void xctlNameInfo1_Leave(object sender, EventArgs e)
        {

        }
    }
}
