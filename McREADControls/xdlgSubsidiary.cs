using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;

namespace Enterprise.Controls
{
    public partial class xdlgSubsidiary : Form
    {
        public xdlgSubsidiary()
        {
            InitializeComponent();
        }

       // private SubsidiaryAccount SubsidiaryAccount;
        public int SubsidiaryAccountId
        {
            get;
            set;
        }

        public string SubsidiaryAccountName
        {
            get;
            set;
        }

        public SubsidiaryAccount SubsidiaryAccount
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

     public string SubsidiaryAccountIdList
        {
            get;
            set;
        }

        public bool IsSetup
        {
            get;
            set;
        }
        private void xdlgSubsidiary_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (SubsidiaryAccountIdList == null)
            {
                this.gridControl1.DataSource = Globals.SubsidiaryLookUp;
                this.checkedListBoxControl1.DataSource = Globals.SubsidiaryLookUp;
            }

            else
            {
                this.gridControl1.DataSource = SubsidiaryAccount.GetSubsidiaryAccountLookupByBranchIdAndSubsidiaryAccountIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.SubsidiaryAccountIdList);
                this.checkedListBoxControl1.DataSource = SubsidiaryAccount.GetSubsidiaryAccountLookupByBranchIdAndSubsidiaryAccountIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.SubsidiaryAccountIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.SubsidiaryLookUp;
                this.checkedListBoxControl1.DisplayMember = "SubsidiaryAccountName";
                this.checkedListBoxControl1.ValueMember = "SubsidiaryAccountId";
                this.checkedListBoxControl1.SelectedValue = this.SubsidiaryAccountIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;
            // this.gridControl1.DataSource = Globals.SubsidiaryLookUp;


        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.SubsidiaryAccountId = Convert.ToInt32(dr["SubsidiaryAccountId"]);
                this.SubsidiaryAccountName = dr["SubsidiaryAccountName"].ToString();
                SubsidiaryAccount = new SubsidiaryAccount();
                this.SubsidiaryAccount = SubsidiaryAccount.Session.GetObjectByKey(SubsidiaryAccount.ClassInfo, this.SubsidiaryAccountId) as SubsidiaryAccount;
                this.toolStripStatusLabel1.Text = "Selected SubsidiaryAccount: " + this.SubsidiaryAccountName;
                this.iSelect.Enabled = true;
            }
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.SubsidiaryAccountId = Convert.ToInt32(dr["SubsidiaryAccountId"]);
                this.SubsidiaryAccountName = dr["SubsidiaryAccountName"].ToString();
                SubsidiaryAccount = new SubsidiaryAccount();
                this.SubsidiaryAccount = SubsidiaryAccount.Session.GetObjectByKey(SubsidiaryAccount.ClassInfo, this.SubsidiaryAccountId) as SubsidiaryAccount;
                this.toolStripStatusLabel1.Text = "Selected SubsidiaryAccount: " + this.SubsidiaryAccountName;
                this.iSelect.Enabled = true;
            }
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.SubsidiaryAccountIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.SubsidiaryAccountIdList += this.SubsidiaryAccountIdList == string.Empty ? Convert.ToString(itm["SubsidiaryAccountId"]) : (", " + Convert.ToString(itm["SubsidiaryAccountId"]));

                    }
                }
            }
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
                    this.SubsidiaryAccountId = Convert.ToInt32(dr["SubsidiaryAccountId"]);
                    this.SubsidiaryAccountName = dr["SubsidiaryAccountName"].ToString();
                    SubsidiaryAccount = new SubsidiaryAccount();
                    this.SubsidiaryAccount = SubsidiaryAccount.Session.GetObjectByKey(SubsidiaryAccount.ClassInfo, this.SubsidiaryAccountId) as SubsidiaryAccount;
                    this.toolStripStatusLabel1.Text = "Selected SubsidiaryAccount: " + this.SubsidiaryAccountName;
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
