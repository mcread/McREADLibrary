//Test
using System;
using System.Collections.Generic;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlChartOfAccount : Enterprise.Controls.DerivedClasses.McControl
    {
        public xctlChartOfAccount()
        {
            InitializeComponent();
            this.layoutControl1.SetLayoutControlDefaultOptions();
        }

        public ChartOfAccount account { get; set; }


        public int SelectedRowsCount { get; set; }

        private void checkButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void loadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.xpDataViewAccountClass1.LoadData();
                this.xpDataViewAccountFamily1.LoadData();
                // this.xpDataViewChartOfAccount1.PopulateProperties();
                this.xpDataViewChartOfAccount1.LoadData();
                this.xpDataViewCReportPart1.LoadData();
                this.checkedComboBoxEditBranches.Properties.DataSource = Enterprise.Controls.Globals.BranchLookUp;
                // accountClassTableAdapter.Fill(enterpriseDataset.AccountClass);
                // accountFamilyTableAdapter.Fill(enterpriseDataset.AccountFamily);
                // chartOfAccountTableAdapter.Fill(enterpriseDataset.ChartOfAccount);
                // cReportPartTableAdapter.Fill(enterpriseDataset.CReportPart);
            }
        }

        private void xctlChartOfAccount_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                if (Globals.IsUseClient)
                {
                    this.checkComboBoxEditSubsidiaryType.Properties.Items.Insert(this.checkComboBoxEditSubsidiaryType.Properties.Items.Count - 1, new DevExpress.XtraEditors.Controls.CheckedListBoxItem('T', "Client"));
                }
                if (Globals.IsUseMember)
                {
                    this.checkComboBoxEditSubsidiaryType.Properties.Items.Insert(this.checkComboBoxEditSubsidiaryType.Properties.Items.Count - 1, new DevExpress.XtraEditors.Controls.CheckedListBoxItem('M', "Member"));
                }
                if (Globals.IsUseBranch)
                {
                    this.checkComboBoxEditSubsidiaryType.Properties.Items.Insert(this.checkComboBoxEditSubsidiaryType.Properties.Items.Count - 1, new DevExpress.XtraEditors.Controls.CheckedListBoxItem('B', "Branch"));
                }
                if (Globals.IsUseSubsidiary)
                {
                    this.checkComboBoxEditSubsidiaryType.Properties.Items.Insert(this.checkComboBoxEditSubsidiaryType.Properties.Items.Count - 1, new DevExpress.XtraEditors.Controls.CheckedListBoxItem('Y', "Subsidiary"));
                }
                    this.checkComboBoxEditSubsidiaryType.Properties.Items.Insert(this.checkComboBoxEditSubsidiaryType.Properties.Items.Count - 1, new DevExpress.XtraEditors.Controls.CheckedListBoxItem('N', "None"));

                loadRef();
                if (SelectedRowsCount > 1)
                {
                    textEditAccountCode.Enabled = false;
                    textEditAccountName.Enabled = false;
                    spinEditSortOrder.Enabled = false;
                }

                if (Enterprise.Controls.Globals.BranchLookUp.Count > 1)
                    this.layoutControlItemBranches.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                else
                    this.layoutControlItemBranches.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                if (account != null)
                    this.LoadAccount();
            }
        }

        private void lookUpEditAccountFamily_EditValueChanged(object sender, EventArgs e)
        {
            this.xpDataViewAccountClass1.WhereClause = "AccountFamilyName='" + Convert.ToString(lookUpEditAccountFamily.EditValue) + "'";
            this.xpDataViewAccountClass1.LoadData();
            //  accountClassTableAdapter.FillByAccountFamilyName(enterpriseDataset.AccountClass, Convert.ToString(lookUpEditAccountFamily.EditValue));
        }

        private void lookUpEditAccountClass_EditValueChanged(object sender, EventArgs e)
        {
            this.xpDataViewChartOfAccount1.WhereClause = "AccountClassName='" + Convert.ToString(lookUpEditAccountClass.EditValue) + "'";
            this.xpDataViewChartOfAccount1.LoadData();
            //chartOfAccountTableAdapter.FillByAccountClassName(enterpriseDataset.ChartOfAccount, Convert.ToString(lookUpEditAccountClass.EditValue));
        }

        public void LoadAccount()
        {
            if (account != null)
            {
                if (account.AccountCode != null)
                {
                    textEditAccountCode.EditValue = account.AccountCode;
                }
                if (account.AccountClassName != null)
                {
                    lookUpEditAccountClass.EditValue = account.AccountClassName;
                }
                if (account.AccountFamilyName != null)
                {
                    lookUpEditAccountFamily.EditValue = account.AccountFamilyName;
                }
                if (account.AccountName != null)
                {
                    textEditAccountName.EditValue = account.AccountName;
                }
                if (account.AccountShortName != null)
                {
                    textEditAccountShortName.EditValue = account.AccountShortName;
                }
                if (account.ParentAccountId != null)
                {
                    lookUpEditParentAccount.EditValue = account.ParentAccountId;
                }
                if (account.ReportPart != null)
                {
                    lookUpEditReportPart.EditValue = account.ReportPart;
                }
                checkEditHasSL.Checked = account.HasSubsidiary;
                checkEditIsActive.EditValue = account.IsActive;
                checkButtonIsCashReceiptItem.Checked = account.IsCashReceiptItem;
                checkButtonIsGL.Checked = account.IsGLAccount;
                checkButtonIsSL.Checked = account.IsSLAccount;
                checkComboBoxEditSubsidiaryType.EditValue = string.Empty;
                if (account.IsSLContacts)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString()!=string.Empty ? ",": string.Empty) + "F";
                }
                if (account.IsSLPersonnel)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "P";
                }
                if (account.IsSLCustomers)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "C";
                }
                if (account.IsSLProviders)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "S";
 
                }
                if (account.IsSLMembers)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "M";
                }
                if (account.IsSLBranch)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "B";
                }
                if (account.IsSLSubsidiary)
                {
                    checkComboBoxEditSubsidiaryType.EditValue += (checkComboBoxEditSubsidiaryType.EditValue.ToString() != string.Empty ? "," : string.Empty) + "Y";
                }

                if (account.IsCashAccount)
                    checkEditIsCashAccount.Checked = true;
                else
                    checkEditIsCashAccount.Checked = false;

                checkEditIsVisible.EditValue = account.IsVisible;
                this.checkedComboBoxEditBranches.EditValue = account.HostBranchIds;

                this.checkedComboBoxEditBranches.Enabled = account.HasSubsidiary;
                this.checkedComboBoxEditBranches.Refresh();
                //if (account.HasSubsidiary)
                //    checkComboBoxEditSubsidiaryType.EditValue = account.

            }
        }
        public ChartOfAccount SaveSelectedAccount(ChartOfAccount account)
        {
            if (account == null)
            {
                account = new ChartOfAccount();
            }
            if (lookUpEditAccountFamily.EditValue != null)
            {
                account.AccountFamilyName = Convert.ToString(lookUpEditAccountFamily.EditValue);
            }
            if (lookUpEditAccountClass.EditValue != null)
            {
                account.AccountClassName = Convert.ToString(lookUpEditAccountClass.EditValue);
            }
            if (textEditAccountName.EditValue != null)
            {
                account.AccountName = Convert.ToString(textEditAccountName.EditValue);
            }
            if (textEditAccountShortName.EditValue != null)
            {
                account.AccountShortName = Convert.ToString(textEditAccountShortName.EditValue);
            }

            if (lookUpEditParentAccount.EditValue != null)
            {
                account.ParentAccountId = Convert.ToInt32(lookUpEditParentAccount.EditValue);
            }
            else
                account.ParentAccountId = null;

            if (lookUpEditReportPart.EditValue != null)
            {
                account.ReportPart = Convert.ToString(lookUpEditReportPart.EditValue);
            }
            if (checkEditIsActive.EditValue != null)
            {
                account.IsActive = Convert.ToBoolean(checkEditIsActive.EditValue);
            }
            if (checkEditIsVisible.EditValue != null)
            {
                account.IsVisible = Convert.ToBoolean(checkEditIsVisible.EditValue);
            }
            account.IsCashReceiptItem = Convert.ToBoolean(checkButtonIsCashReceiptItem.Checked);

            account.HostBranchIds = Convert.ToString(this.checkedComboBoxEditBranches.EditValue);

            account.IsCashAccount = checkEditIsCashAccount.Checked;

            account.Save();

            return account;
        }

        public ChartOfAccount SaveAccount()
        {
            if (account == null)
            {
                account = new ChartOfAccount();
            }
            if (textEditAccountCode.EditValue != null)
            {
                account.AccountCode = Convert.ToString(textEditAccountCode.EditValue);
            }
            else
                account.AccountCode = null;

            account.AccountName = Convert.ToString(textEditAccountName.EditValue);

            if (textEditAccountShortName.EditValue != null)
            {
                account.AccountShortName = Convert.ToString(textEditAccountShortName.EditValue);
            }
            if (lookUpEditAccountFamily.EditValue != null)
            {
                account.AccountFamilyName = Convert.ToString(lookUpEditAccountFamily.EditValue);
            }
            else
                account.AccountFamilyName = null;

            if (lookUpEditAccountClass.EditValue != null)
            {
                account.AccountClassName = Convert.ToString(lookUpEditAccountClass.EditValue);
            }
            else
                account.AccountClassName = null;

            if (lookUpEditParentAccount.EditValue != null)
            {
                account.ParentAccountId = Convert.ToInt32(lookUpEditParentAccount.EditValue);
            }
            else
                account.ParentAccountId = null;

            if (lookUpEditReportPart.EditValue != null)
            {
                account.ReportPart = Convert.ToString(lookUpEditReportPart.EditValue);
            }
            else
                account.ReportPart = null;

            if (checkEditIsActive.EditValue != null)
            {
                account.IsActive = Convert.ToBoolean(checkEditIsActive.EditValue);
            }
            if (checkEditHasSL.EditValue != null)
            {
                account.HasSubsidiary = Convert.ToBoolean(checkEditHasSL.EditValue);
            }
            account.IsGLAccount = Convert.ToBoolean(checkButtonIsGL.Checked);
            account.IsSLAccount = Convert.ToBoolean(checkButtonIsSL.Checked);

            if (spinEditSortOrder.EditValue != null)
            {
                account.SortOrder = Convert.ToInt16(spinEditSortOrder.EditValue);
            }
            else
                account.SortOrder = 0;

            if (checkEditIsVisible.EditValue != null)
            {
                account.IsVisible = Convert.ToBoolean(checkEditIsVisible.EditValue);
            }

            account.IsCashReceiptItem = Convert.ToBoolean(checkButtonIsCashReceiptItem.Checked);
            account.IsSLProviders = false;
            account.IsSLContacts = false;
            account.IsSLCustomers = false;
            account.IsSLPersonnel = false;
            account.IsSLBranch = false;
            account.IsSLMembers = false;
            account.IsSLSubsidiary = false;
            account.IsSLClient = false;


            char[] nums = checkComboBoxEditSubsidiaryType.EditValue.ToString().ToCharArray();
            foreach (char n in nums)
            {
                switch (n)
                {
                    case 'T':
                        account.IsSLClient = true; 
                        break;
                    case 'S':
                        account.IsSLProviders = true;
                        //account.IsSLContacts = false;
                        //account.IsSLCustomers = false;
                        //account.IsSLPersonnel = false;
                        //account.IsSLBranch = false;
                        //account.IsSLMembers = false;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'C':
                        //account.IsSLProviders = false;
                        //account.IsSLContacts = false;
                        account.IsSLCustomers = true;
                        //account.IsSLPersonnel = false;
                        //account.IsSLBranch = false;
                        //account.IsSLMembers = false;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'P':
                        //account.IsSLProviders = false;
                        //account.IsSLContacts = false;
                        //account.IsSLCustomers = false;
                        account.IsSLPersonnel = true;
                        //account.IsSLBranch = false;
                        //account.IsSLMembers = false;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'F':
                        //account.IsSLProviders = false;
                        account.IsSLContacts = true;
                        //account.IsSLCustomers = false;
                        //account.IsSLPersonnel = false;
                        //account.IsSLBranch = false;
                        //account.IsSLMembers = false;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'B':
                        //account.IsSLProviders = false;
                        //account.IsSLContacts = false;
                        //account.IsSLCustomers = false;
                        //account.IsSLPersonnel = false;
                        account.IsSLBranch = true;
                        //account.IsSLMembers = false;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'M':
                        //account.IsSLProviders = false;
                        //account.IsSLContacts = false;
                        //account.IsSLCustomers = false;
                        //account.IsSLPersonnel = false;
                        //account.IsSLBranch = false;
                        account.IsSLMembers = true;
                        //account.IsSLSubsidiary = false;
                        break;
                    case 'Y':
                        //account.IsSLProviders = false;
                        //account.IsSLContacts = false;
                        //account.IsSLCustomers = false;
                        //account.IsSLPersonnel = false;
                        //account.IsSLBranch = false;
                        //account.IsSLMembers = false;
                        account.IsSLSubsidiary = true;
                        break;
                    case 'N':
                        account.IsSLProviders = false;
                        account.IsSLContacts = false;
                        account.IsSLCustomers = false;
                        account.IsSLPersonnel = false;
                        account.IsSLBranch = false;
                        account.IsSLMembers = false;
                        account.IsSLSubsidiary = false;
                        account.IsSLClient = false;
                        break;
                    default:
                        break;
                }
            }

            account.IsCashAccount = checkEditIsCashAccount.Checked;

            account.HostBranchIds = Convert.ToString(this.checkedComboBoxEditBranches.EditValue);

            account.Save();

            if (account.IsSLSubsidiary)
            {
                var subAccount = SubsidiaryAccount.CreateNewSubsidiaryAccount(account.AccountName, account, accountCode: string.Empty, typeName: account.GetType().Name, typeNameId: account.AccountId, remarks: string.Empty, hostBranchId: Globals.DefaultBranch.BranchId, IsFromChartOfAccount: true);
            }

            return account;
        }

        private void lookUpEditParentAccount_EditValueChanged(object sender, EventArgs e)
        {

            var parentAccount = ChartOfAccount.GetByAccountId(Convert.ToInt32(lookUpEditParentAccount.EditValue));
            // parentAccount = parentAccount.Load());
            if (parentAccount != null)
            {
                lookUpEditAccountClass.EditValue = parentAccount.AccountClassName;
                lookUpEditAccountFamily.EditValue = parentAccount.AccountFamilyName;
            }
            else
                lookUpEditParentAccount.EditValue = null;
        }

        private void checkEditHasSL_EditValueChanged(object sender, EventArgs e)
        {
            checkComboBoxEditSubsidiaryType.Enabled = Convert.ToBoolean(checkEditHasSL.EditValue);
        }

        private void lookUpEditParentAccount_Properties_Popup(object sender, EventArgs e)
        {
            lookUpEditParentAccount.RestoreGridLayout(this.Name);
        }

        private void lookUpEditParentAccount_Popup(object sender, EventArgs e)
        {
            lookUpEditParentAccount.RestoreGridLayout(this.Name);
        }

        private void lookUpEditParentAccount_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditParentAccount.SaveGridLayout(this.Name);
        }

        public void SetOtherControls(bool state)
        {
            this.layoutControlItemAccountCode.Enabled = state;
            this.layoutControlItemAccountName.Enabled = state;
            this.layoutControlItemShortName.Enabled = state;
            this.layoutControlItemSortOrder.Enabled = state;
            this.layoutControlItemSubsidiaryType.Enabled = state;
            this.layoutControlItemBranches.Enabled = state;
        }
        public bool IsInit = false;
        private void radioGroupSubsidiaryType_EditValueChanged(object sender, EventArgs e)
        {
            CheckedComboBoxEdit cbo = sender as CheckedComboBoxEdit;

            if (account==null)
            {
                System.Windows.Forms.MessageBox.Show("Account not yet created");
                return;
            }

            if (cbo.EditValue != null && !IsInit)
            {
                if (cbo.EditValue.ToString().Contains("S"))
                {
                    var xDlg = new xdlgProviders();
                    xDlg.IsSetup = true;
                    if (account != null)
                        xDlg.ProviderIdList = account.AllowedProviderIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedProviderIdSubsidiaryList = xDlg.ProviderIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("P"))
                {
                    var xDlg = new xDlgPersonnel();
                    xDlg.IsSetup = true;
                    xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedPersonnelIdSubsidiaryList = xDlg.PersonnelIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.PersonnelName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.PersonnelName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("F"))
                {
                    var xDlg = new xdlgContacts();
                    xDlg.IsSetup = true;
                    xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedContactIdSubsidiaryList = xDlg.ContactIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ContactName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ContactName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("B"))
                {
                    var xDlg = new xdlgBranch();
                    xDlg.IsSetup = true;
                    xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedBranchIdSubsidiaryList = xDlg.BranchIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.BranchName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.BranchName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("M"))
                {
                    var xDlg = new xdlgMembers();
                    xDlg.IsSetup = true;
                    xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedMemberIdSubsidiaryList = xDlg.MemberIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.MemberName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.MemberName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("Y"))
                {
                    var xDlg = new xdlgSubsidiary();
                    xDlg.IsSetup = true;
                    xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedSubsidiaryAccountIdSubsidiaryList = xDlg.SubsidiaryAccountIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.SubsidiaryAccountName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.SubsidiaryAccountName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("C"))
                {
                    var xDlg = new xdlgCustomers();
                    xDlg.IsSetup = true;
                    xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        if (account != null)
                            account.AllowedCustomerIdSubsidiaryList = xDlg.CustomerIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.CustomerName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("N"))
                {
                    if (account != null)
                    {
                        account.AllowedProviderIdSubsidiaryList = null;
                        account.AllowedSubsidiaryAccountIdSubsidiaryList = null;
                        account.AllowedMemberIdSubsidiaryList = null;
                        account.AllowedContactIdSubsidiaryList = null;
                        account.AllowedCustomerIdSubsidiaryList = null;
                        account.AllowedPersonnelIdSubsidiaryList = null;
                        account.AllowedBranchIdSubsidiaryList = null;
                    }

                    // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                    // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;

                }
            }
        }

        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
                McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName+this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
          
        }

        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName+this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        private void simpleButtonAllowedSubsidiaryList_Click(object sender, EventArgs e)
        {
            CheckedComboBoxEdit cbo = this.checkComboBoxEditSubsidiaryType as CheckedComboBoxEdit;
            if (cbo.EditValue != null && !IsInit)
            {
                if (cbo.EditValue.ToString().Contains("S"))
                {
                    var xDlg = new xdlgProviders();
                    xDlg.IsSetup = true;
                    xDlg.ProviderIdList = account!=null ? account.AllowedProviderIdSubsidiaryList: string.Empty;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedProviderIdSubsidiaryList = xDlg.ProviderIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("P"))
                {
                    var xDlg = new xDlgPersonnel();
                    xDlg.IsSetup = true;
                    xDlg.PersonnelIdList = account.AllowedPersonnelIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedPersonnelIdSubsidiaryList = xDlg.PersonnelIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.PersonnelName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.PersonnelName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("F"))
                {
                    var xDlg = new xdlgContacts();
                    xDlg.IsSetup = true;
                    xDlg.ContactIdList = account.AllowedContactIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedContactIdSubsidiaryList = xDlg.ContactIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ContactName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ContactName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("B"))
                {
                    var xDlg = new xdlgBranch();
                    xDlg.IsSetup = true;
                    xDlg.BranchIdList = account.AllowedBranchIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedBranchIdSubsidiaryList = xDlg.BranchIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.BranchName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.BranchName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("M"))
                {
                    var xDlg = new xdlgMembers();
                    xDlg.IsSetup = true;
                    xDlg.MemberIdList = account.AllowedMemberIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedMemberIdSubsidiaryList = xDlg.MemberIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.MemberName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.MemberName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("Y"))
                {
                    var xDlg = new xdlgSubsidiary();
                    xDlg.IsSetup = true;
                    xDlg.SubsidiaryAccountIdList = account.AllowedSubsidiaryAccountIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedSubsidiaryAccountIdSubsidiaryList = xDlg.SubsidiaryAccountIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.SubsidiaryAccountName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.SubsidiaryAccountName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("C"))
                {
                    var xDlg = new xdlgCustomers();
                    xDlg.IsSetup = true;
                    xDlg.CustomerIdList = account.AllowedCustomerIdSubsidiaryList;
                    xDlg.ShowDialog();

                    if (xDlg.DialogResult == System.Windows.Forms.DialogResult.OK)
                    {
                        account.AllowedCustomerIdSubsidiaryList = xDlg.CustomerIdList;

                        // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.CustomerName;
                        // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.CustomerName;
                    }
                }
                if (cbo.EditValue.ToString().Contains("N"))
                {

                    account.AllowedProviderIdSubsidiaryList = null;
                    account.AllowedSubsidiaryAccountIdSubsidiaryList = null;
                    account.AllowedMemberIdSubsidiaryList = null;
                    account.AllowedContactIdSubsidiaryList = null;
                    account.AllowedCustomerIdSubsidiaryList = null;
                    account.AllowedPersonnelIdSubsidiaryList = null;
                    account.AllowedBranchIdSubsidiaryList = null;


                    // toolStripStatusLabel1.Text = "Account Name: " + account.AccountName + " - " + xDlg.ProviderName;
                    // toolStripStatusLabel2.Text = "Subsidiary Name:" + xDlg.ProviderName;

                }
            }
        }
    }

}
