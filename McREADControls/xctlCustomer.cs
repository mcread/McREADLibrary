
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
using DevExpress.Data.Svg;

namespace Enterprise.Controls
{
    public partial class xctlCustomer : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlCustomer()
        {
            InitializeComponent();         
        }

        //public McREAD.Utilities.CFunctions cfunc = new McREAD.Utilities.CFunctions();


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCustomerNameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCustomerNameUpdatedEventHandler OnCustomerNameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCustomerNameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCustomerNameUpdatedEvent != null)
                OnCustomerNameUpdatedEvent(this, new EventArgs());
        }

        public Customer customer;
        public ContactInfo customerContactInfo;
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

        public ContactInfo SaveCustomerContactInfo()
        {
            this.xctlContactInfo1.contactInfo = this.customerContactInfo;

            if (customer != null)
                if (customer.ContactInfoId == null)
                    if (this.xctlContactInfo1.contactInfo != null)
                        this.xctlContactInfo1.contactInfo.CustomerId = customer.CustomerId;


            customerContactInfo = this.xctlContactInfo1.SaveContactInfo();
            return customerContactInfo;
        }

        public Contact SaveContactPerson()
        {
            this.xctlContactInfo2.SaveContactInfo();
            if (this.xctlContactInfo2.contactInfo != null)
                this.xctlNameInfo1.contactInfoId = xctlContactInfo2.contactInfo.ContactInfoId;
            contactPerson = this.xctlNameInfo1.SaveAsContact();
            return contactPerson;
        }



        public Customer SaveCustomer(Personnel loggedPersonnel = null, bool IsEdit =false)
        {
            if (this.IsNotEmpty)
            {
                    if (customer == null)
                    {
                        customer = new Customer();
                        customer.IsActive = true;
                    } 
                
                //if (this.radioGroupCustomerType.EditValue != null)
              
                if (Convert.ToString(this.radioGroupCustomerType.EditValue) == "I")
                    customer = this.xctlNameInfo2.SaveAsCustomer(IsEdit);
                if (customer != null)
                {
                    customer.CustomerName = this.textEditCustomerName.Text;
                    if (this.textEditBusinessStyle.EditValue != null)
                        customer.BusinessStyle = this.textEditBusinessStyle.EditValue.ToString();
                    if (this.textEditShortname.EditValue != null)
                        customer.ShortName = this.textEditShortname.EditValue.ToString();

                    if (this.textEditContactPerson.EditValue != null)
                        customer.ContactPerson = this.textEditContactPerson.EditValue.ToString();
                    if (this.textEditContactTitle.EditValue != null)
                        customer.ContactTitle = this.textEditContactTitle.EditValue.ToString();
                    if (customerContactInfo != null)
                    {
                        customer.ContactInfoId = customerContactInfo.ContactInfoId;
                    }
                    if (contactPerson != null)
                    {
                        customer.ContactPersonContactId = contactPerson.ContactId;
                    }
                    if (this.radioGroupCustomerType.EditValue != null)
                        customer.CustomerType = Convert.ToString(this.radioGroupCustomerType.EditValue);
                    if (this.radioGroupCustomerClass.EditValue != null)
                        customer.CustomerClass = Convert.ToString(this.radioGroupCustomerClass.EditValue);
                    if (this.textEdit_TIN.EditValue != null)
                        customer.TIN = this.textEdit_TIN.EditValue.ToString();
                    if (this.spinEditPaymentTerms.EditValue != null)
                        customer.PaymentTerms = Convert.ToInt32(this.spinEditPaymentTerms.EditValue);

                    customer.BranchId = Globals.DefaultBranch.BranchId;
                    customer.CompanyId = Globals.DefaultBranch.CompanyId;
                    customer.Save();
                    customer.Reload();
                }
            }
            return customer;
        }
        
        

        public void DisplayCustomer(Int32 customerId)
        {
            if (customerId > 0)
            {
                customer = new Customer();
                customer = customer.Load(customerId);
                if (!Convert.IsDBNull(customer.ContactInfoId))
                {
                    customerContactInfo = new ContactInfo();
                    if (customer.ContactInfoId > 0)
                    {
                        customerContactInfo = customerContactInfo.Load(Convert.ToInt32(customer.ContactInfoId));
                        this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(customer.ContactInfoId));
                        if (!this.xctlContactInfo1.IsNotEmpty)
                        {
                            this.layoutControlGroupCustomerContactInfo.Expanded = false;
                        }
                    }
                }
                else
                    this.xctlContactInfo1.DisplayContactInfo();

                if (!Convert.IsDBNull(customer.ContactPersonContactId))
                {
                    contactPerson = new Contact();

                    if (customer.ContactPersonContactId > 0)
                    {
                        contactPerson = contactPerson.Load(Convert.ToInt32(customer.ContactPersonContactId));
                        this.xctlNameInfo1.DisplayAsContact(contactPerson.ContactId);
                        if (contactPerson.ContactInfoId > 0)
                            this.xctlContactInfo2.DisplayContactInfo(Convert.ToInt32(contactPerson.ContactInfoId));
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
                this.textEditCustomerName.Text = customer.CustomerName;
                if (customer.BusinessStyle != null)
                    this.textEditBusinessStyle.EditValue = customer.BusinessStyle;
                this.textEditShortname.Text = customer.ShortName;
                this.textEditContactPerson.Text = customer.ContactPerson;
                this.textEditContactTitle.Text = customer.ContactTitle;
                this.textEdit_TIN.Text = customer.TIN;
                this.spinEditPaymentTerms.EditValue = customer.PaymentTerms;


                this.radioGroupCustomerClass.EditValue = customer.CustomerClass;
                this.radioGroupCustomerType.EditValue = customer.CustomerType;

                if (customer.CustomerType == "I")
                    this.xctlNameInfo2.DisplayAsCustomer(customer.CustomerId);


                int i = 0;
                foreach (RadioGroupItem item in this.radioGroupCustomerClass.Properties.Items)
                {
                    if (customer.CustomerClass != null)
                    {
                        if (item.Value.ToString().ToLower() == customer.CustomerClass.ToLower().TrimEnd())
                        {
                            this.radioGroupCustomerClass.SelectedIndex = i;
                        }
                    }
                    i++;
                }

                i = 0;
                foreach (RadioGroupItem item in this.radioGroupCustomerType.Properties.Items)
                {
                    if (customer.CustomerType != null)
                    {
                        if (item.Value.ToString() == customer.CustomerType.ToString())
                        {
                            this.radioGroupCustomerType.SelectedIndex = i;
                            if (customer.CustomerType == "I")
                            {
                                this.layoutControlItemNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                this.layoutControlGroupNameDetails.Expanded = true;
                            }
                            //    this.xctlNameInfoNameDetails.DisplayAsCustomer(customer.CustomerId);
                            //{
                            //    this.xctlNameInfoNameDetails.DisplayAsCustomer(customer.CustomerId );


                            //}
                        }
                    }
                    i++;
                }
            }
        }

        private void textEditCustomerName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditCustomerName.EditValue != null)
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

        private void textEditCustomerName_EditValueChanged_1(object sender, EventArgs e)
        {
            this.IsNotEmpty = true;
            RaiseOnCustomerNameUpdatedEvent();

        }

        private void radioGroupCustomerType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.radioGroupCustomerType.EditValue.ToString() == "I")
            {
                this.layoutControlItemBusinessStyle.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                layoutControlGroupNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                layoutControlGroupNameDetails.Expanded = true;
                this.textEditCustomerName.Enabled = false;
                this.layoutControlItemContactPerson.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemCPPosition.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlGroupContactPersonContactInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            else
            {
                this.layoutControlItemBusinessStyle.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                layoutControlGroupNameDetails.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.textEditCustomerName.Enabled = true;
                layoutControlGroupNameDetails.Expanded = false;
                this.layoutControlItemContactPerson.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlItemCPPosition.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlGroupContactPersonContactInfo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            }
        }

        private void xctlNameInfoNameDetails_OnFirstnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditCustomerName.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;
        }

        private void xctlNameInfoNameDetails_OnLastnameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditCustomerName.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;

        }

        private void xctlNameInfoNameDetails_OnMiddlenameUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditCustomerName.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;

        }

        private void xctlNameInfoNameDetails_OnNameSuffixUpdatedEvent(object sender, EventArgs e)
        {
            this.textEditCustomerName.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;

        }

        private void xctlNameInfoNameDetails_Leave(object sender, EventArgs e)
        {
            this.layoutControlGroupNameDetails.Expanded = false;
        }

        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlCustomer, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContactInfo1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlContactInfo2.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo1.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo2.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlCustomer, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            this.xctlContactInfo1.SaveLayout(frmName,  IsSaveToCommon: IsSaveToCommon);
            this.xctlContactInfo2.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.xctlNameInfo1.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.xctlNameInfo2.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
        }

        private void layoutControlCustomer_DoubleClick(object sender, EventArgs e)
        {
            this.xctlContactInfo1.RestoreDefaultLayout();
            this.xctlContactInfo2.RestoreDefaultLayout();
            this.layoutControlCustomer.RestoreDefaultLayout();
        }

        private void layoutControlCustomer_ShowCustomization(object sender, EventArgs e)
        {
            if (Globals.IsConfigure)
            {

            }
        }

        private void layoutControlGroupCustomerContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupContactPersonContactInfo.Expanded)
                layoutControlGroupContactPersonContactInfo.Expanded = false;
        }

        private void layoutControlGroupContactPersonContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupCustomerContactInfo.Expanded)
                layoutControlGroupCustomerContactInfo.Expanded = false;

        }

        private void xctlNameInfoNameDetails_OnNameUpdatedEvent(object sender, EventArgs e)
        {
             this.textEditCustomerName.EditValue = this.xctlNameInfo2.NameDetails.NameLastFirstMI;

        }

        private void simpleButtonAdd2ndAddress_Click(object sender, EventArgs e)
        {
            Dialogs.xdlgContactInfo dlg=new Dialogs.xdlgContactInfo(customerId:this.customer.CustomerId,providerId:null);
            
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {

            }
        }
    }
}
