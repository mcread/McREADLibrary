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
using DevExpress.Xpo;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;


namespace Enterprise.Controls
{
    public partial class xdlgProviders : DevExpress.XtraEditors.XtraForm
    {
        public xdlgProviders()
        {
            InitializeComponent();
        }

        public xdlgProviders(string[] selectedProviders)
        {
            InitializeComponent();
            this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;

        }

        public Provider Provider
        {
            get;
            set;

        }

        public Nullable<int> ProviderId
        {
            get;
            set;
        }

        public string ProviderName
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

        public string ProviderIdList
        {
            get;
            set;
        }


        public bool  IsSetup
        {
            get;
            set;
        }
        private void xdlgProvidersNames_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            Enterprise.Controls.Globals.ProviderClass = "GS";
            if (ProviderIdList == null)
                this.gridControl1.DataSource = Globals.ProviderLookUp;
            else
            {
                this.gridControl1.DataSource = Provider.GetProviderLookupByBranchIdAndProviderIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.ProviderIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.ProviderLookUp;
                this.checkedListBoxControl1.DisplayMember = "ProviderName";
                this.checkedListBoxControl1.ValueMember = "ProviderId";
                this.checkedListBoxControl1.SelectedValue = this.ProviderIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;

            // TODO: This line of code loads data into the 'enterpriseDataset.ProviderView' table. You can move, or remove it, as needed.
            // this.providerViewTableAdapter.Fill(this.enterpriseDataset.ProviderView);
            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.ProviderId = Convert.ToInt32(dr["ProviderId"]);
                this.ProviderName = dr["ProviderName"].ToString();
                Provider = new Provider();
                this.Provider = Provider.Session.GetObjectByKey(Provider.ClassInfo, this.ProviderId) as Provider;
                this.toolStripStatusLabel1.Text = "Selected Supplier: " + this.ProviderName;
                this.iSelect.Enabled = true;
            }
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            if (dr != null)
            {
                this.ProviderId = Convert.ToInt32(dr["ProviderId"]);
                this.ProviderName = dr["ProviderName"].ToString();
                Provider = new Provider();
                this.Provider = Provider.Session.GetObjectByKey(Provider.ClassInfo, this.ProviderId) as Provider;
                this.toolStripStatusLabel1.Text = "Selected Supplier: " + this.ProviderName;
                this.iSelect.Enabled = true;
            }

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if(IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.ProviderIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.ProviderIdList += this.ProviderIdList == string.Empty ? Convert.ToString(itm["ProviderId"]) : (", " + Convert.ToString(itm["ProviderId"]));

                    }
                }
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name,this.gridView1 );

            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataViewRecord dr = gridView1.GetRow(this.gridView1.GetFocusedDataSourceRowIndex()) as DataViewRecord;
                if (dr != null)
                {
                    this.ProviderId = Convert.ToInt32(dr["ProviderId"]);
                    this.ProviderName = dr["ProviderName"].ToString();
                    Provider = new Provider();
                    this.Provider = Provider.Session.GetObjectByKey(Provider.ClassInfo, this.ProviderId) as Provider;
                    this.toolStripStatusLabel1.Text = "Selected Supplier: " + this.ProviderName;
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

        private void checkedListBoxControl1_SelectedValueChanged(object sender, EventArgs e)
        {
            CheckedListBoxControl ctl = sender as CheckedListBoxControl;
            this.ProviderIdList = ctl.SelectedValue.ToString();
        }

        private void iNewProvider_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            xfrmProvider xfrm = new xfrmProvider();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Provider != null)
                {
                    this.ProviderId = Convert.ToInt32(xfrm.Provider.ProviderId);
                    this.ProviderName = xfrm.Provider.ProviderName;
                    this.Provider = xfrm.Provider;
                    this.toolStripStatusLabel1.Text = "Selected Provider: " + this.ProviderName;
                    this.iSelect.Enabled = true;
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
    }
}
