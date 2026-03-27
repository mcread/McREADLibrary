using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.Generated.XPO.Database;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockInventoryViewByPR : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgStockInventoryViewByPR()
        {
            InitializeComponent();
            RestoreLayout();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iOK.Enabled = false;
            this.gridView1.SourceViewName = this.ParentForm != null ? this.ParentForm.Name + "." : string.Empty + this.Name;
        }

        public string WhereClause
        {
            get;
            set;
        }
        public DataViewRecord StockDataViewRecord
        {
            get;
            set;
        }

        public int StockInventoryIdSelected
        {
            get;
            set;
        }
        public int StockIdSelected
        {
            get;
            set;
        }
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord xpDataViewRow = this.gridView1.GetFocusedRow() as DataViewRecord;
            this.StockDataViewRecord = xpDataViewRow;
            if (xpDataViewRow != null)
            {
                StockInventoryIdSelected = Convert.ToInt32(xpDataViewRow["StockInventoryId"]);
                StockIdSelected = Convert.ToInt32(xpDataViewRow["StockId"]);
                this.iOK.Enabled = true;
            }
        }


        public void LoadData(int branchId = 0)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            { if (branchId > 0)
               
                    this.xpDataViewStockInventoryView1.WhereClause = "RequestingBranchId=" + branchId;
                    if (WhereClause != null)
                        this.xpDataViewStockInventoryView1.WhereClause += " AND " + WhereClause;
                

                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryView1) + " FROM StockRequestInventoryView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.xpDataViewStockInventoryView1.LoadData(new Session().ExecuteQuery(strSQL));
            }
            // this.xpDataViewStockInventoryView1.LoadData();
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetCurrentAndExit();
            }
        }

        private void xdlgStockInventoryView_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }


        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }
        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgStockInventoryView_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            RestoreLayout();
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            GetCurrentAndExit();
        }

        private void GetCurrentAndExit()
        {
            DataViewRecord xpDataViewRow = this.gridView1.GetFocusedRow() as DataViewRecord;
            this.StockDataViewRecord = xpDataViewRow;
            if (xpDataViewRow != null)
            {
                StockInventoryIdSelected = Convert.ToInt32(xpDataViewRow["StockInventoryId"]);
                StockIdSelected = Convert.ToInt32(xpDataViewRow["StockId"]);

            }
            this.DialogResult = DialogResult.OK;
        }

        private void xdlgStockInventoryView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {               
                this.iOK.PerformClick();
            }
        }

        private void xdlgStockInventoryView_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            GetCurrentAndExit();
        }

        private void xdlgStockInventoryViewByPR_Load(object sender, EventArgs e)
        {
           // LoadData(int branchId);
        }
    }
}
