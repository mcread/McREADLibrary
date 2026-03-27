using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO ;

namespace Enterprise.UI.Dialogs
{
    public partial class xfrmContact : DevExpress.XtraEditors.XtraForm
    {
        public xfrmContact()
        {
            InitializeComponent();
            this.xctlContact1.xctlNameInfo1.RestoreLayout(this.xctlContact1.Name );
            this.xctlContact1.xctlContactInfo1.RestoreLayout(this.xctlContact1.Name);
            this.xctlContact1.RestoreLayout(this.Name);
            
        }

        public Contact Contact
        {
            get;
            set;
        }
        public int? HomeProviderId
        { get; set; }

        public int? HomeCustomerId
        { get; set; }

        public void LoadContact(int contactId)
        {
            this.xctlContact1.xctlNameInfo1.DisplayAsContact(contactId);
            //if (Contact != null)
            //    if (Contact.Photo != null)
            //    { }
            if (this.xctlContact1.xctlNameInfo1.contact.ContactInfoId != null)
                this.xctlContact1.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(this.xctlContact1.xctlNameInfo1.contact.ContactInfoId));


        }

        private void simpleButtonSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to save", "Contact Update", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            {
                xctlContact1.xctlContactInfo1.SaveContactInfo();
                if (xctlContact1.xctlContactInfo1.contactInfo != null)
                    xctlContact1.xctlNameInfo1.contactInfoId = xctlContact1.xctlContactInfo1.contactInfo.ContactInfoId;
                this.Contact =  xctlContact1.xctlNameInfo1.SaveAsContact();
                this.Contact.ProviderId = HomeProviderId;
                this.Contact.CustomerId = HomeCustomerId;
                this.Contact.Save();
                Enterprise.Controls.Globals.ContactLookUpRefresh();

                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();

            }
        }

        private void xfrmContact_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.xctlContact1.xctlNameInfo1.SaveLayout(this.xctlContact1.Name );
            this.xctlContact1.xctlContactInfo1.SaveLayout(this.xctlContact1.Name);
            this.xctlContact1.SaveLayout(this.Name);
        }
    }
}
