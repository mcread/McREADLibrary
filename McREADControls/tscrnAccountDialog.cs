using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraSpreadsheet.Commands;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Properties;
using DevExpress.XtraLayout;

namespace Enterprise.Controls
{
    public partial class tscrnAccountDialog : Enterprise.Controls.DerivedClasses.McControl
    {
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAccountConfirmedUpdatedEventHandler(object sender, AccountDialogEventArgs e);

        // Declare the event.
        public event OnAccountConfirmedUpdatedEventHandler OnAccountConfirmedUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAccountConfirmedUpdatedEvent()
        {
            AccountDialogEventArgs arg = new AccountDialogEventArgs();
            arg.ContactId = this.ContactId;
            arg.CustomerId = this.CustomerId;
            arg.PersonnelId = this.PersonnelId;
            arg.ProviderId = this.ProviderId;
            arg.SubsidiaryName = this.subsidiaryName;
            arg.SubsidiaryAccountId = this.SubsidiaryAccountId;
            arg.BranchId = this.BranchId;
            arg.MemberId = this.MemberId;
            arg.ClientId = this.ClientId;
            arg.Remarks = this.Remarks;

            this.ContactId = null;
            this.CustomerId = null;
            this.PersonnelId = null;
            this.ProviderId = null;
            this.subsidiaryName = null;
            this.SubsidiaryAccountId = null;
            this.BranchId = null;
            this.MemberId = null;

            // Raise the event by using the () operator.
            if (OnAccountConfirmedUpdatedEvent != null)
                OnAccountConfirmedUpdatedEvent(this, arg);
        }

        public string InstanceName
        {
            get;
            set;
        }
        public int AccountId
        {
            get;
            set;
        }


        int pageId;
        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }
        static int LastPageId
        {
            get;
            set;
        }

        public decimal TotalDebitAmount
        {
            get;
            set;
        }

        public decimal TotalCreditAmount
        {
            get;
            set;
        }

        public bool IsCreditDefault
        {
            get;
            set;
        }


        public int?SourceContactId
        {
            get; set;       
        }
        public int? SourceCustomerId
        {
            get;
            set;
        }

        public int? SourcePersonnelId
        {
            get;
            set;
        }

        public int? SourceProviderId
        {
            get;
            set;
        }

        public int? SourceMemberId
        {
            get;
            set;
        }

        public int? SourceClientId
        {
            get;
            set;
        }

        public int? SourceBranchId
        {
            get;
            set;
        }

        public int? SourceSubsidiaryAccountId
        {
            get;
            set;
        }
        public tscrnAccountDialog()
        {
            this.SuspendLayout();
            InitializeComponent();
        }


        public int PageId
        {
            get { return pageId; }
            set
            {
                pageId = value;
            }
        }

        public new void RestoreLayout(string frmName)
        {
            if (frmName == this.InstanceName)
                base.RestoreLayout(this.InstanceName + this.PageId.ToString());
            else
            {
                if (pageId == 0)
                    base.RestoreLayout(frmName);
                else
                    base.RestoreLayout(this.InstanceName + this.PageId.ToString());
            }
            //  base.RestoreLayout(frmName);
            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.ResumeLayout();
        }

        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {

            if (frmName == this.InstanceName)
                base.SaveLayout(this.InstanceName + this.PageId.ToString(), IsSaveToCommon: IsSaveToCommon);
            else
            {
                if (pageId == 0)
                    base.SaveLayout(frmName + (this.InstanceName != null ? this.InstanceName : string.Empty), IsSaveToCommon: IsSaveToCommon);
                else
                    base.SaveLayout(this.InstanceName + this.PageId.ToString(), IsSaveToCommon: IsSaveToCommon);
            }

            // McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {

            if (frmName == this.InstanceName)
                base.RestoreLayout(this.InstanceName + this.PageId.ToString(), IsRestoreFromCommon: IsRestoreFromCommon);
            else
            {
                if (pageId == 0)
                    base.RestoreLayout(frmName + (this.InstanceName != null ? this.InstanceName : string.Empty), IsRestoreFromCommon: IsRestoreFromCommon);
                else
                    base.RestoreLayout(this.InstanceName + this.PageId.ToString(), IsRestoreFromCommon: IsRestoreFromCommon);
            }

            // McREAD.Utilities.CFunctions.RestoreLayoutToXML(frmName, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void LoadRef(string frmName, int pageId = 0)
        {
            //this.RestoreLayout(frmName);
            foreach (Control child in this.layoutControl.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "TextBox":
                    case "SimpleButton":
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        btn.ButtonClear();
                        btn.AccessRoleAllowed = AccessRoles.Accounting;
                        btn.LoadButtonDefs(this.InstanceName, pageId);
                        if (btn.Name == "account00")
                        {
                            if (this.PageId == 0)
                            {
                                btn.Appearance.Options.UseImage = false;
                                btn.ImageOptions.Image = null;

                            }
                            else
                            {
                                if (btn.IsPageGroup)
                                {
                                    btn.Appearance.Options.UseImage = true;
                                    btn.ImageOptions.Image = Resources.navigate_left;
                                }
                            }

                        }
                        break;
                }
            }


            //       string strSQL = "SELECT " +
            //McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewaccountInventoryLookup) + " FROM accountInventoryLookup WHERE WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            //       var viewData = new Session().ExecuteQuery(strSQL);
            //       this.xpDataViewaccountInventoryLookup.LoadData(viewData);

            //  this.accountInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.accountInventoryLookUp);
        }

        public void CopyDefs(int branchId, string instanceName)
        {
            //this.RestoreLayout(frmName);
            if (MessageBox.Show("About to Save", "Copy Button Definitions", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (Control child in this.layoutControl.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;

                            btn.CopyButtonDefs(instanceName, branchId, this.PageId);
                            break;
                    }
                }
            }


            //       string strSQL = "SELECT " +
            //McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewaccountInventoryLookup) + " FROM accountInventoryLookup WHERE WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            //       var viewData = new Session().ExecuteQuery(strSQL);
            //       this.xpDataViewaccountInventoryLookup.LoadData(viewData);

            //  this.accountInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.accountInventoryLookUp);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.F9))
            {
            }
            else if (keyData == (Keys.F2))
            {
            }
            else if (keyData == (Keys.F10))
            {
                var xDlg = new xDlgAmount();
                xDlg.ShowDialog();
                if (xDlg.DialogResult == DialogResult.OK)
                {

                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void GetAmount()
        {
            if (ActiveButton.AccountId > 0)
            {
                xDlgAmount dlg = new xDlgAmount();

                dlg.TotalCreditAmount = this.TotalCreditAmount;
                dlg.TotalDebitAmount = this.TotalDebitAmount;
                dlg.Description = ActiveButton.Account.AccountName;
                dlg.IsCredit = this.IsCreditDefault;
                if (ActiveButton.PartnerAccountId > 0)
                {
                    dlg.SetPartnerAccount(ActiveButton.PartnerAccountId, ActiveButton.ButtonAssignment.PartnerAccountName);
                }
                else
                {
                    dlg.IsPartnerAccountSelected = false;
                    dlg.ClearPartnerAccount();
                }

                if (ActiveButton.AccountId == Globals.CreditableTaxWithheld_2307_AccountId)
                {
                    var amount =Math.Round(this.TotalCreditAmount * Globals.CreditableTaxWithheld_2307_Rate, 2);
                    dlg.SetAmount(amount);
                }

                if (ActiveButton.AccountId == Globals.FinalTaxWithheld_2306_AccountId)
                {
                    var amount = Math.Round(this.TotalCreditAmount * Globals.FinalTaxWithheld_2306_Rate, 2);
                    dlg.SetAmount(amount);
                }



                if (dlg.IsCredit)
                {
                    dlg.Text = "[Credit Amount] : " + ActiveButton.Account.AccountName;
                    // dlg.radioGroupAmountSide.EditValue = true;
                    //  dlg.radioGroupAmountSide.SelectedIndex = 1;
                }
                else
                {
                    dlg.Text = "[Debit Amount] : " + ActiveButton.Account.AccountName;
                    // dlg.radioGroupAmountSide.EditValue = false;
                    // dlg.radioGroupAmountSide.SelectedIndex = 0;
                }

                dlg.ShowDialog();

                if (dlg.DialogResult == DialogResult.OK)
                {
                    this.Remarks = dlg.Particulars;
                    this.ActiveButton.IsCredit = dlg.IsCredit;
                    this.ActiveButton.Amount = (decimal)dlg.Amount;
                    this.ActiveButton.IsPartnerAccountSelected = dlg.IsPartnerAccountSelected;
                    RaiseOnAccountConfirmedUpdatedEvent();
                }
                if (ActiveButton.IsOther)
                {
                    ActiveButton.IsOther = false;
                    ActiveButton.AccountId = null;
                    ActiveButton.Account = null;
                }
            }
        }
        private void simpleButton_Click(object sender, EventArgs e)
        {
            //this.account00.BackColor = Color.Red;
            SimpleButton btn = (SimpleButton)sender;
            if (btn.AccountId == 0 && btn.StockInventoryId == null && !btn.IsPageGroup)
            {
                xdlgAccount dlg = new Enterprise.Controls.xdlgAccount();
                dlg.ShowDialog();
                if (dlg.DialogResult == DialogResult.OK)
                {
                    btn.AccountId = (int)dlg.AccountId;
                    btn.Account = ChartOfAccount.GetByAccountId((int)btn.AccountId);
                    btn.IsOther = true;
                }
            }
            if (btn.Account != null && !btn.IsPageGroup)
            {
                GetSubsidiary(btn.Account);
                GetAmount();
            }
            if (btn.IsPageGroup)
            {
                this.PageId = Convert.ToInt32(ActiveButton.DestinationPageId);
                if (this.pageId == 0)
                {
                    this.LoadRef(this.InstanceName);
                }
                else
                    this.LoadRef(this.InstanceName, this.PageId);

                this.RestoreLayout(this.InstanceName + this.PageId.ToString());

            }
        }

        public int? ContactId = null;
        public int? CustomerId = null;
        public int? PersonnelId = null;
        public int? ProviderId = null;
        public string accountCode = "";
        public string subsidiaryName = "";
        public string Remarks = "";

        public int? BranchId
        {
            get;
            set;
        }

        public int? MemberId
        {
            get; set;
        }

        public int? ClientId
        {
            get;
            set;
        }

        public int? SubsidiaryAccountId
        {
            get; 
            set;
        }

        private void GetSubsidiary(ChartOfAccount account)
        {
            if (account == null)
                return;
            string particulars = "";

            if (account.AccountFamilyName.Contains("EXPENSE"))
            {
                // LastAccountIsExpense = true;
            }
            if (account != null)
            {
                if (account.AccountCode != null)
                {
                    accountCode = account.AccountCode;
                }

                bool IsBypass = false;
                SubsidiarySetup subsidiaryAccountSetup = null;
                subsidiaryAccountSetup = SubsidiarySetup.GetByAccountId(account.AccountId);
                if (subsidiaryAccountSetup != null)
                {
                    if (subsidiaryAccountSetup.IsFromChartOfAccount)
                    {
                        var subsidiaryAccount = SubsidiaryAccount.GetByAccountId(account.AccountId);
                        if (subsidiaryAccount != null)
                        {
                            IsBypass = true;
                            SubsidiaryAccountId = subsidiaryAccount.SubsidiaryAccountId;
                            subsidiaryName = subsidiaryAccount.AccountName;
                        }
                    }
                }
                //  view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName);
                if (!IsBypass)
                    if (!Convert.IsDBNull(account.HasSubsidiary))
                    {
                        if (account.HasSubsidiary)
                        {
                            if (account.IsSLContacts && SourceContactId != null)
                            {
                                var xDlg = new xdlgContacts();
                                xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    ContactId = xDlg.ContactId;
                                    //// view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ContactName);
                                    //   toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    subsidiaryName = xDlg.ContactName;
                                }
                            }

                            if (account.IsSLCustomers && SourceCustomerId != null)
                            {
                                var xDlg = new xdlgCustomers();
                                xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    CustomerId = xDlg.CustomerId;
                                    //view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.CustomerName);
                                    //toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    subsidiaryName = xDlg.CustomerName;
                                }
                            }

                            if (account.IsSLBranch && SourceBranchId != null)
                            {
                                var xDlg = new xdlgBranch();
                                xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    BranchId = xDlg.BranchId;
                                    //view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.BranchName);
                                    //toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    subsidiaryName = xDlg.BranchCode;
                                }
                            }
                            if (account.IsSLProviders && SourceProviderId != null)
                            {
                                var xDlg = new xdlgProviders();
                                xDlg.ProviderIdList = account.AllowedProviderIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    ProviderId = xDlg.ProviderId;
                                    // Convert.ToInt32(view.GetRowCellValue(rowHandle, view.Columns["ProviderId"]));
                                    // view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.ProviderName);
                                    // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                                    subsidiaryName = xDlg.ProviderName;
                                }
                            }

                            if (account.IsSLPersonnel && SourcePersonnelId != null)
                            {
                                var xDlg = new xDlgPersonnel();
                                xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    PersonnelId = xDlg.PersonnelId;
                                    // view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.PersonName);
                                    //toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    subsidiaryName = xDlg.PersonName;
                                    string remarks = string.Empty;
                                    if (xDlg.Remarks != null)
                                        if (xDlg.Remarks != string.Empty)
                                            remarks = xDlg.Remarks;
                                    var accountName = account.AccountName + " - " + xDlg.PersonName;
                                    accountName += remarks != string.Empty ? " - " + remarks : remarks;

                                }
                            }
                            if (account.IsSLMembers && SourceMemberId != null)
                            {
                                var xDlg = new xdlgMembers();
                                xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;

                                xDlg.ShowDialog();
                                if (xDlg.DialogResult == DialogResult.OK)
                                {
                                    MemberId = xDlg.MemberId;
                                    // view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.PersonName);
                                    //toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                                    string remarks = string.Empty;
                                    if (xDlg.Remarks != null)
                                        if (xDlg.Remarks != string.Empty)
                                            remarks = xDlg.Remarks;
                                    var accountName = account.AccountName + " - " + xDlg.MemberName;
                                    accountName += remarks != string.Empty ? " - " + remarks : remarks;
                                    subsidiaryName = xDlg.MemberName;
                                }
                            }

                            //if (account.IsSLSubsidiary)
                            //{
                            //    var xDlg = new xdlgSubsidiary();
                            //    xDlg.ShowDialog();
                            //    if (xDlg.DialogResult == DialogResult.OK)
                            //    {
                            //        SubsidiaryAccountId = xDlg.SubsidiaryAccountId;
                            //        // view.SetRowCellValue(rowHandle, view.Columns["AccountName"], account.AccountName + " - " + xDlg.PersonName);
                            //        //toolStripStatusLabel1.Text = "Account Name: " + account.AccountName;
                            //        subsidiaryName = xDlg.SubsidiaryAccountName;
                            //    }
                            //}


                            if (account.IsSLSubsidiary && SourceSubsidiaryAccountId != null)
                            {
                                bool IsPopSubsidiary = true;

                                SubsidiarySetup subs = SubsidiarySetup.GetByAccountId(account.AccountId);
                                if (subs != null)
                                {
                                    if (subs.IsFromChartOfAccount)
                                    {
                                        IsPopSubsidiary = false;
                                        var subsidiaryAccount = SubsidiaryAccount.GetByAccountId(account.AccountId);
                                        if (subsidiaryAccount != null)
                                        {
                                            SubsidiaryAccountId = subsidiaryAccount.SubsidiaryAccountId;
                                            subsidiaryName = subsidiaryAccount.AccountName;
                                        }
                                    }
                                }
                                if (IsPopSubsidiary)
                                {
                                    var xDlg = new xdlgSubsidiary();
                                    xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;

                                    xDlg.ShowDialog();
                                    if (xDlg.DialogResult == DialogResult.OK)
                                    {
                                        string remarks = string.Empty;
                                        if (xDlg.Remarks != null)
                                            if (xDlg.Remarks != string.Empty)
                                                remarks = xDlg.Remarks;
                                        var accountName = account.AccountName + " - " + xDlg.SubsidiaryAccountName;
                                        accountName += remarks != string.Empty ? " - " + remarks : remarks;
                                        SubsidiaryAccountId = xDlg.SubsidiaryAccountId;
                                        subsidiaryName = accountName;

                                    }
                                }
                            }

                        }
                        else
                        {
                            var apConfig = AccountsPayableConfig.GetByCreditAccountId(account.AccountId);
                            var arConfig = AccountsReceivableConfig.GetByDebitAccountId(account.AccountId);

                            //  apConfig = apConfig.GetByCreditAccountId(account.AccountId);
                            // arConfig = arConfig.GetByDebitAccountId(account.AccountId);
                        }
                    }
            }
        }

        private void assignAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var control = sender;
            xdlgAccount dlg = new Enterprise.Controls.xdlgAccount();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                if (ActiveButton != null)
                {
                    ActiveButton.AccountId = (int)dlg.AccountId;
                    ActiveButton.SaveButtonDefs(this.InstanceName, this.PageId);
                }
                else
                    MessageBox.Show("Can't assign. No Active Button Selected.");
            }
        }



        public SimpleButton ActiveButton
        {
            get;
            set;
        }
        private void account00_Enter(object sender, EventArgs e)
        {
            ActiveButton = sender as SimpleButton;
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ActiveButton.IsPageGroup)
                ActiveButton.ClearAssignment(this.InstanceName);
            else
            {
                ActiveButton.ClearAssignment(this.InstanceName);
                // ActiveButton.ClearAssignment(this.InstanceName, (int)ActiveButton.DestinationPageId,IsAllButtons:true);

            }


        }

        private void assignColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.ActiveButton.ButtonColor = dlg.Color;
                this.ActiveButton.SetButtonBackColor(dlg.Color, this.InstanceName);

            }
        }

        private void assignBackColor2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.ActiveButton.ButtonColor = dlg.Color;
                this.ActiveButton.SetButtonBackColor2(dlg.Color, this.InstanceName);

            }
        }

        private void assignOtherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActiveButton.SetAsOtherAccount(this.InstanceName);
        }

        public void ClearEntries()
        {
            this.PersonnelId = null;
            this.ContactId = null;
            this.PersonnelId = null;
            this.CustomerId = null;
            accountCode = "";
            subsidiaryName = "";
            Remarks = "";
            this.AccountId = 0;

        }

        private void allButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            if (ActiveButton != null)
                fontDlg.Font = ActiveButton.Appearance.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;

            if (fontDlg.ShowDialog() == DialogResult.OK)
                foreach (Control child in this.layoutControl.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;
                            btn.SetFont(fontDlg.Font, InstanceName, fontDlg.Color);
                            break;
                    }
                }
        }

        private void setFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
                ActiveButton.ChangeFont(this.InstanceName);
        }

        private void allButtonsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (Control child in this.layoutControl.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;
                            if (btn.AccountId != null)
                            {
                                btn.ButtonColor = dlg.Color;
                                btn.SetButtonBackColor(dlg.Color, this.InstanceName);
                            }
                            break;
                    }
                }
            }
        }

        private void allButtonsToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ClearButtons();
        }


        public void ClearButtons()
        {
            if (MessageBox.Show("About to clear button assignments", "Clear Button Assignment", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (Control child in this.layoutControl.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;
                            if (btn.AccountId != null)
                            {
                                btn.ClearAssignment(this.InstanceName);
                                btn.ButtonClear();
                            }
                            break;
                    }
                }
            }
        }
        private void tscrnAccountDialog_MouseHover(object sender, EventArgs e)
        {
            ActiveButton = sender as SimpleButton;

        }

        private void copyButtonDefsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                string branchId = Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString();

                FormHelper.InputBox("Branch ID#", "Enter Branch ID#", ref branchId);
                string strInstanceName = this.InstanceName;

                FormHelper.InputBox("Instance Name", "Enter Instance Name", ref strInstanceName);

                CopyDefs(Convert.ToInt32(branchId), strInstanceName);
            }
        }

        private void account00_MouseHover(object sender, EventArgs e)
        {
            ActiveButton = sender as SimpleButton;
        }

        private void contextMenuStrip1_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void byParentAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void byPageNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
            {
                string buttonCaption = "Page " + ActiveButton.DestinationPageId.ToString();
                FormHelper.InputBox("Button Caption", "Enter Button Caption", ref buttonCaption);

                // this.PageId = ButtonAssignment.GetLastPageId()+1;
                // ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                ActiveButton.DestinationPageId = ButtonAssignment.GetLastPageId() + 1;
                ActiveButton.IsPageGroup = true;
                ActiveButton.Text = buttonCaption;
                ActiveButton.AccountId = null;
                ActiveButton.PageId = this.PageId;
                ActiveButton.SaveButtonDefs(this.InstanceName, Convert.ToInt32(ActiveButton.PageId));
                // this.RestoreDefaultLayout();
            }


        }

        private void RestoreDefaultLayout()
        {
            //LayoutControlItem childx;
            foreach (var child in this.layoutControl.Items)
            {
                if (child is LayoutControlGroup)
                {
                    foreach (LayoutControlItem layoutItem in ((LayoutControlGroup)child).Items)

                        layoutItem.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                }
            }
        }

        private void saveLayoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SaveLayout(this.InstanceName);
        }

        private void restoreDefaultLayoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.RestoreDefaultLayout();
        }

        private void addPartnerAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var control = sender;
            xdlgAccount dlg = new Enterprise.Controls.xdlgAccount();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                if (ActiveButton != null)
                {
                    ActiveButton.ButtonAssignment.PartnerAccountId = (int)dlg.AccountId;
                    ActiveButton.ButtonAssignment.Save();
                    ActiveButton.ButtonAssignment.Reload();

                }
                else
                    MessageBox.Show("Can't assign. No Active Button Selected.");
            }
        }

        private void changeCaptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
            {

                string buttonCaption = ActiveButton.Text;
                FormHelper.InputBox("Button Caption", "Enter Button Caption", ref buttonCaption);

                ActiveButton.Text = buttonCaption;
                ActiveButton.ChangeCaption(buttonCaption, this.InstanceName);

            }
        }
    }
}
