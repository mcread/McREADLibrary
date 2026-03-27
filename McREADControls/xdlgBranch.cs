using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;


namespace Enterprise.Controls
{
    public partial class xdlgBranch : DevExpress.XtraEditors.XtraForm
    {
        public xdlgBranch()
        {
            InitializeComponent();
        }

        public Branch branch
        {
            get;
            set;
        }

        public int BranchId
        {
            get;
            set;
        }
        public string BranchCode
        {
            get;
            set;
        }


        public string Remarks
        {
            get;
            set;
        }
        public string BranchIdList
        {
            get;
            set;
        }

        public bool IsSetup
        {
            get;
            set;
        }
        private void xdlgBranch_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (BranchIdList == null)
                this.gridControl1.DataSource = Globals.BranchLookUp;
            else
            {
                this.gridControl1.DataSource = Branch.GetBranchLookupByBranchIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.BranchIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.iSearch.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.BranchLookUp;
                this.checkedListBoxControl1.DisplayMember = "BranchName";
                this.checkedListBoxControl1.ValueMember = "BranchId";
                this.checkedListBoxControl1.SelectedValue = this.BranchIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;

            // TODO: This line of code loads data into the 'enterpriseDataset.BranchView' table. You can move, or remove it, as needed.
            //this.branchViewTableAdapter.Fill(this.enterpriseDataset.BranchView);
           // this.gridControl1.DataSource = Globals.BranchLookUp;
        }



        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.BranchId = Convert.ToInt32(dr["BranchId"]);
            this.BranchCode = dr["BranchCode"].ToString();
            branch = new Branch();
            branch = branch.Session.GetObjectByKey(branch.ClassInfo, this.BranchId) as Branch;
            this.toolStripStatusLabel1.Text = this.BranchCode;
            this.iSelect.Enabled = true;

        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.BranchId = Convert.ToInt32(dr["BranchId"]);
            this.BranchCode = dr["BranchCode"].ToString();
            branch = new Branch();
            branch = branch.Session.GetObjectByKey(branch.ClassInfo, this.BranchId) as Branch;
            this.toolStripStatusLabel1.Text = "Current Selection: " + this.BranchCode;
            this.iSelect.Enabled = true;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.BranchIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.BranchIdList += this.BranchIdList == string.Empty ? Convert.ToString(itm["BranchId"]) : (", " + Convert.ToString(itm["BranchId"]));

                    }
                }
            }

            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }


        private void iRemarks_EditValueChanged(object sender, EventArgs e)
        {
            DevExpress.XtraBars.BarEditItem txt = sender as DevExpress.XtraBars.BarEditItem;
            if (txt.EditValue != null)
                Remarks = Convert.ToString(txt.EditValue);
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataViewRecord dr = gridView1.GetRow(this.gridView1.GetFocusedDataSourceRowIndex()) as DataViewRecord;
                if (dr != null)
                {
                    this.BranchId = Convert.ToInt32(dr["BranchId"]);
                    this.BranchCode = dr["BranchCode"].ToString();
                    branch = new Branch();
                    this.branch = branch.Session.GetObjectByKey(branch.ClassInfo, this.BranchId) as Branch;
                    this.toolStripStatusLabel1.Text = "Selected Branch: " + this.BranchCode;
                    this.iSelect.Enabled = true;
                    this.DialogResult = DialogResult.OK;
                }
            }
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
