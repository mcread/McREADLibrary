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
    public partial class xdlgSoldItems : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgSoldItems()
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

        public int SalesDetailIdSelected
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
                SalesDetailIdSelected = Convert.ToInt32(xpDataViewRow["SalesDetailId"]);
                this.iOK.Enabled = true;
            }
        }


        public void LoadData(int CustomerId=0,int PersonnelId=0, int ContactId=0, int ClientId=0,
            int MemberId=0, int BranchId= 0, int SubsidiaryAccountId=0, int DepartmentId=0,
            int DivisionId=0, int SectionId=0, int ProviderId=0)
        {
            string entityWhereClause = "";
            string hostBranchIdClause = "";
            string stockClassIdClause = "";

            if (CustomerId > 0)
                entityWhereClause = $"CustomerId={CustomerId}";
            if (PersonnelId > 0)
                entityWhereClause = $"PersonnelId={PersonnelId}";
            if (ContactId > 0)
                entityWhereClause = $"ContactId={ContactId}";
            if (ClientId > 0)
                entityWhereClause = $"ClientId={ClientId}";
            if (MemberId > 0)
                entityWhereClause = $"MemberId={MemberId}";
            if (BranchId > 0)
                entityWhereClause = $"BranchId={BranchId}";
            if (SubsidiaryAccountId > 0)
                entityWhereClause = $"SubsidiaryAccountId={SubsidiaryAccountId}";
            if (DepartmentId > 0)
                entityWhereClause = $"DepartmentId={DepartmentId}";
            if (DivisionId > 0)
                entityWhereClause = $"DivisionId={DivisionId}";
            if (SectionId > 0)
                entityWhereClause = $"SectionId={SectionId}";
            if (ProviderId > 0)
                entityWhereClause = $"ProviderId={ProviderId}";


            if (WhereClause != null)
                    WhereClause += $" AND {entityWhereClause}";
                else
                    WhereClause += $"{entityWhereClause}";
            
            
            this.xpDataViewSoldItemsView1.WhereClause = WhereClause;

            this.xpDataViewSoldItemsView1.LoadData();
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
                StockInventoryIdSelected = Convert.ToInt32(xpDataViewRow["InventoryId"]);
               // StockIdSelected = Convert.ToInt32(xpDataViewRow["StockId"]);
                SalesDetailIdSelected = Convert.ToInt32(xpDataViewRow["SalesDetailId"]);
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
