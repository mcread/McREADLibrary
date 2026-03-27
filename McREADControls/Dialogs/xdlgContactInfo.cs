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

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgContactInfo : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public    ContactInfo contactInfo
        {
            get;
            set;
        }

        public  int? CustomerId
        {
            get;
            set;
        }
        public int? ProviderId
        {
            get;
            set;
        }


        public xdlgContactInfo()
        {
            InitializeComponent();
            
        }

        public xdlgContactInfo(int? customerId, int? providerId)
        {
            InitializeComponent();
            if (customerId != null)
            {
                CustomerId = customerId;
                var customer = Customer.GetByCustomerId(Convert.ToInt32(customerId));
                this.xctlContactInfo1.contactInfo = ContactInfo.Get2ndAddressByCustomer(customer: customer);
                if (this.xctlContactInfo1.contactInfo != null)
                    this.xctlContactInfo1.DisplayContactInfo(contactInfo: this.xctlContactInfo1.contactInfo);
            }

        }
        private void xdlgContactInfo_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            contactInfo = this.xctlContactInfo1.SaveContactInfo(customerId:CustomerId,providerId:ProviderId);
            this.DialogResult= DialogResult.OK;
            this.Close();
        }

        private void xdlgContactInfo_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xdlgContactInfo_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }


        public void SaveLayout(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.xctlContactInfo1.SaveLayout(this.Name.ToString(),IsSaveToCommon:IsSaveToCommon);
        }

        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
            {
                McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
                this.xctlContactInfo1.RestoreLayout(this.Name.ToString(),IsRestoreFromCommon:IsRestoreFromCommon );
            }
        }

    }
}
