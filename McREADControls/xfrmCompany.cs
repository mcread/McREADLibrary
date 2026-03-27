using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO ;

namespace Enterprise.Controls
{
    public partial class xfrmCompany : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmCompany()
        {
            InitializeComponent();
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        }
        public Company Company
        {
            get;
            set;
        }
        private void xfrmCompany_Load(object sender, EventArgs e)
        {
            this.xctlCompany1.RestoreLayout(this.Name.ToString());
            this.xctlCompany1.DisplayCompany(Enterprise.Controls.Globals.DefaultBranch.CompanyId);

        }



        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlCompany1.SaveLayout(this.Name.ToString());
            this.xctlCompany1.xctlContactInfo1.SaveLayout(this.Name.ToString() + "1");
            this.xctlCompany1.xctlContactInfo2.SaveLayout(this.Name.ToString() + "2");
            this.DialogResult = System.Windows.Forms.DialogResult.Abort;
            this.Close();
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        
            //Enterprise.Controls.Globals.CompanyLookUpRefresh();

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();

        }

        private void xctlCompany1_OnCompanyNameUpdatedEvent(object sender, EventArgs e)
        {
            this.iSave.Enabled = true;
        }

        private void xfrmCompany_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            this.xctlCompany1.SaveContactPerson();
            this.xctlCompany1.SaveCompanyContactInfo();
            this.Company = this.xctlCompany1.SaveCompany(this.Tag as Personnel);
        }

        private void xfrmCompany_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.xctlCompany1.SaveLayout(this.Name);
        }

        private void xfrmCompany_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.xctlCompany1.RestoreLayout(this.Name);
        }

        private void xctlCompany1_Load(object sender, EventArgs e)
        {

        }
    }
}
