using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;

namespace Enterprise.Controls
{
    public partial class xdlgMembers : Form
    {
        public xdlgMembers()
        {
            InitializeComponent();

        }

        //  private Member Member;
        public int MemberId
        {
            get;
            set;
        }

        public string MemberName
        {
            get;
            set;
        }

        public Member Member
        {
            get;
            set;
        }
        public string MemberIdList
        {
            get;
            set;
        }
        public string Remarks
        {
            get;
            set;
        }
        
        public bool IsSetup
        {
            get;
            set;
        }


        private void xdlgMembers_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (MemberIdList == null)
                this.gridControl1.DataSource = Globals.MemberLookUp;
            else
            {
                this.gridControl1.DataSource = Member.GetMemberLookupByBranchIdAndMemberIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.MemberIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.iSearch.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.MemberLookUp;
                this.checkedListBoxControl1.DisplayMember = "MemberName";
                this.checkedListBoxControl1.ValueMember = "MemberId";
                this.checkedListBoxControl1.SelectedValue = this.MemberIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;
           // this.gridControl1.DataSource = Globals.MemberLookUp;
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.MemberId = Convert.ToInt32(dr["MemberId"]);
                this.MemberName = dr["MemberName"].ToString();
                Member = new Member();
                this.Member = Member.Session.GetObjectByKey(Member.ClassInfo, this.MemberId) as Member;
                this.toolStripStatusLabel1.Text = "Selected Member: " + this.MemberName;
                this.iSelect.Enabled = true;
            }
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.MemberId = Convert.ToInt32(dr["MemberId"]);
                this.MemberName = dr["MemberName"].ToString();
                Member = new Member();
                this.Member = Member.Session.GetObjectByKey(Member.ClassInfo, this.MemberId) as Member;
                this.toolStripStatusLabel1.Text = "Selected Member: " + this.MemberName;
                this.iSelect.Enabled = true;
            }
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.MemberIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.MemberIdList += this.MemberIdList == string.Empty ? Convert.ToString(itm["MemberId"]) : (", " + Convert.ToString(itm["MemberId"]));

                    }
                }
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name, this.gridView1);

            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataViewRecord dr = gridView1.GetRow(this.gridView1.GetFocusedDataSourceRowIndex()) as DataViewRecord;
                if (dr != null)
                {
                    this.MemberId = Convert.ToInt32(dr["MemberId"]);
                    this.MemberName = dr["MemberName"].ToString();
                    Member = new Member();
                    this.Member = Member.Session.GetObjectByKey(Member.ClassInfo, this.MemberId) as Member;
                    this.toolStripStatusLabel1.Text = "Selected Member: " + this.MemberName;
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
