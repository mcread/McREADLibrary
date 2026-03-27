using System;
using System.Collections.Generic;
using System.Linq;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo ;

namespace Enterprise.Controls
{
    public partial class rdlgAccountNames : DevExpress.XtraEditors.XtraForm
    {
        public rdlgAccountNames()
        {
            InitializeComponent();
        }

        public int AccountId { get;
            set; }

        public string AccountName { get;
            set; }

        public ChartOfAccount Account { get;
            set; }

        private void xdlgAccountNames_Load(object sender, EventArgs e)
        {
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var dr = gridView1.GetRow(e.RowHandle) as ViewRecord;
            Account = dr.GetObject() as ChartOfAccount ;
            AccountId = Account.AccountId;
            AccountName = Account.AccountName;
            simpleButtonOK.Enabled = true;
            toolStripStatusLabel1.Text = " Selected Account: " + AccountName;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            var dr = gridView1.GetRow(e.RowHandle) as ViewRecord;
            Account = dr.GetObject() as ChartOfAccount;
            AccountId = Account.AccountId;
            AccountName = Account.AccountName;
            simpleButtonOK.Enabled = true;
            toolStripStatusLabel1.Text = " Selected Account: " + AccountName;
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.Abort;
            Close();
        }
    }
}
