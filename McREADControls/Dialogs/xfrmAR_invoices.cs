using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Enterprise.Controls.Helpers;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls.Dialogs
{
    public partial class xfrmAR_Invoices : Enterprise.Controls.Forms.xfrmBaseForm
    {


        public string AccountPropertyName
        {
            get;
            set;
        }

        public int? AccountPropertyId
        {
            get;
            set;
        }
        public xfrmAR_Invoices()
        {
            InitializeComponent();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.xctlAREntry1.RestoreLayout(this.Name.ToString());
            this.xctlCashReceiptDetails1.ChangeCaption("Item Description");
        }


        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormHelper.SaveChildControlSettings(this);
            this.xctlAREntry1.SaveLayout(this.Name.ToString());
            this.Dispose();
            this.Close();

        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (!this.xctlAREntry1.IsInEditMode)
            {
                if (MessageBox.Show("About to save A/R entry", "Save A/R Entry", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {

                    this.ShowWaitForm();
                    this.SetWaitFormDescription("Saving A/R entry...");
                    this.iSave.Enabled = false;
                    this.xctlAREntry1.Tag = this.Tag;

                    this.xctlAREntry1.SaveARTradeEntry();

                    //load unpaid accounts
                    // this.enterpriseDataset.AccountsReceivableTrade.Rows.Clear();
                    // this.accountsReceivableTradeTableAdapter.FillByCustomerIdAndNotYetPaid(this.enterpriseDataset.AccountsReceivableTrade, Convert.ToInt32(this.xctlAREntry1.CustomerId));
                    this.SetWaitFormDescription("Refreshing A/R Register");
                    this.xpDataViewARRegister1.WhereClause = "CustomerId=" + this.xctlAREntry1.CustomerId + " AND Balance > 0";
                    this.xpDataViewARRegister1.LoadData();   // load customer ledger
                  //  this.customerLedgerViewTableAdapter.FillByCustomerId(this.enterpriseDataset.CustomerLedgerView, Convert.ToInt32(this.xctlAREntry1.CustomerId));

                    //enable new item
                    iNewAR.Enabled = true;
                    this.CloseWaitForm();
                }
            }
            else
            {
                if (MessageBox.Show("About to modify A/R entry", "Modify A/R Entry", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    this.ShowWaitForm();
                    this.SetWaitFormDescription("Saving Changes to A/R entry...");
                    this.iSave.Enabled = false;
                    this.xctlAREntry1.Tag = this.Tag;

                    this.xctlAREntry1.ModifyARTradeEntry();
                    this.SetWaitFormDescription("Refreshing A/R Register");
                    this.xpDataViewARRegister1.WhereClause = "CustomerId=" + this.xctlAREntry1.CustomerId + " AND Balance > 0";
                    this.xpDataViewARRegister1.LoadData();   // load customer ledger
                    this.CloseWaitForm();
                }
            }
        }

        private void xctlAREntry1_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            LoadInvoices(this.xctlAREntry1.Customer.CustomerId);
        }



        private void xfrmAREntry_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.CustomerLedgerView' table. You can move, or remove it, as needed.
            //    this.customerLedgerViewTableAdapter.Fill(this.enterpriseDataset.CustomerLedgerView);
            // TODO: This line of code loads data into the 'enterpriseDataset.AccountsReceivableTrade' table. You can move, or remove it, as needed.
            // this.accountsReceivableTradeTableAdapter.Fill(this.enterpriseDataset.AccountsReceivableTrade);
            FormHelper.RestoreChildControlSettings(this);
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.RestoreLayout();
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView2.OptionsSelection.MultiSelect = true;
        }

        private void viewCustomerLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {

          //  this.customerLedgerViewTableAdapter.FillByCustomerId(this.enterpriseDataset.CustomerLedgerView, Convert.ToInt32(this.xctlAREntry1.CustomerId));
            this.splitContainerControlData.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
        }

        private void viewUnpaidAccountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // this.accountsReceivableTradeTableAdapter.FillByCustomerIdAndNotYetPaid(this.enterpriseDataset.AccountsReceivableTrade, Convert.ToInt32(this.xctlAREntry1.CustomerId));
            this.splitContainerControlData.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
        }

        private void xctlAREntry1_OnClearEntryEvent(object sender, EventArgs e)
        {

        }

        private void iNewAR_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlAREntry1.ClearEntries();
            this.iSave.Enabled = true;
        }
        DataViewRecord record;
        //ublic AccountsReceivableTrade SelectedARTrade;
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            record = this.gridView1.GetFocusedRow() as DataViewRecord;
            if (record != null)
            {
                if (!Convert.IsDBNull(record["AccountsReceivableId"]))
                {
                    var id = record["AccountsReceivableId"];

                    this.xctlAREntry1.CurrentARTrade = AccountsReceivableTrade.GetById(Convert.ToInt32(id));

                    // this.xctlAREntry1.LoadEntries(SelectedARTrade);
                }

                if (this.xctlAREntry1.IsInEditMode)
                {
                    this.xctlAREntry1.LoadEntries(this.xctlAREntry1.CurrentARTrade);
                    this.xctlAREntry1.EnableEditing(false);
                    this.xctlAREntry1.EnableAmountEditing(false);
                    //no parameter means disable
                }
            }
            this.xctlAREntry1.IsInEditMode = false;
        }

        private void iEditAR_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlAREntry1.IsInEditMode = true;
            this.xctlAREntry1.LoadEntries(this.xctlAREntry1.CurrentARTrade);
            this.xctlAREntry1.EnableEditing(true);
            this.xctlAREntry1.EnableAmountEditing(true); //no parameter means disable
        }

        private void iClearEntries_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlAREntry1.ClearEntries();
        }

        private void iRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadInvoices(this.xctlAREntry1.CustomerId);
        }


        public void LoadInvoices(bool IsIncludeCancelled = false)
        {
            if (AccountPropertyId != null)
            {
                if (iPaidAccountsOnly.Checked)
                {
                    this.xpDataViewARRegister1.WhereClause = AccountPropertyName + "=" + AccountPropertyId + " AND Balance <= 0";
                    this.xpDataViewARRegister1.WhereClause += IsIncludeCancelled ? "" : " AND IsCancelled=0";
                }
                else
                {
                    this.xpDataViewARRegister1.WhereClause = AccountPropertyName + "=" + AccountPropertyId + " AND Balance > 0";
                    this.xpDataViewARRegister1.WhereClause += IsIncludeCancelled ? "" : " AND IsCancelled=0";
                }
                this.xpDataViewARRegister1.LoadData();
            }
            // this.customerLedgerViewTableAdapter.FillByCustomerId(this.enterpriseDataset.CustomerLedgerView, Convert.ToInt32(this.xctlAREntry1.CustomerId));
        }


        public void LoadInvoices(int? CustomerId = null, int? BranchId = null ,int? ContactId = null, int? ClientId = null, int? PersonnelId = null, int? ProviderId = null, int? MemberId = null, int? SubsidiaryAccountId = null, int? DepartmentId = null, int? DivisionId = null, int? SectionId = null, bool IsIncludeCancelled=false)
        {
            string whereClause = "";

            if (CustomerId != null)
                whereClause = $"CustomerId={CustomerId}";
            if (BranchId != null)
                whereClause = $"BranchId={BranchId}";
            if (ContactId != null)
                whereClause = $"ContactId={ContactId}";
            if (ClientId != null)
                whereClause = $"ClientId={ClientId}";
            if (PersonnelId != null)
                whereClause = $"PersonnelId={PersonnelId}";
            if (ProviderId != null)
                whereClause = $"ProviderId={ProviderId}";
            if (MemberId != null)
                whereClause = $"MemberId={MemberId}";
            if (SubsidiaryAccountId != null)
                whereClause = $"SubsidiaryAccountId={SubsidiaryAccountId}";
            if (DepartmentId != null)
                whereClause = $"DepartmentId={DepartmentId}";
            if (DivisionId != null)
                whereClause = $"DivisionId={DivisionId}";
            if (SectionId != null)
                whereClause = $"SectionId={SectionId}";



            if (iPaidAccountsOnly.Checked)
            {
                this.xpDataViewARRegister1.WhereClause = $"{whereClause} AND Balance <= 0";
                this.xpDataViewARRegister1.WhereClause += IsIncludeCancelled ? "" : " AND IsCancelled=0";
            }
            else
            {
                this.xpDataViewARRegister1.WhereClause = $"{whereClause} AND Balance > 0";
                this.xpDataViewARRegister1.WhereClause += IsIncludeCancelled ? "" : " AND IsCancelled=0";
            }




            this.xpDataViewARRegister1.LoadData();
            // this.customerLedgerViewTableAdapter.FillByCustomerId(this.enterpriseDataset.CustomerLedgerView, Convert.ToInt32(this.xctlAREntry1.CustomerId));
        }

        DataViewRecord drv;
        private void iCancelAR_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //if (record != null)
            //    xfrmVoucher.CancelVoucher(Convert.ToInt32(record["DocumentId"]));
        }
/*
        public static void UpdateSubsidiaryLedgers(int VoucherId, Personnel loggedPersonnel)
        {

            VoucherHeader voucherHeader = new VoucherHeader();
            voucherHeader = voucherHeader.Load(VoucherId);
            if (voucherHeader.IsApproved || voucherHeader.IsCancelled)
            {

                using (Enterprise.Controls.xctlAccountDetails xdtls = new Controls.xctlAccountDetails() { Tag = loggedPersonnel })
                {
                    if (voucherHeader.IsCancelled)
                    {
                        xdtls.ReverseEntries(VoucherId);
                        voucherHeader.Particulars = " **CANCELLED** " + voucherHeader.Particulars.Trim();
                    }
                    else
                        xdtls.LoadEntries(VoucherId);
                    List<Object> returnObjects = xdtls.UpdateSubsidiaryLedgers(ref voucherHeader);
                    if (returnObjects != null)
                        if (returnObjects.Count > 0)
                        {

                            string AppUsage = System.Configuration.ConfigurationManager.AppSettings["AppUsage"];
                            if (AppUsage != null)
                            {
                                if (AppUsage == "WaterBilling")
                                {
                                    foreach (var item in returnObjects)
                                    {
                                        if (item is AccountsReceivableTrade)
                                        {
                                            AccountsReceivableTrade ar = (AccountsReceivableTrade)item;
                                            ar.IsSurcharged = true;
                                            ar.Save();
                                            ar = null;
                                        }
                                    }

                                }
                            }

                        }
                    returnObjects = null;
                }
        
            }
            voucherHeader = null;


        }
*/
        public void RestoreLayout()
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.splitContainerControl1);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.splitContainerControl2);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.gridView1);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.gridView2);
            this.xctlCashReceiptDetails1.RestoreLayout(this.Name);
            this.xctlAREntry1.RestoreLayout(this.Name);
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
        }
        public void SaveLayout()
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.splitContainerControl1);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.splitContainerControl2);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.gridView1);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.gridView2);
            this.xctlCashReceiptDetails1.SaveLayout(this.Name);
            this.xctlAREntry1.SaveLayout(this.Name);
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
        }

        private void iSaveLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveLayout();
        }

        private void iRestoreLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.RestoreLayout();
        }

        private void xctlAREntry1_OnCustomerSelectedEvent_1(object sender, EventArgs e)
        {
            this.AccountPropertyName = "CustomerId";
            this.AccountPropertyId = this.xctlAREntry1.Customer.CustomerId;
            LoadInvoices(CustomerId: this.xctlAREntry1.Customer.CustomerId);
        }

        private void xctlAREntry1_OnContactSelectedEvent(object sender, EventArgs e)
        {

        }

        private void xctlAREntry1_OnMemberSelectedEvent(object sender, EventArgs e)
        {

        }

        private void xctlAREntry1_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {

        }

        private void xctlAREntry1_OnProviderSelectedEvent(object sender, EventArgs e)
        {

        }

        private void iRestoreDefaultLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlAREntry1.RestoreDefaultLayout(this.Name);
        }

        private void xfrmAR_Invoices_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xfrmAR_Invoices_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }
        public int[] arIDs
        { get; set; }
        private void xfrmAR_Invoices_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            if (this.gridView1.SelectedRowsCount > 0)
            {
                int[] selectedRows = this.gridView1.GetSelectedRows();
                arIDs = new int[selectedRows.Length];
                for (int i = 0; i < selectedRows.Length; i++)
                {
                    DataViewRecord drv = gridView1.GetRow(selectedRows[i]) as DataViewRecord;
                    if (!Convert.IsDBNull(drv["AccountsReceivableId"]))
                        arIDs[i] = Convert.ToInt32(drv["AccountsReceivableId"]);
                }
                this.DialogResult = DialogResult.OK;
            }
        }

        private void xctlAREntry1_OnBranchSelectedEvent(object sender, EventArgs e)
        {
            LoadInvoices(BranchId: this.xctlAREntry1.BranchId);
        }
    }

}
