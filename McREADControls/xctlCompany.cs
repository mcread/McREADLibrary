
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlCompany : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlCompany()
        {
            InitializeComponent();
            this.layoutControlCompany.SetLayoutControlDefaultOptions();

        }

        //public McREAD.Utilities.CFunctions cfunc = new McREAD.Utilities.CFunctions();


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCompanyNameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCompanyNameUpdatedEventHandler OnCompanyNameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCompanyNameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCompanyNameUpdatedEvent != null)
                OnCompanyNameUpdatedEvent(this, new EventArgs());
        }

        public Company company;
        public ContactInfo companyContactInfo;
        public Contact contactPerson;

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

        public ContactInfo SaveCompanyContactInfo()
        {
            this.xctlContactInfo1.contactInfo = this.companyContactInfo;

            //if (company != null)
            //if (company.ContactInfoId == null)
            //    //if (this.xctlContactInfo1.contactInfo != null)
            //    this.xctlContactInfo1.contactInfo.CompanyId = company.CompanyId;


            companyContactInfo = this.xctlContactInfo1.SaveContactInfo();
            return companyContactInfo;
        }

        public Contact SaveContactPerson()
        {
            this.xctlContactInfo2.SaveContactInfo();
            if (this.xctlContactInfo2.contactInfo != null)
                this.xctlNameInfo1.contactInfoId = xctlContactInfo2.contactInfo.ContactInfoId;
            contactPerson = this.xctlNameInfo1.SaveAsContact();
            return contactPerson;
        }



        public Company SaveCompany(Personnel loggedPersonnel = null)
        {
            if (this.IsNotEmpty)
            {
                if (this.radioGroupCompanyType.EditValue != null)

                    if (company == null)
                    {
                        company = new Company();
                        company.IsActive = true;
                    }
                //if (Convert.ToString(this.radioGroupCompanyType.EditValue) == "I")
                //    company = this.xctlNameInfoNameDetails.SaveAsCompany();
                if (company != null)
                {
                    company.CompanyName = this.textEditCompanyName.Text.Trim();
                    if (this.textEditShortname.EditValue != null)
                        company.CompanyCode = this.textEditShortname.EditValue.ToString();
                    if (this.textEdit_TIN.EditValue != null)
                        company.TIN = this.textEdit_TIN.EditValue.ToString();
                    if (this.textEditContactPerson.EditValue != null)
                        company.ContactPersonName = this.textEditContactPerson.EditValue.ToString();
                    if (this.textEditContactTitle.EditValue != null)
                        company.ContactPersonTitle = this.textEditContactTitle.EditValue.ToString();
                    if (companyContactInfo != null)
                    {
                        company.ContactInfoId = companyContactInfo.ContactInfoId;
                        company.CompanyAddress = companyContactInfo.Address1;
                        company.CompanyAddress2 = companyContactInfo.Address2;

                    }
                    if (contactPerson != null)
                    {
                        company.ContactInfoId = contactPerson.ContactId;
                        company.ContactPersonName = contactPerson.ContactName;
                        if (this.textEditContactTitle.EditValue != null)
                            company.ContactPersonTitle = this.textEditContactTitle.EditValue.ToString();
                    }

                    if (this.radioGroupCompanyType.EditValue != null)
                        company.CompanyType = Convert.ToString(this.radioGroupCompanyType.EditValue);
                    if (this.radioGroupCompanyClass.EditValue != null)
                        company.CompanyClass = Convert.ToString(this.radioGroupCompanyClass.EditValue);
                    //company.BranchId = Globals.DefaultBranch.BranchId;
                    // company.CompanyId = Globals.DefaultBranch.CompanyId;
                    if (this.pictureEditCompanyLogo.Image != null)
                    {
                        Image img = null;
                        img = pictureEditCompanyLogo.Image;
                        company.CompanyLogo = McREAD.Utilities.MoreFunctions.ImageToByteArray(img as Image);// VBFunctions.ConvertImageToByte(ref img);


                    }

                    company.Save();

                    if (Branch.GetRowCount() == 0)
                    {

                        var branch = new Branch();
                        branch.CompanyId = company.CompanyId;
                        branch.BranchName = company.CompanyName;
                        branch.BranchAddress = company.CompanyAddress;
                        branch.BranchCode = company.CompanyCode;
                        branch.ContactPersonName = company.ContactPersonName;
                        branch.ContactPersonTitle = company.ContactPersonTitle;
                        branch.BranchContactInfoId = Convert.ToInt32(company.ContactInfoId);
                        if (companyContactInfo != null)
                        {
                            branch.BranchAddress = companyContactInfo.Address1;
                        }
                        branch.Save();

                    }
                }
            }
            return company;
        }

        public void DisplayCompany(Int32 companyId)
        {
            if (companyId > 0)
            {
                company = new Company();
                company = company.Load(companyId);

                if (!Convert.IsDBNull(company.ContactInfoId))
                {
                    companyContactInfo = new ContactInfo();
                    if (company.ContactInfoId > 0)
                    {
                        companyContactInfo = companyContactInfo.Load(Convert.ToInt32(company.ContactInfoId));
                        this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(company.ContactInfoId));
                        if (!this.xctlContactInfo1.IsNotEmpty)
                        {
                            this.layoutControlGroupCompanyContactInfo.Expanded = false;
                        }
                    }
                }
                else
                    this.xctlContactInfo1.DisplayContactInfo();

                if (!Convert.IsDBNull(company.ContactInfoId))
                {
                    contactPerson = new Contact();

                    if (company.ContactInfoId > 0)
                    {
                        contactPerson = contactPerson.Load(Convert.ToInt32(company.ContactInfoId));
                        if (contactPerson != null)
                        {
                            this.xctlNameInfo1.DisplayAsContact(contactPerson.ContactId);
                            if (contactPerson.ContactInfoId > 0)
                                this.xctlContactInfo2.DisplayContactInfo(Convert.ToInt32(contactPerson.ContactInfoId));
                        }
                        if (this.xctlContactInfo2.IsNotEmpty)
                        {
                            this.layoutControlGroupContactPersonContactInfo.Expanded = true;
                        }
                    }
                }
                else
                {
                    this.xctlNameInfo1.DisplayContact();
                    this.xctlContactInfo2.DisplayContactInfo();
                }
                this.textEditCompanyName.Text = company.CompanyName;
                this.textEditShortname.Text = company.CompanyCode;
                this.textEditContactPerson.Text = company.ContactPersonName;
                this.textEditContactTitle.Text = company.ContactPersonTitle;


                this.radioGroupCompanyClass.EditValue = company.CompanyClass;
                this.radioGroupCompanyType.EditValue = company.CompanyType;

                this.pictureEditCompanyLogo.EditValue = company.CompanyLogo;

                //if (company.CompanyType == "I")
                //    this.xctlNameInfoNameDetails.DisplayAsCompany(company.CompanyId);


                int i = 0;
                foreach (RadioGroupItem item in this.radioGroupCompanyClass.Properties.Items)
                {
                    if (company.CompanyClass != null)
                    {
                        if (item.Value.ToString().ToLower() == company.CompanyClass.ToLower().TrimEnd())
                        {
                            this.radioGroupCompanyClass.SelectedIndex = i;
                        }
                    }
                    i++;
                }

                i = 0;
                foreach (RadioGroupItem item in this.radioGroupCompanyType.Properties.Items)
                {
                    if (company.CompanyType != null)
                    {
                        if (item.Value.ToString() == company.CompanyType.ToString())
                        {
                            this.radioGroupCompanyType.SelectedIndex = i;
                            //if (company.CompanyType == "I")
                            //{
                            //    this.layoutControlItemNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            //    this.layoutControlGroupNameDetails.Expanded = true;
                            //}
                            //    this.xctlNameInfoNameDetails.DisplayAsCompany(company.CompanyId);
                            //{
                            //    this.xctlNameInfoNameDetails.DisplayAsCompany(company.CompanyId );


                            //}
                        }
                    }
                    i++;
                }
            }
        }

        private void textEditCompanyName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditCompanyName.EditValue != null)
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
            this.layoutControlGroupName.Expanded = true;
            this.layoutControlGroupName.ExpandButtonVisible = true;
        }

        private void xctlNameInfo1_OnFirstnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditContactPerson.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
        }

        private void xctlNameInfo1_OnLastnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditContactPerson.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
        }

        private void xctlNameInfo1_OnMiddlenameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditContactPerson.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
        }

        private void xctlNameInfo1_OnNameSuffixUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditContactPerson.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
        }

        private void xctlNameInfo1_OnTitleOfCourtesyUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditContactPerson.EditValue = xctlNameInfo1.contact.FullNameWithMiddleInitial();
        }

        private void textEditShortname_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditShortname.EditValue != null)
            {
                this.IsNotEmpty = true;
            }

        }

        private void textEditCompanyName_EditValueChanged_1(object sender, EventArgs e)
        {
            this.IsNotEmpty = true;
            RaiseOnCompanyNameUpdatedEvent();

        }

        private void radioGroupCompanyType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.radioGroupCompanyType.EditValue.ToString() == "I")
            {
                //layoutControlGroupNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                //layoutControlGroupNameDetails.Expanded = true;
                this.textEditCompanyName.Enabled = false;
                this.layoutControlItemContactPerson.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemCPPosition.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlGroupContactPersonContactInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            else
            {
                //layoutControlGroupNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.textEditCompanyName.Enabled = true;
                //layoutControlGroupNameDetails.Expanded = false;
                this.layoutControlItemContactPerson.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlItemCPPosition.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlGroupContactPersonContactInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;



            }
        }

        //private void xctlNameInfoNameDetails_OnFirstnameUpdatedEvent(object sender, EventArgs e)
        //{
        //    this.textEditCompanyName.EditValue = this.xctlNameInfoNameDetails.NameDetails.NameLastFirstMI;
        //}

        //private void xctlNameInfoNameDetails_OnLastnameUpdatedEvent(object sender, EventArgs e)
        //{
        //    this.textEditCompanyName.EditValue = this.xctlNameInfoNameDetails.NameDetails.NameLastFirstMI;

        //}

        //private void xctlNameInfoNameDetails_OnMiddlenameUpdatedEvent(object sender, EventArgs e)
        //{
        //    this.textEditCompanyName.EditValue = this.xctlNameInfoNameDetails.NameDetails.NameLastFirstMI;

        //}

        //private void xctlNameInfoNameDetails_OnNameSuffixUpdatedEvent(object sender, EventArgs e)
        //{
        //    this.textEditCompanyName.EditValue = this.xctlNameInfoNameDetails.NameDetails.NameLastFirstMI;

        //}

        //private void xctlNameInfoNameDetails_Leave(object sender, EventArgs e)
        //{
        //    this.layoutControlGroupNameDetails.Expanded = false;
        //}

        private void xctlNameInfoNameDetails_Load(object sender, EventArgs e)
        {

        }

        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlCompany, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContactInfo1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContactInfo2.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlCompany, IsSaveToCommon: IsSaveToCommon);
            this.xctlContactInfo1.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.xctlContactInfo2.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.xctlNameInfo1.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
        }

        private void layoutControlCompany_DoubleClick(object sender, EventArgs e)
        {
            this.xctlContactInfo1.RestoreDefaultLayout();
            this.xctlContactInfo2.RestoreDefaultLayout();
            this.layoutControlCompany.RestoreDefaultLayout();

        }



    }
}
