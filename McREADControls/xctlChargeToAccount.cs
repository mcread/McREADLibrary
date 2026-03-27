using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlChargeToAccount : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlChargeToAccount()
        {
            InitializeComponent();
            this.layoutControlChargeToAccount.SetLayoutControlDefaultOptions();

        }

        public ChartOfAccount ChargeToAccount;
        public Nullable<int> CustomerId;
        public Nullable<int> ContactId;
        public Nullable<int> PersonnelId;
        public Nullable<int> ProviderId;
        public int? MemberId;
        public int? BranchId;
        public int? SubsidiaryAccountId;

        private void xctlChargeToAccount_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                // this.RestoreLayout(this.Name);
                lookUpEditAccount.Properties.DataSource = Globals.ChartOfAccountLookUp;
                lookUpEditAccount.Properties.DisplayMember = "AccountName";
                lookUpEditAccount.Properties.ValueMember = "AccountId";
                radioGroupAdjust.Properties.Items.Clear();
                XPCollection adjsItems = null;

                if (System.ComponentModel.LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                {

                    adjsItems = new XPCollection(new Session(), typeof(AdjustItems));
                }

                foreach (AdjustItems item in adjsItems)
                {
                    RadioGroupItem adjitem = new RadioGroupItem();
                    adjitem.Description = item.AccountName;
                    adjitem.Value = item.AccountId;
                    this.radioGroupAdjust.Properties.Items.Add(adjitem);
                }
                RadioGroupItem adjItem = new RadioGroupItem();
                adjItem.Description = "Others[Specify]";
                adjItem.Value = 0;
                this.radioGroupAdjust.Properties.Items.Add(adjItem);
            }
        }

        private void radioGroupAdjust_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup item = sender as RadioGroup;
            if (Convert.ToSingle(item.EditValue) == 0)
            {
                this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                // AdjustItems adjItem = new Session().GetObjectByKey(typeof(AdjustItems), Convert.ToInt32(item.EditValue), true) as AdjustItems;
                lookUpEditAccount.EditValue = item.EditValue;

            }

        }


        private void radioGroupAdjust_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioGroup item = sender as RadioGroup;
            if (Convert.ToSingle(item.EditValue) == 0)
            {
                this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                // AdjustItems adjItem = new Session().GetObjectByKey(typeof(AdjustItems), Convert.ToInt32(item.EditValue), true) as AdjustItems;
                lookUpEditAccount.EditValue = item.EditValue;

            }

        }
        private void lookUpEditAccount_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            // ChartOfAccount ChargeToAccount = new ChartOfAccount();
            ChargeToAccount = ChartOfAccount.GetByAccountId(Convert.ToInt32(lok.EditValue));

            // var view = this.xctlCashReceiptDetails2.gridView1;

            //  view.GetRowCellDisplayText(rowHandle, view.Columns["AccountId"]);

            if (ChargeToAccount != null)
                if (ChargeToAccount.AccountFamilyName.Contains("EXPENSE"))
                {
                    //  LastAccountIsExpense = true;
                }
            if (ChargeToAccount != null)
            {
                if (!Convert.IsDBNull(ChargeToAccount.HasSubsidiary))
                {
                    if (ChargeToAccount.HasSubsidiary)
                    {
                        if (ChargeToAccount.IsSLContacts)
                        {
                            var xDlg = new xdlgContacts();
                            xDlg.ContactIdList = ChargeToAccount.AllowedContactIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {

                                ContactId = xDlg.ContactId;
                            }
                        }

                        if (ChargeToAccount.IsSLCustomers)
                        {
                            var xDlg = new xdlgCustomers();
                            xDlg.CustomerIdList = ChargeToAccount.AllowedCustomerIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                CustomerId = xDlg.CustomerId;
                                // xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.CustomerName, xDlg.CustomerId);
                            }
                        }

                        if (ChargeToAccount.IsSLProviders)
                        {
                            var xDlg = new xdlgProviders();
                            xDlg.ProviderIdList = ChargeToAccount.AllowedProviderIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                ProviderId = xDlg.ProviderId;
                                //  xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.ProviderName, providerId: xDlg.ProviderId);
                            }
                        }

                        if (ChargeToAccount.IsSLPersonnel)
                        {
                            var xDlg = new xDlgPersonnel();
                            xDlg.PersonnelIdList = ChargeToAccount.AllowedPersonnelIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                PersonnelId = xDlg.PersonnelId;
                                //  xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.PersonName, personnelId: xDlg.PersonnelId);
                            }
                        }

                        if (ChargeToAccount.IsSLMembers)
                        {
                            var xDlg = new xdlgMembers();
                            xDlg.MemberIdList = ChargeToAccount.AllowedMemberIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                MemberId = xDlg.MemberId;
                                // xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.MemberName, xDlg.MemberId);
                            }
                        }

                        if (ChargeToAccount.IsSLBranch)
                        {
                            var xDlg = new xdlgBranch();
                            xDlg.BranchIdList = ChargeToAccount.AllowedBranchIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                BranchId = xDlg.BranchId;
                                // xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.BranchName, xDlg.BranchId);
                            }
                        }
                        if (ChargeToAccount.IsSLSubsidiary)
                        {
                            var xDlg = new xdlgSubsidiary();
                            xDlg.SubsidiaryAccountIdList = ChargeToAccount.AllowedSubsidiaryAccountIdSubsidiaryList;
                            xDlg.ShowDialog();
                            if (xDlg.DialogResult == DialogResult.OK)
                            {
                                SubsidiaryAccountId = xDlg.SubsidiaryAccountId;
                                // xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount), xDlg.SubsidiaryAccountName, xDlg.SubsidiaryAccountId);
                            }
                        }



                    }
                    else
                    {
                        var apConfig = AccountsPayableConfig.GetByCreditAccountId(ChargeToAccount.AccountId);
                        var arConfig = AccountsReceivableConfig.GetByDebitAccountId(ChargeToAccount.AccountId);
                        //apConfig = apConfig.GetByCreditAccountId(ChargeToAccount.AccountId);
                        //arConfig = arConfig.GetByDebitAccountId(ChargeToAccount.AccountId);
                        //  xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount));
                    }
                }
                //else
                //    xctlCashReceiptDetails2.AddDebitItem(ChargeToAccount.AccountId, Convert.ToDecimal(xctlCashReceiptDetails2.TotalAmount));


            }
        }

        public void SaveLayout(string parentName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(parentName, this.layoutControlChargeToAccount, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void RestoreLayout(string parentName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentName, ref this.layoutControlChargeToAccount, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void ClearEntries()
        {
            this.lookUpEditAccount.EditValue = null;
        }

        public void SetChargeAccountId(int accountId)
        {
           // ChargeToAccount = ChartOfAccount.GetByAccountId(Convert.ToInt32(accountId));
            this.lookUpEditAccount.EditValue = accountId;
        }

        private void lookUpEditAccount_CloseUp(object sender, CloseUpEventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditAccountsView.Name, view);
        }

        private void lookUpEditAccount_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditAccountsView.Name, view);

        }
    }
}
