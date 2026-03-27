using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;

namespace Enterprise.Controls
{
    public partial class xfrmMember : DevExpress.XtraEditors.XtraForm     {
        public xfrmMember()
        {
            InitializeComponent();
            this.xctlMember1.RestoreLayout(this.Name);
        }
        public Member Member        {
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

        private void iSaveMember_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlMember1.SaveContactPerson();
            this.xctlMember1.SaveMemberContactInfo();
            this.Member = this.xctlMember1.SaveMember();
            Enterprise.Controls.Globals.MemberLookUpRefresh();

            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();


        }

        private void xfrmMember_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.xctlMember1.SaveLayout(this.Name);
        }
    }
}
