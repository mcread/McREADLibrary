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
    public partial class xfrmCustomer : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmCustomer()
        {
            InitializeComponent();
            this.RestoreLayout();
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
          //  this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.ShowCommonLayoutButton(true);
        }

        public bool IsEdit
        {
            get;
            set;
        }

        public Customer Customer
        {
            get;
            set;
        }




        public void SaveLayout(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            this.xctlCustomer1.SaveLayout(this.Name.ToString());
            this.xctlCustomer1.xctlContactInfo1.SaveLayout(this.Name.ToString() + "1");
            this.xctlCustomer1.xctlContactInfo2.SaveLayout(this.Name.ToString() + "2");
        }

        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
            {
                McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
                this.xctlCustomer1.RestoreLayout(this.Name.ToString());
                this.xctlCustomer1.xctlContactInfo1.RestoreLayout(this.Name.ToString() + "1");
                this.xctlCustomer1.xctlContactInfo2.RestoreLayout(this.Name.ToString() + "2");
            }
        }


        private void xctlCustomer1_OnCustomerNameUpdatedEvent(object sender, EventArgs e)
        {
            this.iSave.Enabled = true;
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
        }

     

        private void xfrmCustomer_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xfrmCustomer_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        private void iSaveCustomer_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlCustomer1.SaveContactPerson();
            this.xctlCustomer1.SaveCustomerContactInfo();
            this.Customer = this.xctlCustomer1.SaveCustomer(this.Tag as Personnel, IsEdit: IsEdit);
            Enterprise.Controls.Globals.CustomerLookUpRefresh();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }
    }
}
