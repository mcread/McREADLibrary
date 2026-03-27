using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgPOItems : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public int[] SelectedPOItems;
        public xdlgPOItems()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
               // this.RestoreLayout(this.Name);
                this.mcGridView1.OptionsBehavior.Editable = true;
                
            }
        }

        public int LoadPOItems(int providerId, Byte statusId)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                string strSQL = "SELECT " +
      McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPOItems) + " FROM PurchaseOrderDetailsView Where HostBranchId= " + Enterprise.Controls.Globals.DefaultBranch.BranchId;
                strSQL += " AND ProviderId=" + providerId;
                //  strSQL += " AND StatusId <> " + statusId.ToString();
                SelectedData viewData = new Session().ExecuteQuery(strSQL);
                this.xpDataViewPOItems.LoadData(viewData);
                viewData = null;
                return this.xpDataViewPOItems.Count;
            }
            else
                return 0;
        }

        private void xdlgPOItems_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            List<int> poItemIds = new List<int>();
            if (this.mcGridView1.SelectedRowsCount > 0)
            {
                int[] selectedRows = this.mcGridView1.GetSelectedRows();

                for (int i = 0; i < selectedRows.Length; i++)
                    //for (int i = -1; this.mcGridView1.IsValidRowHandle(i); i--)
                    if (this.mcGridView1.IsDataRow(selectedRows[i]))
                    {
                        DataViewRecord row = mcGridView1.GetRow(selectedRows[i]) as DataViewRecord;
                        if (row != null)
                        {
                            poItemIds.Add(Convert.ToInt32(row["PurchaseOrderStockId"]));
                        }
                    }
                SelectedPOItems = poItemIds.ToArray<int>();
            }
            DialogResult= DialogResult.OK;
        }


        public void RestoreLayout(string formName)
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        public void SaveLayout(string formName)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void DeleteLayout(string formName)
        {
            McREAD.Utilities.CFunctions.DeleteLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgPOItems_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.Name);
        }

        private void xdlgPOItems_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout(this.Name);
        }

        private void xdlgPOItems_OnDeleteLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.DeleteLayout(this.Name);
        }

        private void xdlgPOItems_Load(object sender, EventArgs e)
        {
            this.RestoreLayout(this.Name);
        }
    }
}


