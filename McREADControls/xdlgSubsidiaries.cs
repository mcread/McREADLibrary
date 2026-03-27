using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;

namespace Enterprise.Controls
{
    public partial class xdlgSubsidiaries : Form
    {
        public xdlgSubsidiaries()
        {
            InitializeComponent();
        }

        private Customer customer;
        public int CustomerId
        {
            get;
            set;
        }

        public string CustomerName
        {
            get;
            set;
        }

        public Customer Customer
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }


        private void xdlgCustomers_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1);

            // TODO: This line of code loads data into the 'enterpriseDataset.CustomerView' table. You can move, or remove it, as needed.
            //this.customerViewTableAdapter.Fill(this.enterpriseDataset.CustomerView);
            this.gridControl1.DataSource = Globals.CustomerLookUp;


        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                this.CustomerName = dr["CustomerName"].ToString();
                customer = new Customer();
                this.Customer = customer.Session.GetObjectByKey(customer.ClassInfo, this.CustomerId) as Customer;
                this.toolStripStatusLabel1.Text = "Selected Customer: " + this.CustomerName;
                this.iSelect.Enabled = true;
            }
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                this.CustomerName = dr["CustomerName"].ToString();
                customer = new Customer();
                this.Customer = customer.Session.GetObjectByKey(customer.ClassInfo, this.CustomerId) as Customer;
                this.toolStripStatusLabel1.Text = "Selected Customer: " + this.CustomerName;
                this.iSelect.Enabled = true;
            }
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name, this.gridView1);

            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataViewRecord dr = gridView1.GetRow(this.gridView1.GetFocusedDataSourceRowIndex()) as DataViewRecord;
                if (dr != null)
                {
                    this.CustomerId = Convert.ToInt32(dr["CustomerId"]);
                    this.CustomerName = dr["CustomerName"].ToString();
                    customer = new Customer();
                    this.Customer = customer.Session.GetObjectByKey(customer.ClassInfo, this.CustomerId) as Customer;
                    this.toolStripStatusLabel1.Text = "Selected Customer: " + this.CustomerName;
                    this.iSelect.Enabled = true;
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
        private void iRemarks_EditValueChanged(object sender, EventArgs e)
        {
            DevExpress.XtraBars.BarEditItem txt = sender as DevExpress.XtraBars.BarEditItem;
            if (txt.EditValue != null)
                Remarks = Convert.ToString(txt.EditValue);
        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void iSaveLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
    }
}
