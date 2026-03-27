using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls.Dialogs
{
    public partial class xfrmAP_Invoices : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmAP_Invoices()
        {
            InitializeComponent();
            //base.gridView = this.gridView1;
            this.gridControl1.SetDefaultOptions(this, this.gridView1);
            this.xctlAPEntry1.xctlNameType1.SetDefaultNameClass("Supplier");
        }

        //private McREAD.Utilities.CFunctions fn = new McREAD.Utilities.CFunctions();
        private void xfrmAP_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.APNonTradeRegisterView' table. You can move, or remove it, as needed.
          //  this.aPNonTradeRegisterViewTableAdapter.Fill(this.enterpriseDataset.APNonTradeRegisterView);
            // TODO: This line of code loads data into the 'enterpriseDataset.APRegisterView' table. You can move, or remove it, as needed.
           // this.aPRegisterViewTableAdapter.Fill(this.enterpriseDataset.APRegisterView);
            // TODO: This line of code loads data into the 'enterpriseDataset.Provider' table. You can move, or remove it, as needed.
           // this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
            // TODO: This line of code loads data into the 'enterpriseDataset.AccountsPayable' table. You can move, or remove it, as needed.
            // this.contactTableAdapter.Fill(this.enterpriseDataset.Contact);
            //   this.accountsPayableTableAdapter.Fill(this.enterpriseDataset.AccountsPayable);
            FormHelper.RestoreChildControlSettings(this);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name.ToString(), this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctlAPEntry1.RestoreLayout(this.Name.ToString());
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
             McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            FormHelper.SaveChildControlSettings(this);
            this.Close();
        }

        private void iPrintePreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Check whether the GridControl can be previewed. 
            if (!gridControl1.IsPrintingAvailable)
            {
                MessageBox.Show("The 'DevExpress.XtraPrinting' library is not found", "Error");
                return;
            }

            // Open the Preview window. 
            gridControl1.ShowRibbonPrintPreview();
        }

      

        private void xfrmAPNonTradeEntry_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (this.xctlAPEntry1.IsValid())
            {
                if (MessageBox.Show("About to save A/P Trade entry", "Save A/P Trade Entry", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    this.iSave.Enabled = false;
                    this.xctlAPEntry1.Tag = this.Tag;
                    int? liquidationVoucherId = null;
                    this.xctlAPEntry1.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId, app: null);
                   // this.aPTradeRegisterViewTableAdapter.FillByProviderId(this.enterpriseDataset.APTradeRegisterView, Convert.ToInt32(this.xctlAPEntry1.ProviderId ));

                    this.iPrintPreview.Enabled = true;
                    this.iPrint.Enabled = true;
                    this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    this.iNew.Enabled = true;
                }
            }
        }

        private void xctlAPEntry1_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            //this.SubHeading = "Provider Name: " + this.xctlAPEntry1.Provider.ProviderName;
            // this.aPTradeRegisterViewTableAdapter.FillByProviderIdAndNotPaid (this.enterpriseDataset.APTradeRegisterView, Convert.ToInt32(this.xctlAPEntry1.Provider.ProviderId));
           
            this.SubHeading = "Provider Name: " + this.xctlAPEntry1.Provider.ProviderCode;
            this.xpDataViewAPRegister1.WhereClause = " ProviderId=" + this.xctlAPEntry1.Provider.ProviderId.ToString();
            this.xpDataViewAPRegister1.LoadData();
        }

        public void GetInvoices(int providerId)
        {
            this.SubHeading = "Provider Name: " + this.xctlAPEntry1.Provider.ProviderCode;
            this.xpDataViewAPRegister1.WhereClause = " ProviderId=" + providerId.ToString();
            this.xpDataViewAPRegister1.LoadData();
        }

        private void xfrmAPTradeEntry_OnNewEntryActivatedEvent(object sender, EventArgs e)
        {
            this.xctlAPEntry1.ClearEntries();
           // this.enterpriseDataset.APTradeRegisterView.Clear();
            this.iSave.Enabled = true;
        }

        private void xfrmAPTradeEntry_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name.ToString(), this.gridView1);
            this.xctlAPEntry1.SaveLayout(this.Name.ToString());
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataRowView drv = this.gridView1.GetFocusedRow() as DataRowView;
            if (drv != null)
            {
                int apTradeId = Convert.ToInt32(drv["AccountsPayableId"]);
                this.xctlAPEntry1.LoadAPTrade(apTradeId);
                //this.VoucherHead = new VoucherHeader();
                //VoucherHead = VoucherHead.Load(Convert.ToInt32(drv["voucherId"]));
            }
        }

        private void xctlAPEntry1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            this.SubHeading = "Branch Name: " + this.xctlAPEntry1.Branch.BranchCode;
            this.xpDataViewAPRegister1.WhereClause = " BranchId=" + this.xctlAPEntry1.Branch.BranchId.ToString();
            this.xpDataViewAPRegister1.LoadData();

        }

        private void xctlAPEntry1_OnContactSelectedEvent(object sender, EventArgs e)
        {
            this.SubHeading = "Contact Name: " + this.xctlAPEntry1.Contact.ContactName;
            this.xpDataViewAPRegister1.WhereClause = " ContactId=" + this.xctlAPEntry1.Contact.ContactId.ToString();
            this.xpDataViewAPRegister1.LoadData();

        }

        private void xctlAPEntry1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            this.SubHeading = "Customer Name: " + this.xctlAPEntry1.Customer.CustomerCode;
            this.xpDataViewAPRegister1.WhereClause = " CustomerId=" + this.xctlAPEntry1.Customer.CustomerId.ToString();
            this.xpDataViewAPRegister1.LoadData();

        }

        private void xctlAPEntry1_OnMemberSelectedEvent(object sender, EventArgs e)
        {
            this.SubHeading = "Member Name: " + this.xctlAPEntry1.Member.MemberCode;
            this.xpDataViewAPRegister1.WhereClause = " MemberId=" + this.xctlAPEntry1.Member.MemberId.ToString();
            this.xpDataViewAPRegister1.LoadData();

        }

        private void xctlAPEntry1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            this.SubHeading = "Personnel Name: " + this.xctlAPEntry1.Personnel.PersonName;
            this.xpDataViewAPRegister1.WhereClause = " PersonnelId=" + this.xctlAPEntry1.Personnel.PersonnelId.ToString();
            this.xpDataViewAPRegister1.LoadData();

        }
    }
}