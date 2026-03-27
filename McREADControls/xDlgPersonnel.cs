using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;


namespace Enterprise.Controls
{
    public partial class xDlgPersonnel : DevExpress.XtraEditors.XtraForm 
    {
        public xDlgPersonnel()
        {
            InitializeComponent();
        }

        public Nullable<int> PersonnelId
        {
            get;
            set;
        }
        public string PersonName
        {
            get;
            set;
        }

        public Personnel Person
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

      public string PersonnelIdList
        {
            get;
            set;
        }

        public bool IsSetup
        { 
            get;
            set;
        }
       
        private void xDlgPersonnel_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1);
            if (PersonnelIdList == null)
                this.gridControl1.DataSource = Globals.PersonnelLookUp;
            else
            {
                this.gridControl1.DataSource = Personnel.GetPersonnelLookupByBranchIdAndPersonnelIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.PersonnelIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.iSearch.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.PersonnelLookUp;
                this.checkedListBoxControl1.DisplayMember = "PersonName";
                this.checkedListBoxControl1.ValueMember = "PersonnelId";
                this.checkedListBoxControl1.SelectedValue = this.PersonnelIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;


        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.PersonnelId  = Convert.ToInt32(dr["PersonnelId"]);
            this.PersonName = dr["PersonName"].ToString();
            this.iSelect.Enabled = true;
            this.Person = new Personnel();
            this.Person = this.Person.Session.GetObjectByKey(this.Person.ClassInfo, this.PersonnelId) as Personnel ;

        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.PersonnelId  = Convert.ToInt32(dr["PersonnelId"]);
            this.PersonName = dr["PersonName"].ToString();
            this.iSelect.Enabled = true;
            this.Person = this.Person.Session.GetObjectByKey(this.Person.ClassInfo, this.PersonnelId) as Personnel ;
    
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.PersonnelIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.PersonnelIdList += this.PersonnelIdList == string.Empty ? Convert.ToString(itm["PersonnelId"]) : (", " + Convert.ToString(itm["PersonnelId"]));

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
                    this.PersonnelId = Convert.ToInt32(dr["PersonnelId"]);
                    this.PersonName = dr["PersonName"].ToString();
                    this.iSelect.Enabled = true;
                    this.Person = new Personnel();
                    this.Person = this.Person.Session.GetObjectByKey(this.Person.ClassInfo, this.PersonnelId) as Personnel;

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
