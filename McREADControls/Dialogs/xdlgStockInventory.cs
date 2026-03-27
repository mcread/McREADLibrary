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

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockInventoryView : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgStockInventoryView()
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


        public void LoadData(int stockClassId = 0, int wareHouseId=0,int hostBranchId=0)
        {
            string warehouseIdClause = "";
            string hostBranchIdClause = "";
            string stockClassIdClause = "";

            if (stockClassId > 0)
            {
                stockClassIdClause=$"StockClassId={stockClassId}";
                WhereClause = stockClassIdClause;
            }
            if (wareHouseId > 0)
            {
                warehouseIdClause = $"WarehouseId={wareHouseId}";
                if (WhereClause != null)
                    WhereClause += $" AND {warehouseIdClause}";
                else
                    WhereClause += $"{warehouseIdClause}";
            }
            if (hostBranchId > 0)
            {
                hostBranchIdClause = $"HostBranchId={hostBranchId}";
                if (WhereClause != null)
                    WhereClause += $" AND {hostBranchIdClause}";
                else
                    WhereClause += $"{hostBranchIdClause}";
            }

            this.xpDataViewStockInventoryView1.WhereClause = WhereClause;

            this.xpDataViewStockInventoryView1.LoadData();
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
    }
}
