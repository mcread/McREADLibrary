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
using Enterprise.Types.Generated.XPO.Enterprise;
using DevExpress.XtraGrid;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockClass : McREAD.Utilities.xfrmBaseForm
    {


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnClassSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnClassSelectedEventHandler OnClassSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnClassSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnClassSelectedEvent != null)
                OnClassSelectedEvent(this, new EventArgs());
        }

        // Fields...
        private string _ClassName;
    private int _StockClassId;
        public int StockClassId
        {
            get { return _StockClassId; }
            set
            {
                _StockClassId = value;
            }
        }


        public string ClassName
        {
            get { return _ClassName; }
            set
            {
                _ClassName = value;
            }
        }

        public string strInnerJoin
        {
            get;
            set;
        }

        public string strWhere
        {
            get;
            set;
        }

        public xdlgStockClass()
        {
            InitializeComponent();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            //this.iSelect.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            RestoreLayout();

        }

        
        public void LoadData()
        {
            strWhere=" StockClass.IsActive=1";
            string strSQL = "SELECT DISTINCT " +  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockClass, "StockClass.") + " FROM StockClass ";
            if (strInnerJoin != string.Empty)
                strSQL += strInnerJoin;
            if (strWhere != string.Empty)
                strSQL += " WHERE " + strWhere;

            SelectedData whse = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockClass.LoadData(whse);
        }

        private void xdlgStockClass_Load(object sender, EventArgs e)
        {
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iSelect.Enabled = false;
            this.gridView1.FindFilterText = null;

            
            gridView1.FocusedRowHandle = GridControl.AutoFilterRowHandle;
            gridView1.FocusedColumn = gridView1.Columns["ClassName"];
            gridView1.ShowEditor();

        }

        private void xdlgStockClass_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            //DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            //this.StockClassId = Convert.ToInt32(dr["StockClassId"]);
            //this.ClassName = dr["ClassName"].ToString();
            //Enterprise.Types.GeneratedTypes.XPO.StockClass stockClass = new Types.GeneratedTypes.XPO.StockClass();
            //stockClass = new Session().GetObjectByKey(stockClass.ClassInfo, this.StockClassId) as Types.GeneratedTypes.XPO.StockClass;
            //// this.barStaticItem1.Caption = this.ClassName;
            //this.iSelect.Enabled = true;
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            //DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            //this.StockClassId = Convert.ToInt32(dr["StockClassId"]);
            //this.ClassName = dr["ClassName"].ToString();
            //Enterprise.Types.GeneratedTypes.XPO.StockClass stockClass = new Types.GeneratedTypes.XPO.StockClass();
            //stockClass = new Session().GetObjectByKey(stockClass.ClassInfo, this.StockClassId) as Types.GeneratedTypes.XPO.StockClass;
            //// this.barStaticItem1.Caption = this.ClassName;
            //this.iSelect.Enabled = true;
            
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void xdlgStockClass_Shown(object sender, EventArgs e)
        {
         
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetCurrentAndExit();

            }
        }

        private void xdlgStockClass_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }

        private void xdlgStockClass_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            RestoreLayout();
        }

        private void gridControl1_DoubleClick(object sender, EventArgs e)
        {
            GetCurrentAndExit();
        }

        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "." + Application.ProductName+this.Name, this);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }


        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }
        private void GetCurrentAndExit()
        {
            DataViewRecord dr = gridView1.GetFocusedRow() as DataViewRecord;
            if (dr != null)
            {
                this.StockClassId = Convert.ToInt32(dr["StockClassId"]);
                this.ClassName = dr["ClassName"].ToString();
                Enterprise.Types.GeneratedTypes.XPO.StockClass stockClass = new Types.GeneratedTypes.XPO.StockClass();
                stockClass = new Session().GetObjectByKey(stockClass.ClassInfo, this.StockClassId) as Types.GeneratedTypes.XPO.StockClass;
                // this.barStaticItem1.Caption = this.ClassName;
                this.iSelect.Enabled = true;

                this.DialogResult = DialogResult.OK;
            }
            else
                this.DialogResult = DialogResult.Cancel;

        }

        private void xdlgStockClass_KeyDown(object sender, KeyEventArgs e)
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
            if (dr != null)
            {
                this.StockClassId = Convert.ToInt32(dr["StockClassId"]);
                this.ClassName = dr["ClassName"].ToString();
                Enterprise.Types.GeneratedTypes.XPO.StockClass stockClass = new Types.GeneratedTypes.XPO.StockClass();
                stockClass = new Session().GetObjectByKey(stockClass.ClassInfo, this.StockClassId) as Types.GeneratedTypes.XPO.StockClass;
                // this.barStaticItem1.Caption = this.ClassName;
                this.iSelect.Enabled = true;
            }

              //  GetCurrentAndExit();


        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }
    }
}
