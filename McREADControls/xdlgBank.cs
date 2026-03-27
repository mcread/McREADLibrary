using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls

{
    public partial class xdlgBank : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgBank()
        {
            InitializeComponent();
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
        }

        public Bank BankInfo
        { 
            get; 
            set; 
        }

        public string formAlias;

        public bool IsSaveUponSavings=true;

        private void xdlgBank_Load(object sender, EventArgs e)
        {
            Enterprise.Controls.Globals.ProviderClass = "S";
            this.lookUpEditProviderId.Properties.DisplayMember = "ProviderName";
            this.lookUpEditProviderId.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
            this.lookUpEditProviderId.Properties.DisplayMember = "ProviderName";
            this.lookUpEditProviderId.Properties.ValueMember = "ProviderId";
            // this.searhEditLookUpAccountNames.Properties.DataSource = Enterprise.Controls.Globals.AccountNameLookUp;
            this.searchEditLookUpAccountNames.Properties.DataSource = Enterprise.Controls.Globals.ChartOfAccountLookUp;
            this.searchEditLookUpAccountNames.Properties.DisplayMember = "AccountName";
            this.searchEditLookUpAccountNames.Properties.ValueMember = "AccountId";

            this.lookUpEditBankCode.Properties.DataSource = Enterprise.Controls.Globals.BankCodeLookUp;
            this.lookUpEditBankCode.Properties.DisplayMember = "BankCode";
            this.lookUpEditBankCode.Properties.ValueMember = "BankCode";
            this.bsiUtil.Enabled = true;
        }

        private void comboBoxEditCurrencyCode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void searhEditLookUpAccountNames_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void xdlgBank_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to save bank information", "Save Bank Info", MessageBoxButtons.OKCancel
               ) == System.Windows.Forms.DialogResult.OK)
            {
                BankInfo = new Bank();
                BankInfo.AccountId = Convert.ToInt32(this.searchEditLookUpAccountNames.EditValue);
                BankInfo.AccountName = this.searchEditLookUpAccountNames.Text;
                BankInfo.AccountNumber = this.textEditAccountNumber.Text.ToString();
                BankInfo.AccountType = this.comboBoxEditAccountType.SelectedText.ToString();
                BankInfo.BankBranch = this.textEditBankBranch.Text.ToString();
                BankInfo.BankCode = this.lookUpEditBankCode.Text.ToString();
                BankInfo.BankName = this.textEditBankName.Text.ToString();
                BankInfo.CurrencyCode = this.comboBoxEditCurrencyCode.SelectedText.ToString();
                BankInfo.LastCheckNumber = this.textEditLastCheckNo.Text.ToString();
                BankInfo.NumberOfCheckDigits = Convert.ToInt32(this.spinEditCheckDigits.EditValue);
                if (IsSaveUponSavings)
                    BankInfo.Save();
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        public void RestoreLayout( bool IsRestoreFromCommon = false)
        {
            if (formAlias != null)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formAlias, ref this.layoutControlBankInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControlBankInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon); 

        }

        public void SaveLayout()
        {
            if (formAlias != null)
                McREAD.Utilities.CFunctions.SaveLayoutToXML(formAlias, this.layoutControlBankInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.layoutControlBankInfo, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
 
        }

        private void xdlgBank_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            RestoreLayout();
        }

        private void xdlgBank_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }

        private void bsiUtil_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveLayout();
        }

        private void iRestore_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RestoreLayout();
        }

        public void LoadControls()
        {
            if (BankInfo!=null)
            {
                if (BankInfo.AccountNumber != null)
                    this.textEditAccountNumber.EditValue = BankInfo.AccountNumber;
                if (BankInfo.AccountType != null)
                    this.comboBoxEditAccountType.EditValue = BankInfo.AccountType;
                if (BankInfo.BankName!=null)
                    this.textEditBankName.EditValue = BankInfo.BankName;
                if (BankInfo.BankBranch != null)
                    this.textEditBankBranch.EditValue = BankInfo.BankBranch;
                if (BankInfo.AccountId!=null)
                    this.searchEditLookUpAccountNames.EditValue = BankInfo.AccountId;
                if (BankInfo.BankCode != null)
                    this.lookUpEditBankCode.EditValue = BankInfo.BankCode;
                if (BankInfo.CurrencyCode != null)
                    this.comboBoxEditCurrencyCode.EditValue=BankInfo.CurrencyCode;
                if (BankInfo.LastCheckNumber != null)
                    this.textEditLastCheckNo.EditValue = BankInfo.LastCheckNumber;
                if (BankInfo.NumberOfCheckDigits != null)
                    this.spinEditCheckDigits.EditValue = BankInfo.NumberOfCheckDigits;
            }

        }
    }
}
