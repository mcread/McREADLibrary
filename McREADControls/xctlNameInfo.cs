using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Controls.Helpers;
using Enterprise.Types;

namespace Enterprise.Controls
{



    public partial class xctlNameInfo : Enterprise.Controls.DerivedClasses.McControl
    {

        #region "Events Definitions"

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnNameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNameUpdatedEventHandler OnNameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNameUpdatedEvent()
        {
            // Raise the event by using the () operator.

            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;


            if (OnNameUpdatedEvent != null)
                OnNameUpdatedEvent(this, new EventArgs());
        }


        public delegate void OnFirstnameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnFirstnameUpdatedEventHandler OnFirstnameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnFirstnameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            EventArgs e = new EventArgs();

            this.FirstName = this.textEditFirstname.Text;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;

            if (OnFirstnameUpdatedEvent != null)
                OnFirstnameUpdatedEvent(this, e);
        }
        public delegate void OnNicknameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNicknameUpdatedEventHandler OnNicknameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNicknameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            EventArgs e = new EventArgs();

            this.NickName = this.textEditNickName.Text;

            if (OnNicknameUpdatedEvent != null)
                OnNicknameUpdatedEvent(this, e);
        }

        public delegate void OnLastnameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnLastnameUpdatedEventHandler OnLastnameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnLastnameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            this.LastName = this.textEditLastname.Text;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();
            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;

            if (OnLastnameUpdatedEvent != null)
                OnLastnameUpdatedEvent(this, new EventArgs());
        }

        public delegate void OnMiddlenameUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnMiddlenameUpdatedEventHandler OnMiddlenameUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMiddlenameUpdatedEvent()
        {
            // Raise the event by using the () operator.
            this.MiddleName = this.textEditMiddleName.Text;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;


            if (OnMiddlenameUpdatedEvent != null)
                OnMiddlenameUpdatedEvent(this, new EventArgs());
        }

        public delegate void OnNameSuffixUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNameSuffixUpdatedEventHandler OnNameSuffixUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNameSuffixUpdatedEvent()
        {
            // Raise the event by using the () operator.
            this.NameSuffix = this.textEditSuffix.Text;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;


            if (OnNameSuffixUpdatedEvent != null)
                OnNameSuffixUpdatedEvent(this, new EventArgs());
        }

        public delegate void OnTitleOfCourtesyUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnTitleOfCourtesyUpdatedEventHandler OnTitleOfCourtesyUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnTitleOfCourtesyUpdatedEvent()
        {
            // Raise the event by using the () operator.
            this.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();
            this.NameDetails.NamePrefix = this.TitleOfCourtesy;

            this.NameDetails.FirstName = this.FirstName;
            this.NameDetails.LastName = this.LastName;
            this.NameDetails.MiddleName = this.MiddleName;
            this.NameDetails.NameSuffix = this.NameSuffix;


            if (OnTitleOfCourtesyUpdatedEvent != null)
                OnTitleOfCourtesyUpdatedEvent(this, new EventArgs());
        }

        #endregion "Events"

        public xctlNameInfo()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
           // oldSize = this.Size;
        }

        private NameInfo _NameDetails;
        public Contact contact;
        public Int32 contactInfoId;
        public Int32 contactId;
        public Int32 clientId;
        public Int32 providerId;
        public Personnel person;
        public Client client;
        public Customer customer;
        public Provider provider;
        public Member member;



        public NameInfo NameDetails
        {
            get { return _NameDetails; }
            set
            {
                _NameDetails = value;
            }
        }

        public string FirstName
        {
            get;
            set;
        }
        public string MiddleName
        { get; set; }

        public string NickName
        { get; set; }

        public string LastName
        { get; set; }

        public string NameSuffix
        { get; set; }

        public string TitleOfCourtesy
        { get; set; }

        #region "Methods"
        //public Contact SaveAsContact()
        //{
        //    if (IsNotEmpty())
        //        if (!Contact.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, contact))
        //        {

        //            if (contact == null)
        //            {
        //                contact = new Contact();
        //                contact.IsActive = true;
        //            }
        //            if (contactInfoId != 0)
        //                contact.ContactInfoId = contactInfoId;
        //            if (providerId != 0)
        //                contact.ProviderId = providerId;
        //            if (contactId != 0)
        //                contact.ContactId = contactId;
        //            if (clientId != 0)
        //                contact.ClientId = clientId;

        //            if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
        //                contact.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;

        //            if (!String.IsNullOrEmpty(textEditFirstname.Text))
        //                contact.FirstName = this.textEditFirstname.Text;

        //            if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
        //                contact.MiddleName = this.textEditMiddleName.Text;

        //            if (!String.IsNullOrEmpty(this.textEditNickName.Text))
        //                contact.NickName = this.textEditNickName.Text;

        //            if (!String.IsNullOrEmpty(this.textEditLastname.Text))
        //                contact.LastName = this.textEditLastname.Text;
        //            if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
        //                contact.NameSuffix = this.textEditSuffix.Text;
        //            if (contact.LastName != null && contact.FirstName != null)
        //                contact.ContactName = contact.FullNameWithMiddleInitial();
        //            if (Globals.DefaultBranch != null)
        //            {
        //                if (Globals.DefaultBranch.CompanyId > 0)
        //                    contact.CompanyId = Globals.DefaultBranch.CompanyId;
        //                contact.BranchId = Globals.DefaultBranch.BranchId;
        //            }
        //            contact.IsActive = true;

        //            contact.Save();

        //        }
        //        else
        //            MessageBox.Show("Entry Denied! Duplicate Entry Detected");

        //    return contact;
        //}
        //public Personnel SaveAsPerson()
        //{
        //    try
        //    {
        //        int? personnelId = null;
        //        bool hasDuplicate = false;
        //        if (IsNotEmpty())
        //        {
        //            hasDuplicate = Personnel.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out personnelId);
        //            if (hasDuplicate)
        //                if (MessageBox.Show("Duplicate Name Exist, Is this the same person?", "Duplicate Name Exists", MessageBoxButtons.YesNo) == DialogResult.Yes)
        //                    person = Personnel.GetByPersonnelId(Convert.ToInt32(personnelId));
        //                else
        //                {
        //                    hasDuplicate = false;
        //                    person = null;
        //                }

        //            if (!hasDuplicate || person!=null)
        //            {
        //                if (person == null)
        //                {
        //                    person = new Personnel();
        //                    person.IsActive = true;
        //                }
        //                if (contactInfoId != 0)
        //                    person.ContactInfoId = contactInfoId;

        //                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
        //                    person.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;

        //                if (!String.IsNullOrEmpty(textEditFirstname.Text))
        //                    person.FirstName = this.textEditFirstname.Text;

        //                if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
        //                    person.MiddleName = this.textEditMiddleName.Text;

        //                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
        //                    person.LastName = this.textEditLastname.Text;
        //                if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
        //                    person.NameSuffix = this.textEditSuffix.Text;

        //                if (!String.IsNullOrEmpty(this.textEditNickName.Text))
        //                    person.NickName = this.textEditNickName.Text;

        //                if (person.LastName != null && person.FirstName != null)
        //                    person.PersonName = person.FullNameWithMiddleInitial();
        //                if (Globals.DefaultBranch != null)
        //                {
        //                    if (Globals.DefaultBranch.CompanyId > 0)
        //                        person.CompanyId = Globals.DefaultBranch.CompanyId;
        //                    person.BranchId = Globals.DefaultBranch.BranchId;
        //                }

        //                person.Save();


        //            }
        //            else
        //                MessageBox.Show("Entry Denied! Duplicate Entry Detected");
        //            person.IsActive = true;
        //        }
        //        return person;
        //    }
        //    catch (Exception err)
        //    {
        //        Enterprise.Controls.Globals.LogError(err);
        //        MessageBox.Show(err.Message);
        //        return null;
        //    }
        //}
        public Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User SaveAsBiometricUser(int userId)
        {
            try
            {
                Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User biometriceDeviceUser = null;
                // int? personnelId = null;
                bool hasDuplicate = false;
                bool hasDuplicateUserId = false;
                if (IsNotEmpty())
                {
                    Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User user = null;
                    hasDuplicate = Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out user);
                    hasDuplicateUserId = Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User.IsExistUserId(userId);
                    if (hasDuplicate || hasDuplicateUserId)
                    { }
                    //biometriceDeviceUser = Enterprise.Types.Generated.XPO.Timekeeping.User.GetByUserId(Convert.ToInt32(user.User_Id));
                    if ((!hasDuplicate || biometriceDeviceUser != null) && !hasDuplicateUserId)
                    {
                        if (biometriceDeviceUser == null)
                        {
                            biometriceDeviceUser = new Types.Generated.XPO.Timekeeping.Timekeeping_User(new Session());
                            biometriceDeviceUser.User_Id = userId;
                            biometriceDeviceUser.IsActive = true;
                        }
                        //if (contactInfoId != 0)
                        //    biometriceDeviceUser.ContactInfoId = contactInfoId;

                        //if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                        //    biometriceDeviceUser.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;

                        if (!String.IsNullOrEmpty(textEditFirstname.Text))
                            biometriceDeviceUser.FirstName = this.textEditFirstname.Text;

                        if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
                            biometriceDeviceUser.MiddleName = this.textEditMiddleName.Text;

                        if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                            biometriceDeviceUser.LastName = this.textEditLastname.Text;
                        if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
                            biometriceDeviceUser.NameSuffix = this.textEditSuffix.Text;

                        if (!String.IsNullOrEmpty(this.textEditNickName.Text))
                            biometriceDeviceUser.Nickname = this.textEditNickName.Text;

                        //if (biometriceDeviceUser.LastName != null && biometriceDeviceUser.FirstName != null)
                        //    biometriceDeviceUser..biometriceDeviceUserName = biometriceDeviceUser.FullNameWithMiddleInitial();
                        if (Globals.DefaultBranch != null)
                        {
                            //if (Globals.DefaultBranch.CompanyId != null)
                            //    biometriceDeviceUser.CompanyId = Globals.DefaultBranch.CompanyId;
                            // biometriceDeviceUser.BranchId = Globals.DefaultBranch.BranchId;
                        }

                        biometriceDeviceUser.FullName = biometriceDeviceUser.FullNameWithLastNameFirstFullMiddle();

                        biometriceDeviceUser.Save();
                        biometriceDeviceUser.Reload();


                    }
                    else
                        MessageBox.Show("Entry Denied! Duplicate Entry Detected");
                    //  biometriceDeviceUser.IsActive = true;
                }
                return biometriceDeviceUser;
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                MessageBox.Show(err.Message);
                return null;
            }
        }

        public Customer SaveAsCustomer(bool IsEdit = false)
        {
            object refCustomer = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Customer.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refCustomer, customer))
                    {
                        if (refCustomer != null)
                            if (refCustomer is Customer)
                            {
                                Customer refCust = refCustomer as Customer;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Customer Name:" + refCust.CustomerName + " Use existing customer? ", "Add Customer", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    customer = refCustomer as Customer;
                                else
                                    customer = null;
                            }
                            else
                            {
                                XPCollection refXpC = refCustomer as XPCollection;
                                foreach (Customer item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Customer Name:" + item.CustomerName + " Use existing customer? ", "Add Customer", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        customer = item as Customer;
                                        break;
                                    }
                                    else
                                        customer = null;
                                }
                            }


                    }

                if (customer == null)
                {
                    customer = new Customer();
                    customer.IsActive = true;
                }

                if (textEditFirstname.EditValue != null)
                    customer.FirstName = this.textEditFirstname.EditValue.ToString();
                if (this.textEditLastname.EditValue != null)
                    customer.LastName = this.textEditLastname.EditValue.ToString();

                if (contactInfoId != 0)
                    customer.ContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    customer.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
                    customer.MiddleName = this.textEditMiddleName.Text;

                if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
                    customer.NameSuffix = this.textEditSuffix.Text;

                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    customer.NickName = this.textEditNickName.Text;

                if (customer.LastName != null && customer.FirstName != null)
                    //customer.customerName = customer.FullNameWithMiddleInitial();
                    customer.CustomerName = this.NameDetails.NameLastFirstMI;
                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        customer.CompanyId = Globals.DefaultBranch.CompanyId;
                    customer.BranchId = Globals.DefaultBranch.BranchId;
                }
                customer.IsActive = true;
                customer.Save();
                customer.Reload();


                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Customer Name:" + refCustomer.CustomerName + " Use existing customer? ", "Add Customer", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        customer = refCustomer;

            }
            return customer;
        }


        public Personnel SaveAsPerson(bool IsEdit = false)
        {
            object refPersonnel = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Personnel.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refPersonnel, person))
                    {
                        if (refPersonnel != null)
                            if (refPersonnel is Personnel)
                            {
                                Personnel refCust = refPersonnel as Personnel;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Personnel Name:" + refCust.PersonName + " Use existing person? ", "Add Personnel", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    person = refPersonnel as Personnel;
                                else
                                    person = null;
                            }
                            else
                            {
                                XPCollection refXpC = refPersonnel as XPCollection;
                                foreach (Personnel item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Personnel Name:" + item.PersonName + " Use existing person? ", "Add Personnel", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        person = item as Personnel;
                                        break;
                                    }
                                    else
                                        person = null;
                                }
                            }


                    }
                if (person == null)
                {
                    person = new Personnel();
                    person.IsActive = true;
                }
                if (!String.IsNullOrEmpty(this.FirstName))
                    person.FirstName = this.FirstName;
                if (!String.IsNullOrEmpty(this.LastName))
                    person.LastName = this.LastName;

                if (contactInfoId != 0)
                    person.ContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    person.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.MiddleName))
                    person.MiddleName = this.MiddleName;

                if (!String.IsNullOrEmpty(this.NameSuffix))
                    person.NameSuffix = this.NameSuffix;

                if (!String.IsNullOrEmpty(this.NickName))
                    person.NickName = this.NickName;

                if (person.LastName != null && person.FirstName != null)
                    //person.personName = person.FullNameWithMiddleInitial();
                    person.PersonName = this.NameDetails.NameLastFirstMI;

                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        person.CompanyId = Globals.DefaultBranch.CompanyId;
                    person.BranchId = Globals.DefaultBranch.BranchId;
                }
                person.IsActive = true;
                person.Save();
                person.Reload();

                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Personnel Name:" + refPersonnel.PersonnelName + " Use existing person? ", "Add Personnel", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        person = refPersonnel;

            }
            return person;
        }


        public Provider SaveAsProvider(bool IsEdit = false)
        {
            object refProvider = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Provider.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refProvider, provider))
                    {
                        if (refProvider != null)
                            if (refProvider is Provider)
                            {
                                Provider refCust = refProvider as Provider;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Provider Name:" + refCust.ProviderName + " Use existing provider? ", "Add Provider", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    provider = refProvider as Provider;
                                else
                                    provider = null;
                            }
                            else
                            {
                                XPCollection refXpC = refProvider as XPCollection;
                                foreach (Provider item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Provider Name:" + item.ProviderName + " Use existing provider? ", "Add Provider", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        provider = item as Provider;
                                        break;
                                    }
                                    else
                                        provider = null;
                                }
                            }


                    }
                if (provider == null)
                {
                    provider = new Provider();
                    provider.IsActive = true;
                }
                if (!String.IsNullOrEmpty(this.FirstName))
                    provider.FirstName = this.FirstName;
                if (!String.IsNullOrEmpty(this.LastName))
                    provider.LastName = this.LastName;

                if (contactInfoId != 0)
                    provider.ContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    provider.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.MiddleName))
                    provider.MiddleName = this.MiddleName;

                if (!String.IsNullOrEmpty(this.NameSuffix))
                    provider.NameSuffix = this.NameSuffix;

                if (!String.IsNullOrEmpty(this.NickName))
                    provider.NickName = this.NickName;

                if (provider.LastName != null && provider.FirstName != null)
                    //provider.providerName = provider.FullNameWithMiddleInitial();
                    provider.ProviderName = this.NameDetails.NameLastFirstMI;

                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        provider.CompanyId = Globals.DefaultBranch.CompanyId;
                    provider.BranchId = Globals.DefaultBranch.BranchId;
                }
                provider.IsActive = true;
                provider.Save();
                provider.Reload();

                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Provider Name:" + refProvider.ProviderName + " Use existing provider? ", "Add Provider", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        provider = refProvider;

            }
            return provider;
        }


        public Contact SaveAsContact(bool IsEdit = false)
        {
            object refContact = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Contact.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refContact, contact))
                    {
                        if (refContact != null)
                            if (refContact is Contact)
                            {
                                Contact refCust = refContact as Contact;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Contact Name:" + refCust.ContactName + " Use existing contact? ", "Add Contact", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    contact = refContact as Contact;
                                else
                                    contact = null;
                            }
                            else
                            {
                                XPCollection refXpC = refContact as XPCollection;
                                foreach (Contact item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Contact Name:" + item.ContactName + " Use existing contact? ", "Add Contact", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        contact = item as Contact;
                                        break;
                                    }
                                    else
                                        contact = null;
                                }
                            }


                    }

                if (contact == null)
                {
                    contact = new Contact();
                    contact.IsActive = true;
                }
                if (!String.IsNullOrEmpty(textEditFirstname.Text))
                    contact.FirstName = this.textEditFirstname.Text;
                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    contact.LastName = this.textEditLastname.Text;

                if (contactInfoId != 0)
                    contact.ContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    contact.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
                    contact.MiddleName = this.textEditMiddleName.Text;

                if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
                    contact.NameSuffix = this.textEditSuffix.Text;

                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    contact.NickName = this.textEditNickName.Text;

                if (contact.LastName != null && contact.FirstName != null)
                    //contact.contactName = contact.FullNameWithMiddleInitial();
                    contact.ContactName = this.NameDetails.NameLastFirstMI;
                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        contact.CompanyId = Globals.DefaultBranch.CompanyId;
                    contact.BranchId = Globals.DefaultBranch.BranchId;
                }
                contact.IsActive = true;
                contact.Save();
                contact.Reload();


                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Contact Name:" + refContact.ContactName + " Use existing contact? ", "Add Contact", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        contact = refContact;

            }
            return contact;
        }



        public Client SaveAsClient(bool IsEdit = false)
        {
            object refClient = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Client.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refClient, client))
                    {
                        if (refClient != null)
                            if (refClient is Client)
                            {
                                Client refCust = refClient as Client;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Client Name:" + refCust.ClientName + " Use existing Client? ", "Add Client", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    client = refClient as Client;
                                else
                                    client = null;
                            }
                            else
                            {
                                XPCollection refXpC = refClient as XPCollection;
                                foreach (Client item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Client Name:" + item.ClientName + " Use existing Client? ", "Add Client", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        client = item as Client;
                                        break;
                                    }
                                    else
                                        client = null;
                                }
                            }


                    }

                if (client == null)
                {
                    client = new Client();
                    client.IsActive = true;
                }
                if (!String.IsNullOrEmpty(textEditFirstname.Text))
                    client.FirstName = this.textEditFirstname.Text;
                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    client.LastName = this.textEditLastname.Text;

                if (contactInfoId != 0)
                    client.ClientContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    client.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
                    client.MiddleName = this.textEditMiddleName.Text;

                if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
                    client.NameSuffix = this.textEditSuffix.Text;

                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    client.NickName = this.textEditNickName.Text;

                if (client.LastName != null && client.FirstName != null)
                    //Client.ClientName = Client.FullNameWithMiddleInitial();
                    client.ClientName = this.NameDetails.NameLastFirstMI;
                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        client.CompanyId = Globals.DefaultBranch.CompanyId;
                    client.BranchId = Globals.DefaultBranch.BranchId;
                }
                client.IsActive = true;
                client.Save();
                client.Reload();


                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Client Name:" + refclient.ClientName + " Use existing Client? ", "Add Client", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        Client = refClient;

            }
            return client;
        }


        public Member SaveAsMember(bool IsEdit = false)
        {
            object refMember = null;
            if (IsNotEmpty())
            {
                if (!IsEdit)
                    if (Member.HasDuplicate(this.textEditFirstname.Text, this.textEditLastname.Text, out refMember, member))
                    {
                        if (refMember != null)
                            if (refMember is Member)
                            {
                                Member refCust = refMember as Member;
                                if (MessageBox.Show("Found Duplicate Entry Detected." + " Member Name:" + refCust.MemberName + " Use existing Member? ", "Add Member", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    member = refMember as Member;
                                else
                                    member = null;
                            }
                            else
                            {
                                XPCollection refXpC = refMember as XPCollection;
                                foreach (Member item in refXpC)
                                {
                                    if (MessageBox.Show("Found Duplicate Entry Detected." + " Member Name:" + item.MemberName + " Use existing Member? ", "Add Member", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    {
                                        member = item as Member;
                                        break;
                                    }
                                    else
                                        member = null;
                                }
                            }


                    }

                if (member == null)
                {
                    member = new Member();
                    member.IsActive = true;
                }
                if (!String.IsNullOrEmpty(textEditFirstname.Text))
                    member.FirstName = this.textEditFirstname.Text;
                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    member.LastName = this.textEditLastname.Text;

                if (contactInfoId != 0)
                    member.ContactInfoId = contactInfoId;

                if (!String.IsNullOrEmpty(textEditTitleOfCourtesy.Text))
                    member.TitleOfCourtesy = this.textEditTitleOfCourtesy.Text;


                if (!String.IsNullOrEmpty(this.textEditMiddleName.Text))
                    member.MiddleName = this.textEditMiddleName.Text;

                if (!String.IsNullOrEmpty(this.textEditSuffix.Text))
                    member.NameSuffix = this.textEditSuffix.Text;

                if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                    member.ShortName = this.textEditNickName.Text;

                if (member.LastName != null && member.FirstName != null)
                    //member.MemberName = member.FullNameWithMiddleInitial();
                    member.MemberName = this.NameDetails.NameLastFirstMI;
                if (Globals.DefaultBranch != null)
                {
                    if (Globals.DefaultBranch.CompanyId > 0)
                        member.CompanyId = Globals.DefaultBranch.CompanyId;
                    member.BranchId = Globals.DefaultBranch.BranchId;
                }
                member.IsActive = true;
                member.Save();
                member.Reload();


                //else
                //{
                //    if (MessageBox.Show("Found Duplicate Entry Detected." + " Member Name:" + refmember.MemberName + " Use existing Member? ", "Add Member", MessageBoxButtons.OKCancel) == DialogResult.OK)
                //        Member = refMember;

            }
            return member;
        }


        public Boolean IsNotEmpty()
        {
            bool retVal = false;
            if (!String.IsNullOrEmpty(textEditFirstname.Text))
                if (contact != null)
                    contact.FirstName = this.textEditFirstname.Text;

            if (!String.IsNullOrEmpty(this.textEditLastname.Text))
                if (contact != null)
                    contact.LastName = this.textEditLastname.Text;
            if (!String.IsNullOrEmpty(textEditFirstname.Text) && !String.IsNullOrEmpty(this.textEditLastname.Text))
                retVal = true;
            return retVal;

        }

        public void Clear()
        {
            this.textEditFirstname.EditValue = null;
            this.textEditLastname.EditValue = null;
            this.textEditMiddleName.EditValue = null;
            this.textEditSuffix.EditValue = null;
            this.textEditNickName.EditValue = null;
            this.NameDetails = new Enterprise.Types.NameInfo();


        }
        public void DisplayName(string lastname, string firstname, string middlename, string suffix, string nickname)
        {

            this.textEditFirstname.EditValue = firstname;
            this.textEditLastname.EditValue = lastname;
            this.textEditMiddleName.EditValue = middlename;
            this.textEditSuffix.EditValue = suffix;
            this.textEditNickName.EditValue = nickname;

        }
        public void DisplayName()
        {

            this.textEditFirstname.EditValue = this.FirstName;
            this.textEditLastname.EditValue = this.LastName;
            this.textEditMiddleName.EditValue = this.MiddleName;
            if (this.NameSuffix != null)
                this.textEditSuffix.EditValue = this.NameSuffix;
            else
                this.layoutControlItemNameSuffix.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            if (this.NickName != null)
                this.textEditNickName.EditValue = this.NickName;
            else
                this.layoutControlItemNameSuffix.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        }
        public void LoadControls()
        {
            this.textEditTitleOfCourtesy.EditValue = TitleOfCourtesy;
            this.textEditFirstname.EditValue = FirstName;
            this.textEditLastname.EditValue = LastName;
            this.textEditMiddleName.EditValue = MiddleName;
            this.textEditSuffix.EditValue = NameSuffix;
            this.textEditNickName.EditValue = NickName;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.FirstName = FirstName;
            this.NameDetails.MiddleName = MiddleName;
            this.NameDetails.LastName = LastName;
            this.NameDetails.NameSuffix = NameSuffix;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="contactId"></param>
        public void DisplayAsContact(Int32 contactId)
        {
            if (contact == null || contactId == 0)
                contact = new Contact();
            if (contactId != 0)
                contact = contact.Load(contactId);


            this.textEditTitleOfCourtesy.EditValue = contact.TitleOfCourtesy;
            this.TitleOfCourtesy = contact.TitleOfCourtesy;

            //  if (contact.FirstName != null)

            this.textEditFirstname.EditValue = contact.FirstName;
            this.FirstName = contact.FirstName;
            //  if (contact.MiddleName != null)

            this.textEditMiddleName.EditValue = contact.MiddleName;
            this.MiddleName = contact.MiddleName;

            //  if (contact.LastName != null)

            this.textEditLastname.EditValue = contact.LastName;
            this.LastName = contact.LastName;

            // if (contact.NameSuffix != null)

            this.textEditSuffix.EditValue = contact.NameSuffix;
            this.NameSuffix = contact.NameSuffix;

            this.textEditNickName.EditValue = contact.NickName;
            this.NickName = contact.NickName;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo(); 

            this.NameDetails.NamePrefix = contact.TitleOfCourtesy;
            this.NameDetails.FirstName = contact.FirstName;
            this.NameDetails.MiddleName = contact.MiddleName;
            this.NameDetails.LastName = contact.LastName;
            this.NameDetails.NameSuffix = contact.NameSuffix;

        }

        public Personnel DisplayAsPerson(Int32 personnelId)
        {
            if (person == null || personnelId == 0)
                person = new Personnel();
            if (personnelId != 0)
                person = person.Load(personnelId);


            // if (person.TitleOfCourtesy != null)

            this.textEditTitleOfCourtesy.EditValue = person.TitleOfCourtesy;
            this.TitleOfCourtesy = person.TitleOfCourtesy;

            //  if (person.FirstName != null)

            this.textEditFirstname.EditValue = person.FirstName;
            this.FirstName = person.FirstName;
            //  if (person.MiddleName != null)

            this.textEditMiddleName.EditValue = person.MiddleName;
            this.MiddleName = person.MiddleName;

            //  if (person.LastName != null)

            this.textEditLastname.EditValue = person.LastName;
            this.LastName = person.LastName;

            // if (person.NameSuffix != null)

            this.textEditSuffix.EditValue = person.NameSuffix;
            this.NameSuffix = person.NameSuffix;

            this.textEditNickName.EditValue = person.NickName;
            this.NickName = person.NickName;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.NamePrefix = person.TitleOfCourtesy;
            this.NameDetails.FirstName = person.FirstName;
            this.NameDetails.MiddleName = person.MiddleName;
            this.NameDetails.LastName = person.LastName;
            this.NameDetails.NameSuffix = person.NameSuffix;
            

            return person;
        }

        Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User BiometricDeviceUser;

        public void DisplayAsBiometricDeviceUser(Int32 BiometricDeviceUsernelId)
        {
            if (BiometricDeviceUser == null || BiometricDeviceUsernelId == 0)
                BiometricDeviceUser = new Types.Generated.XPO.Timekeeping.Timekeeping_User();
            if (BiometricDeviceUsernelId != 0)
                BiometricDeviceUser = Types.Generated.XPO.Timekeeping.Timekeeping_User.GetByUserId(BiometricDeviceUsernelId);


          //  this.textEditTitleOfCourtesy.EditValue = BiometricDeviceUser.TitleOfCourtesy;
            //this.TitleOfCourtesy = BiometricDeviceUser.TitleOfCourtesy;

            //  if (BiometricDeviceUser.FirstName != null)

            this.textEditFirstname.EditValue = BiometricDeviceUser.FirstName;
            this.FirstName = BiometricDeviceUser.FirstName;
            //  if (BiometricDeviceUser.MiddleName != null)

            this.textEditMiddleName.EditValue = BiometricDeviceUser.MiddleName;
            this.MiddleName = BiometricDeviceUser.MiddleName;

            //  if (BiometricDeviceUser.LastName != null)

            this.textEditLastname.EditValue = BiometricDeviceUser.LastName;
            this.LastName = BiometricDeviceUser.LastName;

            // if (BiometricDeviceUser.NameSuffix != null)

            this.textEditSuffix.EditValue = BiometricDeviceUser.NameSuffix;
            this.NameSuffix = BiometricDeviceUser.NameSuffix;

            // this.textEditNickName.EditValue = BiometricDeviceUser.NickName;
            //   this.NickName = BiometricDeviceUser.NickName;

            //  this.NameDetails.NamePrefix = BiometricDeviceUser.TitleOfCourtesy;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.FirstName = BiometricDeviceUser.FirstName;
            this.NameDetails.MiddleName = BiometricDeviceUser.MiddleName;
            this.NameDetails.LastName = BiometricDeviceUser.LastName;
            this.NameDetails.NameSuffix = BiometricDeviceUser.NameSuffix;

        }

        public void DisplayAsCustomer(Int32 customerId)
        {
            if (customer == null || customerId == 0)
                customer = new Customer();
            if (customerId != 0)
                customer = customer.Load(customerId);


            this.textEditTitleOfCourtesy.EditValue = customer.TitleOfCourtesy;
            this.TitleOfCourtesy = customer.TitleOfCourtesy;

            //  if (customer.FirstName != null)

            this.textEditFirstname.EditValue = customer.FirstName;
            this.FirstName = customer.FirstName;
            //  if (customer.MiddleName != null)

            this.textEditMiddleName.EditValue = customer.MiddleName;
            this.MiddleName = customer.MiddleName;

            //  if (customer.LastName != null)

            this.textEditLastname.EditValue = customer.LastName;
            this.LastName = customer.LastName;

            // if (customer.NameSuffix != null)

            this.textEditSuffix.EditValue = customer.NameSuffix;
            this.NameSuffix = customer.NameSuffix;

            this.textEditNickName.EditValue = customer.NickName;
            this.NickName = customer.NickName;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.NamePrefix = customer.TitleOfCourtesy;
            this.NameDetails.FirstName = customer.FirstName;
            this.NameDetails.MiddleName = customer.MiddleName;
            this.NameDetails.LastName = customer.LastName;
            this.NameDetails.NameSuffix = customer.NameSuffix;


        }

        public void DisplayAsProvider(Int32 providerId)
        {
            if (provider == null || providerId == 0)
                provider = new Provider();
            if (providerId != 0)
                provider = provider.Load(providerId);


            this.textEditTitleOfCourtesy.EditValue = provider.TitleOfCourtesy;
            this.TitleOfCourtesy = provider.TitleOfCourtesy;

            //  if (provider.FirstName != null)

            this.textEditFirstname.EditValue = provider.FirstName;
            this.FirstName = provider.FirstName;
            //  if (provider.MiddleName != null)

            this.textEditMiddleName.EditValue = provider.MiddleName;
            this.MiddleName = provider.MiddleName;

            //  if (provider.LastName != null)

            this.textEditLastname.EditValue = provider.LastName;
            this.LastName = provider.LastName;

            // if (provider.NameSuffix != null)

            this.textEditSuffix.EditValue = provider.NameSuffix;
            this.NameSuffix = provider.NameSuffix;

            this.textEditNickName.EditValue = provider.NickName;
            this.NickName = provider.NickName;

            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.NamePrefix = provider.TitleOfCourtesy;
            this.NameDetails.FirstName = provider.FirstName;
            this.NameDetails.MiddleName = provider.MiddleName;
            this.NameDetails.LastName = provider.LastName;
            this.NameDetails.NameSuffix = provider.NameSuffix;


        }

        public void DisplayContact()
        {
            contact = new Contact();

            //if (contact.TitleOfCourtesy != null)

            this.textEditTitleOfCourtesy.EditValue = contact.TitleOfCourtesy;

            //if (contact.FirstName != null)

            this.textEditFirstname.EditValue = contact.FirstName;

            // if (contact.MiddleName != null)

            this.textEditMiddleName.EditValue = contact.MiddleName;

            // if (contact.LastName != null)

            this.textEditLastname.EditValue = contact.LastName;

            // if (contact.NameSuffix != null)

            this.textEditSuffix.EditValue = contact.NameSuffix;

            this.textEditNickName.EditValue = contact.NickName;
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();

            this.NameDetails.NamePrefix = contact.TitleOfCourtesy;
            this.NameDetails.FirstName = contact.FirstName;
            this.NameDetails.MiddleName = contact.MiddleName;
            this.NameDetails.LastName = contact.LastName;
            this.NameDetails.NameSuffix = contact.NameSuffix;

            contact = null;
        }

        #endregion "Methods"

        private void textEditTitleOfCourtesy_Leave(object sender, EventArgs e)
        {
            if (this.textEditTitleOfCourtesy.EditValue != null)
            {
                this.TitleOfCourtesy = this.textEditTitleOfCourtesy.EditValue.ToString();
                if (this.textEditTitleOfCourtesy.EditValue != this.textEditTitleOfCourtesy.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (this.textEditTitleOfCourtesy.EditValue != null)
                    {
                        contact.TitleOfCourtesy = Convert.ToString(this.textEditTitleOfCourtesy.EditValue);

                        RaiseOnTitleOfCourtesyUpdatedEvent();
                    }
                }
            }
        }

        private void textEditFirstname_Leave(object sender, EventArgs e)
        {
            if (this.textEditFirstname.EditValue != null)
            {
                this.FirstName = this.textEditFirstname.EditValue.ToString();
                if (this.textEditFirstname.EditValue != this.textEditFirstname.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (this.textEditFirstname.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.FirstName = Convert.ToString(this.textEditFirstname.EditValue);
                        this.NameDetails.FirstName = Convert.ToString(this.textEditFirstname.EditValue);
                        this.FirstName = this.NameDetails.FirstName;
                        this.RaiseOnFirstnameUpdatedEvent();
                    }
                }
            }

        }

        private void textEditMiddleName_Leave(object sender, EventArgs e)
        {
            if (this.textEditMiddleName.EditValue != null)
            {
                this.MiddleName = this.textEditMiddleName.EditValue.ToString();

                if (this.textEditMiddleName.EditValue != this.textEditMiddleName.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditNickName.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.MiddleName = Convert.ToString(this.textEditMiddleName.EditValue);
                        this.NameDetails.MiddleName = Convert.ToString(this.textEditMiddleName.EditValue);
                        this.MiddleName = this.NameDetails.MiddleName;
                        RaiseOnMiddlenameUpdatedEvent();
                    }
                }
            }

        }

        private void textEditLastname_Leave(object sender, EventArgs e)
        {
            if (this.textEditLastname.EditValue != null)
            {

                this.LastName = this.textEditLastname.EditValue.ToString();

                if (this.textEditLastname.EditValue != this.textEditLastname.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditLastname.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.LastName = Convert.ToString(this.textEditLastname.EditValue);
                        this.NameDetails.LastName = Convert.ToString(this.textEditLastname.EditValue);
                        this.LastName = this.NameDetails.LastName;
                        RaiseOnLastnameUpdatedEvent();
                    }
                }
            }

        }

        private void textEditSuffix_Leave(object sender, EventArgs e)
        {
            if (this.textEditSuffix.EditValue != null)
            {

                this.NameSuffix = this.textEditSuffix.EditValue.ToString();

                if (this.textEditSuffix.EditValue != this.textEditSuffix.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditSuffix.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.NameSuffix = Convert.ToString(this.textEditSuffix.EditValue);
                        this.NameDetails.NameSuffix = Convert.ToString(this.textEditSuffix.EditValue);
                        this.NameSuffix = this.NameDetails.NameSuffix;
                        RaiseOnNameSuffixUpdatedEvent();
                    }
                }
            }

        }

        private void textEditNickName_Leave(object sender, EventArgs e)
        {
            if (this.textEditNickName.EditValue != null)
            {
                if (this.textEditNickName.EditValue != this.textEditNickName.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (this.textEditNickName.EditValue != null)
                    {
                        contact.NickName = Convert.ToString(this.textEditNickName.EditValue);
                        this.NickName = contact.NickName;
                        RaiseOnNicknameUpdatedEvent();
                    }
                }
            }

        }

        private void xctlNameInfo_Load(object sender, EventArgs e)
        {
            if (this.NameDetails == null)
                this.NameDetails = new Enterprise.Types.NameInfo();
                   
        }

        public void RestoreDefaultLayout()
        {

            this.layoutControl.RestoreDefaultLayout();


        }

        public override void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            base.RestoreLayout(name: frmName,IsRestoreFromCommon: IsRestoreFromCommon);

            //ol, HomeFolderEnterprise.Controls.Globals.SettingsFolder, IsRestoreFromCref this.ommon: IsRestoreFromCommon);
        }
        public override void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            base.SaveLayout(name: frmName, IsSaveToCommon: IsSaveToCommon);
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlmon);
        }
        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        private void textEditFirstname_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditFirstname.EditValue != null)
            {
                this.FirstName = this.textEditFirstname.EditValue.ToString();
                if (this.textEditFirstname.EditValue != this.textEditFirstname.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (this.textEditFirstname.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.FirstName = Convert.ToString(this.textEditFirstname.EditValue);
                        this.NameDetails.FirstName = Convert.ToString(this.textEditFirstname.EditValue);
                        this.FirstName = this.NameDetails.FirstName;
                        this.RaiseOnNameUpdatedEvent();
                    }
                }
            }
        }

        private void textEditMiddleName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditMiddleName.EditValue != null)
            {
                this.MiddleName = this.textEditMiddleName.EditValue.ToString();

                if (this.textEditMiddleName.EditValue != this.textEditMiddleName.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditNickName.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.MiddleName = Convert.ToString(this.textEditMiddleName.EditValue);
                        this.NameDetails.MiddleName = Convert.ToString(this.textEditMiddleName.EditValue);
                        this.MiddleName = this.NameDetails.MiddleName;
                        this.RaiseOnNameUpdatedEvent();
                    }
                }
            }
        }

        private void textEditLastname_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditLastname.EditValue != null)
            {

                this.LastName = this.textEditLastname.EditValue.ToString();

                if (this.textEditLastname.EditValue != this.textEditLastname.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditLastname.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.LastName = Convert.ToString(this.textEditLastname.EditValue);
                        this.NameDetails.LastName = Convert.ToString(this.textEditLastname.EditValue);
                        this.LastName = this.NameDetails.LastName;
                        this.RaiseOnNameUpdatedEvent();
                    }
                }
            }
        }

        private void textEditSuffix_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditSuffix.EditValue != null)
            {

                this.NameSuffix = this.textEditSuffix.EditValue.ToString();

                if (this.textEditSuffix.EditValue != this.textEditSuffix.OldEditValue)
                {
                    if (contact == null)
                    {
                        contact = new Contact();
                    }
                    if (textEditSuffix.EditValue != null)
                    {
                        if (this.NameDetails == null)
                            this.NameDetails = new Enterprise.Types.NameInfo();
                        contact.NameSuffix = Convert.ToString(this.textEditSuffix.EditValue);
                        this.NameDetails.NameSuffix = Convert.ToString(this.textEditSuffix.EditValue);
                        this.NameSuffix = this.NameDetails.NameSuffix;
                        RaiseOnNameUpdatedEvent();
                    }
                }
            }
        }
   
    }

}

    








