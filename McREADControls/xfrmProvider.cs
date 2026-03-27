using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public partial class 
        
        xfrmProvider : DevExpress.XtraEditors.XtraForm     {
        public xfrmProvider()
        {
            InitializeComponent();
            this.xctlProvider1.RestoreLayout(this.Name);
        }
        public Provider Provider        {
            get;
            set;
        }
        private void simpleButtonOK_Click(object sender, EventArgs e)
        {
   
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void iSaveProvider_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlProvider1.SaveContactPerson();
            this.xctlProvider1.SaveProviderContactInfo();
            this.Provider = this.xctlProvider1.SaveProvider();
            Enterprise.Controls.Globals.ProviderLookUpRefresh();

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();


        }

        private void xfrmProvider_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.xctlProvider1.SaveLayout(this.Name);
        }
    }
}
