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
    public partial class xdlgPurchasedItems : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgPurchasedItems()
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

        public int PurchaseOrderStockIdSelected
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
                StockInventoryIdSelected = Convert.ToInt32(xpDataViewRow["InventoryId"]);
                PurchaseOrderStockIdSelected = Convert.ToInt32(xpDataViewRow["PurchaseOrderStockId"]);
                this.iOK.Enabled = true;
            }
        }


        public void LoadData(int providerId=0,int purchaseOrderId=0)
        {
            string purchaseOrderClause = "";
            string providerClause = "";
            string hostBranchIdClause = "";
            string stockClassIdClause = "";

            if (providerId > 0)
            {
                providerClause = $"ProviderId={providerId}";
                if (WhereClause != null)
                    WhereClause += $" AND {providerClause}";
                else
                    WhereClause += $"{providerClause}";
            }


            if (purchaseOrderId > 0)
            {
                purchaseOrderClause = $"PurchaseOrderId={purchaseOrderId}";
                if (WhereClause != null)
                    WhereClause += $" AND {purchaseOrderClause}";
                else
                    WhereClause += $"{purchaseOrderClause}";
            }



            this.xpDataViewPurchasedItemsView1.WhereClause = WhereClause;

            this.xpDataViewPurchasedItemsView1.LoadData();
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

        public DataViewRecord SelectedRow
        {
            get;
            set;
        }
        private void GetCurrentAndExit()
        {
            SelectedRow = this.gridView1.GetFocusedRow() as DataViewRecord;
            this.StockDataViewRecord = SelectedRow;
            if (SelectedRow != null)
            {
                StockInventoryIdSelected = Convert.ToInt32(SelectedRow["InventoryId"]);
               // StockIdSelected = Convert.ToInt32(xpDataViewRow["StockId"]);
                PurchaseOrderStockIdSelected = Convert.ToInt32(SelectedRow["PurchaseOrderStockId"]);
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
