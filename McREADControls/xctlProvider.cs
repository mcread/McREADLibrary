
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
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlProvider : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlProvider()
        {
         
           InitializeComponent();
            this.session1 = new Session();
            this.layoutControl1.SetLayoutControlDefaultOptions();
            this.layoutControlGroupSupplierNameInfo.ExpandButtonVisible = true;
            this.layoutControlGroupProviderContactInfo.ExpandButtonVisible = true;
        }

        public Provider provider
        {
            get;
            set;
        }
        public ContactInfo providerContactInfo
        {
            get;
            set;
        }
        public Contact contactPerson
        {
            get;
            set;
        }

        private bool isEdit;
        public bool IsEdit
        {
            get
            {
                return isEdit;
            }
            set
            {
                isEdit = value;
                this.xctlContactInfo1.IsEditMode = value;
                this.xctlContactInfo2.IsEditMode = value;
            }
        }

        private bool isAppend;
        public bool IsAppend
        {
            get
            {
                return isAppend;
            }
            set
            {
                isAppend = value;
                this.xctlContactInfo1.IsAppendMode = value;
                this.xctlContactInfo2.IsAppendMode = value;

            }
        }

        private Boolean bolIsNotEmpty = false;
        public Boolean IsNotEmpty
        {
            get
            {
                return bolIsNotEmpty;
            }
            set
            {
                bolIsNotEmpty = value;
            }
        }

        public ContactInfo SaveProviderContactInfo()
        {
            this.xctlContactInfo1.contactInfo = new ContactInfo();
            if (provider != null)
            {
                this.xctlContactInfo1.contactInfo.ProviderId = provider.ProviderId;
            }
            providerContactInfo = this.xctlContactInfo1.SaveContactInfo();
            return providerContactInfo;

        }

        public Contact SaveContactPerson()
        {
            this.xctlContactInfo2.SaveContactInfo();
            if (this.xctlContactInfo2.contactInfo != null)
               this.xctlNameInfo2.contactInfoId = xctlContactInfo2.contactInfo.ContactInfoId;
            contactPerson = this.xctlNameInfo2.SaveAsContact();
            return contactPerson;
        }



        public Provider SaveProvider()
        {
            if (this.IsNotEmpty)
            {
                if (provider == null)
                {
                    provider = new Provider();
                    provider.IsActive = true;
                }
                if (this.radioGroupProviderType.EditValue != null)
                {
                    provider.ProviderType = Convert.ToString(this.radioGroupProviderType.EditValue);
                    if (this.radioGroupProviderType.EditValue.ToString() == "I")
                    {
                        provider = this.xctlNameInfo1.SaveAsProvider(IsEdit);
                    }
                }

                provider.ProviderName = this.textEditProviderName.Text;
                if (this.textEditBusinessStyle.EditValue != null)
                    provider.BusinessStyle = this.textEditBusinessStyle.EditValue.ToString();

                if (this.textEditShortname.EditValue != null)
                    provider.ShortName = this.textEditShortname.EditValue.ToString();
                if (this.textEditContactPerson.EditValue != null)
                    provider.ContactPerson = this.textEditContactPerson.EditValue.ToString();
                if (this.textEditContactTitle.EditValue != null)
                    provider.ContactTitle = this.textEditContactTitle.Text;
                if (providerContactInfo != null)
                    provider.ContactInfoId = providerContactInfo.ContactInfoId;
                if (contactPerson != null)

                    provider.ContactPersonContactId = contactPerson.ContactId;
                if (this.radioGroupProviderType.EditValue != null)
                    provider.ProviderType = Convert.ToString(this.radioGroupProviderType.EditValue);
                if (this.radioGroupProviderClass.EditValue != null)
                    provider.ProviderClass = Convert.ToString(this.radioGroupProviderClass.EditValue);

                if (this.textEditBankAccount.EditValue != null)
                    provider.BankAccountNumber = Convert.ToString(this.textEditBankAccount.EditValue);

                if (this.textEditTaxIDNumber.EditValue != null)
                    provider.TIN = Convert.ToString(this.textEditTaxIDNumber.EditValue);

                provider.CompanyId = Globals.DefaultCompany.CompanyId;
                provider.BranchId = Globals.DefaultBranch.BranchId;
                provider.IsActive = this.checkEditIsACtive.Checked;
                provider.AccountIsRoaming = this.checkEditIsRoaming.Checked;
                provider.Save();
                provider.Reload();
                this.provider = provider as Provider;
            }
            return provider;
        }

        public void DisplayProvider(Int32 providerId)
        {
            if (providerId != 0)
            {
                provider = new Provider();
                provider = provider.Load(providerId);
                if (!Convert.IsDBNull(provider.ContactInfoId))
                {
                    providerContactInfo = new ContactInfo();
                    providerContactInfo = providerContactInfo.Load(Convert.ToInt32(provider.ContactInfoId));
                    this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(provider.ContactInfoId));
                    if (!this.xctlContactInfo1.IsNotEmpty)
                    {
                        this.layoutControlGroupProviderContactInfo.Expanded = false;
                    }

                }
                else
                    this.xctlContactInfo1.DisplayContactInfo();

                if (!Convert.IsDBNull(provider.ContactPersonContactId))
                {
                    contactPerson = new Contact();
                    contactPerson = contactPerson.Load(Convert.ToInt32(provider.ContactPersonContactId));
                    if (contactPerson != null)
                    {
                        this.xctlNameInfo2.DisplayAsContact(contactPerson.ContactId);
                        this.xctlContactInfo2.DisplayContactInfo(Convert.ToInt32(contactPerson.ContactInfoId));
                        if (this.xctlContactInfo2.IsNotEmpty)
                        {
                            this.layoutControlGroupContactPersonContactInfo.Expanded = true;
                        }
                    }
                }
                else
                {
                    this.xctlNameInfo2.DisplayContact();
                    this.xctlContactInfo2.DisplayContactInfo();
                }
                this.textEditProviderName.Text = provider.ProviderName;
                if (provider.BusinessStyle != null)
                    this.textEditBusinessStyle.EditValue = provider.BusinessStyle;
                this.textEditShortname.Text = provider.ShortName;
                this.textEditContactPerson.Text = provider.ContactPerson;
                this.textEditContactTitle.Text = provider.ContactTitle;
                this.radioGroupProviderClass.EditValue = provider.ProviderClass;
                this.radioGroupProviderType.EditValue = provider.ProviderType;
                this.textEditTaxIDNumber.EditValue = provider.TIN;
                this.textEditBankAccount.EditValue = provider.BankAccountNumber;
                this.checkEditIsACtive.Checked = provider.IsActive;
                this.checkEditIsRoaming.Checked = provider.AccountIsRoaming;

                if (provider.ProviderType == "I")
                    this.xctlNameInfo1.DisplayAsProvider(provider.ProviderId);


                int i = 0;
                foreach (RadioGroupItem item in this.radioGroupProviderClass.Properties.Items)
                {
                    if (provider.ProviderClass != null)
                    {
                        if (item.Value.ToString().ToLower() == provider.ProviderClass.ToLower().TrimEnd())
                        {
                            this.radioGroupProviderClass.SelectedIndex = i;
                        }
                    }
                    i++;
                }

                i = 0;
                foreach (RadioGroupItem item in this.radioGroupProviderType.Properties.Items)
                {
                    if (provider.ProviderType != null)
                    {
                        if (item.Value.ToString() == provider.ProviderType.ToString())
                        {
                            this.radioGroupProviderType.SelectedIndex = i;
                        }
                    }
                    i++;
                }
            }
        }

        private void textEditProviderName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditProviderName.EditValue != null)
            {
                this.IsNotEmpty = true;
            }
        }

        private void textEditContactPerson_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditContactPerson.EditValue != null)
            {
                this.IsNotEmpty = true;
            }
        }

        private void textEditContactTitle_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditContactTitle.EditValue != null)
            {
                this.IsNotEmpty = true;
            }
        }


        private void textEditContactPerson_Click(object sender, EventArgs e)
        {
            this.layoutControlGroupContactPerson.ExpandButtonVisible = false;
            this.layoutControlGroupContactPerson.Expanded = !this.layoutControlGroupContactPerson.Expanded;
        }

        private void xctlNameInfo1_OnFirstnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditProviderName.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
            if (textEditProviderName.EditValue != null)
                if (textEditProviderName.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }

        private void xctlNameInfo1_OnLastnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditProviderName.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
            if (textEditProviderName.EditValue != null)
                if (textEditProviderName.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }

        private void xctlNameInfo1_OnMiddlenameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditProviderName.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
            if (textEditProviderName.EditValue != null)
                if (textEditProviderName.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }

        private void xctlNameInfo1_OnNameSuffixUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditProviderName.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
            if (textEditProviderName.EditValue != null)
                if (textEditProviderName.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }

    

        private void textEditShortname_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditShortname.EditValue != null)
            {
                this.IsNotEmpty = true;
            }

        }

        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            this.xctlContactInfo1.RestoreLayout(name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContactInfo2.RestoreLayout(name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo1.RestoreLayout(name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo2.RestoreLayout(name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        
        }

        public void SaveLayout(string name)
        {
            this.xctlContactInfo1.SaveLayout(name);
            this.xctlContactInfo2.SaveLayout(name);
            this.xctlNameInfo1.SaveLayout(name);
            this.xctlNameInfo2.SaveLayout(name);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void layoutControlGroupProviderContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupContactPersonContactInfo.Expanded)
                layoutControlGroupContactPersonContactInfo.Expanded = false;
        }

        private void layoutControlGroupContactPersonContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupProviderContactInfo.Expanded)
                layoutControlGroupProviderContactInfo.Expanded = false;
        }

        private void textEditProviderName_Click(object sender, EventArgs e)
        {
            this.layoutControlGroupSupplierNameInfo.ExpandButtonVisible =false;
            if (radioGroupProviderType.EditValue != null)
                if (radioGroupProviderType.EditValue.ToString() == "I")
                {
                    this.layoutControlGroupSupplierNameInfo.Expanded = !this.layoutControlGroupSupplierNameInfo.Expanded;
                }
                else
                    this.layoutControlGroupSupplierNameInfo.Expanded = false;

        }

        private void xctlNameInfo2_Leave(object sender, EventArgs e)
        {
            this.layoutControlGroupContactPerson.ExpandButtonVisible = false;
            this.layoutControlGroupContactPerson.Expanded = false;
        }

        private void xctlNameInfo2_OnFirstnameUpdatedEvent(object sender, EventArgs e)
        {
            textEditContactPerson.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
            if (textEditContactPerson.EditValue != null)
                if (textEditContactPerson.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }

        private void xctlNameInfo2_OnLastnameUpdatedEvent(object sender, EventArgs e)
        {
            textEditContactPerson.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
            if (textEditContactPerson.EditValue != null)
                if (textEditContactPerson.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;

        }

        private void xctlNameInfo2_OnMiddlenameUpdatedEvent(object sender, EventArgs e)
        {
            textEditContactPerson.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
            if (textEditContactPerson.EditValue != null)
                if (textEditContactPerson.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;

        }

        private void xctlNameInfo2_OnNameSuffixUpdatedEvent(object sender, EventArgs e)
        {
            textEditContactPerson.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
            if (textEditContactPerson.EditValue != null)
                if (textEditContactPerson.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;

        }

        private void xctlNameInfo2_OnNameUpdatedEvent(object sender, EventArgs e)
        {
            textEditContactPerson.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
            if (textEditContactPerson.EditValue != null)
                if (textEditContactPerson.EditValue.ToString() != string.Empty)
                    this.IsNotEmpty = true;
        }


        private void xctlNameInfo1_OnNameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditProviderName.EditValue = this.xctlNameInfo1.NameDetails.NameLastFirstMI;

        }

        private void textEditContactPerson_Leave(object sender, EventArgs e)
        {
            this.layoutControlGroupProviderContactInfo.Expanded = false;
        }

        private void xctlNameInfo1_Leave(object sender, EventArgs e)
        {
            this.layoutControlGroupSupplierNameInfo.ExpandButtonVisible = false;
            this.layoutControlGroupSupplierNameInfo.Expanded = false;

        }

        private void xctlProvider_Click(object sender, EventArgs e)
        {
        }

        private void xctlNameInfo1_MouseLeave(object sender, EventArgs e)
        {
            this.layoutControlGroupSupplierNameInfo.ExpandButtonVisible = false;
            this.layoutControlGroupSupplierNameInfo.Expanded = false;

        }

        private void xctlNameInfo2_MouseLeave(object sender, EventArgs e)
        {
            this.layoutControlGroupContactPerson.ExpandButtonVisible = false;
            this.layoutControlGroupContactPerson.Expanded = false;

        }

        private void radioGroupProviderType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
