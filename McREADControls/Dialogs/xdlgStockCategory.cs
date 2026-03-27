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
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockCategory : McREAD.Utilities.xfrmBaseForm
    {
    // Fields...
    private string _CategoryName;
    private int _StockCategoryId;
        public int StockCategoryId
        {
            get { return _StockCategoryId; }
            set
            {
                _StockCategoryId = value;
            }
        }


        public string CategoryName
        {
            get { return _CategoryName; }
            set
            {
                _CategoryName = value;
            }
        }
        public xdlgStockCategory()
        {
            InitializeComponent();
            RestoreLayout();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

        }
        public void LoadData()
        {
            string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockCategory) + " FROM StockCategory ";
            SelectedData whse = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockCategory.LoadData(whse);
        }

        private void xdlgStockCategory_Load(object sender, EventArgs e)
        {
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSelect.Enabled = false;
            this.gridView1.FindFilterText = null;
         //   this.gridView1.ShowFindPanel.

        }

        private void xdlgStockCategory_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
           // DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
           // this.StockCategoryId = Convert.ToInt32(dr["StockCategoryId"]);
           // this.CategoryName = dr["CategoryName"].ToString();
           // Enterprise.Types.GeneratedTypes.XPO.StockCategory StockCategory = new Enterprise.Types.GeneratedTypes.XPO.StockCategory();
           // StockCategory = new Session().GetObjectByKey(StockCategory.ClassInfo, this.StockCategoryId) as Enterprise.Types.GeneratedTypes.XPO.StockCategory;
           //// this.barStaticItem1.Caption = this.CategoryName;
           // this.iSelect.Enabled = true;
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
     

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void xdlgStockCategory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                this.iOK.PerformClick();
            if (e.KeyCode == Keys.Escape)
                this.iClose.PerformClick();
            if (e.KeyCode == Keys.F4)
                this.iClose.PerformClick();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord dr = gridView1.GetFocusedRow() as DataViewRecord;
            this.StockCategoryId = Convert.ToInt32(dr["StockCategoryId"]);
            this.CategoryName = dr["CategoryName"].ToString();
            Enterprise.Types.GeneratedTypes.XPO.StockCategory StockCategory = new Enterprise.Types.GeneratedTypes.XPO.StockCategory();
            StockCategory = new Session().GetObjectByKey(StockCategory.ClassInfo, this.StockCategoryId) as Enterprise.Types.GeneratedTypes.XPO.StockCategory;
            // this.barStaticItem1.Caption = this.CategoryName;
            this.iSelect.Enabled = true;
        }


        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName +"\\"+ this.Name, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }
        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + this.Name, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgStockCategory_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }

        private void xdlgStockCategory_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            RestoreLayout();
        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }
    }
}
