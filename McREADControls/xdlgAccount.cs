using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public partial class xdlgAccount : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xdlgAccount()
        {
            InitializeComponent();
        }


        public Nullable<int> AccountId
        {
            get;
            set; 
        }

        public string AccountName
        {
            get;
            set;
        }


        private void xdlgAccount_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.ProviderView' table. You can move, or remove it, as needed.
            // this.providerViewTableAdapter.Fill(this.enterpriseDataset.ProviderView);
            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xpDataViewChartOfAccount1.LoadData();
            
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.AccountId = (int)dr["AccountId"];
            this.AccountName = dr["AccountName"].ToString();
            this.iOK.Enabled = true;
            this.toolStripStatusLabel1.Text = "Selected Account: " + this.AccountName;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.AccountId = (int)dr["AccountId"];
            this.AccountName = dr["AccountName"].ToString();
            this.iOK.Enabled = true;
            this.toolStripStatusLabel1.Text = "Selected Account: " + this.AccountName;

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void xdlgAccount_FormClosing(object sender, FormClosingEventArgs e)
        {
         //   McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1);
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord dr = gridView1.GetFocusedRow() as DataViewRecord;
            if (dr != null)
            {
                this.AccountId = (int)dr["AccountId"];
                this.AccountName = dr["AccountName"].ToString();
                this.iOK.Enabled = true;
                this.toolStripStatusLabel1.Text = "Selected Account: " + this.AccountName;
            }
        }

        private void xdlgAccount_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgAccount_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }
    }
}
