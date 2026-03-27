using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmRRHeader : xfrmBaseForm
    {
        public xfrmRRHeader()
        {
            InitializeComponent();
        }

        int? previousProviderId = null;
        decimal? previousTotalCost = null;



        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            this.xctlRRHeader1.RestoreLayout(this.Name, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        private void SaveLayout(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            this.xctlRRHeader1.SaveLayout(this.Name, IsSaveToCommon: IsSaveToCommon);


        }

        private void xfrmRRHeader_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (this.xctlRRHeader1.IsValid())
            {
                // Save RR Header
                StockReceipt stockReceipt = this.xctlRRHeader1.SaveRRHeader(out previousProviderId, out previousTotalCost, IsEditOnly: true);

            }

        }

        private void xfrmRRHeader_Load(object sender, EventArgs e)
        {
            this.xctlRRHeader1.DocCode = "RR";
            this.xctlRRHeader1.PurchaseIsCash = false;
            this.RestoreLayout();

            this.xctlRRHeader1.LoadRefAsync(true);

            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
           // this.zctlStockTransactionDetails1.IsGetSerials = true;
            //  this.xctlRRHeader1.RestoreLayout(this.Name);
            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name.ToString() + "-" + this.xctlRRHeader1.Name.ToString(), ref xctlRRHeader1.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //  McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.zctlStockTransactionDetails1.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //    FormHelper.RestoreChildControlSettings(this);

            this.xctlRRHeader1.CheckStockReceiptStatus(Enterprise.Controls.StockInventoryMovementMode.StockTransfer);
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.xctlRRHeader1.EnablePOReference(false);
           // this.zctlStockTransactionDetails1.WarehouseID = Globals.DefaultBranch.WarehouseId;
            //Disable stock change in RR edit

        }

        private void xfrmRRHeader_Shown(object sender, EventArgs e)
        {
          this.xctlRRHeader1.SetDocumentId();
        }

        private void xfrmRRHeader_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(IsSaveToCommon:false);
        }

        private void xfrmRRHeader_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {
            this.RestoreLayout(IsRestoreFromCommon:true);
        }

        private void xfrmRRHeader_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout(IsRestoreFromCommon: false);
        }

        private void xfrmRRHeader_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            this.SaveLayout(IsSaveToCommon: true);
        }
    }
}
