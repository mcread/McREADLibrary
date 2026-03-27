using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public partial class xdlgAccountNames : DevExpress.XtraEditors.XtraForm 
    {
        public xdlgAccountNames()
        {
            InitializeComponent();
        }

        public int AccountId
        {
            get;
            set; 
        }

        public string AccountName
        {
            get;
            set;
        }

        public ChartOfAccount Account
        {
            get;
            set;
        }

        private void xdlgAccountNames_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
            //this.chartOfAccountTableAdapter.Fill(this.enterpriseDataset.ChartOfAccount);
            gridView1.FocusedRowHandle = DevExpress.XtraGrid.GridControl.AutoFilterRowHandle;
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataRowView dr= gridView1.GetRow(e.RowHandle) as DataRowView;
            this.AccountId = Convert.ToInt32(dr["AccountId"]);
            this.AccountName = dr["AccountName"].ToString();
            this.simpleButtonOK.Enabled = true;
            this.toolStripStatusLabel1.Text = " Selected Account: " + this.AccountName;
            this.Account = new ChartOfAccount();
            this.Account = this.Account.Session.GetObjectByKey(this.Account.ClassInfo, this.AccountId) as ChartOfAccount;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataRowView dr= gridView1.GetRow(e.RowHandle) as DataRowView;
            this.AccountId = Convert.ToInt32(dr["AccountId"]);
            this.AccountName = dr["AccountName"].ToString();
            this.simpleButtonOK.Enabled = true;
            this.toolStripStatusLabel1.Text = " Selected Account: " + this.AccountName;
            this.Account = new ChartOfAccount();
            this.Account = this.Account.Session.GetObjectByKey(this.Account.ClassInfo, this.AccountId) as ChartOfAccount;

        }
    }
}
