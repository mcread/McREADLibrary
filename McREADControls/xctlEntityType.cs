using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using DevExpress.Utils.Menu;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraEditors.Popup;
using System.Xml;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using DevExpress.XtraRichEdit.Layout;
using Enterprise.Controls.DerivedClasses;
using Microsoft.Office.Interop.Excel;
using Application = System.Windows.Forms.Application;
using Enterprise.Types;

namespace Enterprise.Controls
{
    public partial class xctlEntityType : DerivedClasses.McControl, IEntityReadOnly
    {
        private Size oldSize;

        #region "event definition"


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCustomerSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCustomerSelectedEventHandler OnCustomerSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCustomerSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCustomerSelectedEvent != null)
                OnCustomerSelectedEvent(this, new EventArgs());
        }


        public delegate void OnContactSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnContactSelectedEventHandler OnContactSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnContactSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnContactSelectedEvent != null)
                OnContactSelectedEvent(this, new EventArgs());
        }
        public delegate void OnPersonnelSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPersonnelSelectedEventHandler OnPersonnelSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPersonnelSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPersonnelSelectedEvent != null)
                OnPersonnelSelectedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnProviderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnProviderSelectedEventHandler OnProviderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnProviderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnProviderSelectedEvent != null)
                OnProviderSelectedEvent(this, new EventArgs());
        }

    public delegate void OnMemberSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnMemberSelectedEventHandler OnMemberSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMemberSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnMemberSelectedEvent != null)
                OnMemberSelectedEvent(this, new EventArgs());
        }    

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnBranchSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnBranchSelectedEventHandler OnBranchSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBranchSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBranchSelectedEvent != null)
                OnBranchSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnClientSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnClientSelectedEventHandler OnClientSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnClientSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnClientSelectedEvent != null)
                OnClientSelectedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSubsidiaryAccountSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSubsidiaryAccountSelectedEventHandler OnSubsidiaryAccountSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSubsidiaryAccountSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSubsidiaryAccountSelectedEvent != null)
                OnSubsidiaryAccountSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDepartmentSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDepartmentSelectedEventHandler OnDepartmentSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDepartmentSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDepartmentSelectedEvent != null)
                OnDepartmentSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDivisionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDivisionSelectedEventHandler OnDivisionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDivisionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDivisionSelectedEvent != null)
                OnDivisionSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSectionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSectionSelectedEventHandler OnSectionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSectionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSectionSelectedEvent != null)
                OnSectionSelectedEvent(this, new EventArgs());
        }


        public delegate void OnEntityTypeChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnEntityTypeChangedEventHandler OnEntityTypeChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnEntityTypeChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnEntityTypeChangedEvent != null)
                OnEntityTypeChangedEvent(this, new EventArgs());
        }


        #endregion

        #region "properties definition"
                
        Session session;
        string voucherHeaderName;
        private int? _ProviderId;
        private int? _PersonnelId;
        private int? _ContactId;
        private int? _CustomerId;
        private int? _MemberId;
        private int? _BranchId;


        public bool IsCustomer
        {
            get;
            set;
        }

        public bool IsContact
        { 
            get;
            set;
        }

        public bool IsPersonnel
        { 
            get;
            set;
        }

        public bool IsProvider        {
            get;
            set;
        }
        public bool IsClient
        {
            get;
            set;
        }

        public bool IsDepartment
        {
            get;
            set;
        }

        public bool IsDivision
        {
            get;
            set;
        }

        public bool IsSection
        {
            get;
            set;
        }





        public bool IsMember
        {
            get;
            set;
        }
        public bool IsBranch
        {
            get;
            set;
        }

        public bool IsSubsidiary
        {
            get;
            set;
        }
        public bool IsDoNotRestoreLayout
        {
            get;
            set;
        }
        public string WhereClause
        {
            set;
            get;
        }
        public bool IsEntitySelected
        {
            get
            {
                if (ProviderId == null && CustomerId == null && PersonnelId == null && ContactId == null && MemberId == null && BranchId == null && SubsidiaryAccountId == null)
                    return false;
                else
                    return true;
            }        
        }
        
        public Session Session
        {
            get { return session; }
            set
            {
                if (value == null)
                    session = new Session();
                else
                    session = value;
            }
        }


        public string VoucherHeaderName
        {
            get { return voucherHeaderName; }
            set
            {
                voucherHeaderName = value;
            }
        }



        public int? ContactId
        {
            get { return _ContactId; }
            set
            {
                _ContactId = value;
                if (Convert.ToInt32(lookUpEditContact.EditValue) != Convert.ToInt32(value))
                    lookUpEditContact.EditValue = value;

            }
        }
        public int? BranchId
        {
            get { return _BranchId; }
            set
            {
                _BranchId = value;
                if (Convert.ToInt32(lookUpEditBranch.EditValue) != Convert.ToInt32(value))
                    lookUpEditBranch.EditValue = value;

            }
        }
        public int? CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
                if (Convert.ToInt32(value) != 0)
                    if (Convert.ToInt32(lookUpEditCustomer.EditValue) != Convert.ToInt32(value))
                        lookUpEditCustomer.EditValue = value;

            }
        }

        public int? PersonnelId
        {
            get { return _PersonnelId; }
            set
            {
                _PersonnelId = value;
                if (Convert.ToInt32(lookUpEditPersonnel.EditValue) != Convert.ToInt32(value))
                    lookUpEditPersonnel.EditValue = value;

            }
        }

        public int? ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
                if (Convert.ToInt32(lookUpEditSupplier.EditValue) != Convert.ToInt32(value))
                    lookUpEditSupplier.EditValue = value;

            }
        }

        public int? MemberId
        {
            get { return _MemberId; }
            set
            {
                _MemberId = value;
                if (lookUpEditMember.EditValue != null)
                    if (lookUpEditMember.EditValue.ToString() == "")
                    { }
                    else
                    if (Convert.ToInt32(lookUpEditMember.EditValue) != Convert.ToInt32(value))
                        lookUpEditMember.EditValue = value;
            }
        }

        int? _SubsidiaryAccountId;

        public int? SubsidiaryAccountId
        {
            get { return _SubsidiaryAccountId; }
            set
            {
                _SubsidiaryAccountId = value;
                if (lookUpEditSubsidiaryAccount.EditValue != null)
                    if (lookUpEditSubsidiaryAccount.EditValue.ToString() == "")
                    { }
                    else
                    if (Convert.ToInt32(lookUpEditSubsidiaryAccount.EditValue) != Convert.ToInt32(value))
                        lookUpEditSubsidiaryAccount.EditValue = value;

            }
        }        

        public int? DepartmentId
            {
            get;
            set;
        }

        public int? DivisionId
            {
            get;
            set;
        }

        public int? SectionId
            {
            get;
            set;
        }

        #endregion

        public xctlEntityType()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
            oldSize = this.Size;

        }

        #region "EditValueChanged"
        private void lookUpEditSupplier_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.ProviderId = Convert.ToInt32(lok.EditValue);
                    Provider provider = null;
                    provider = Provider.GetByProviderId(Convert.ToInt32(this.ProviderId), Session) as Provider;
                    this.GetAddress1(provider.ContactInfoId);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        this.VoucherHeaderName = provider.ProviderName;
                    }
                    RaiseOnProviderSelectedEvent();
                }
        }

        private void lookUpEditCustomer_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (!string.IsNullOrEmpty(lok.EditValue.ToString()))
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    string lokval = lok.EditValue.ToString();
                    if (lok.EditValue != null)
                        if (char.IsDigit(lokval, 0))
                        {
                            this.CustomerId = Convert.ToInt32(lok.EditValue);
                            Customer custo = null;
                            custo = Customer.GetByCustomerId(Convert.ToInt32(this.CustomerId), Session);
                            if (custo != null)
                            {
                                this.GetAddress1(custo.ContactInfoId);

                                this.VoucherHeaderName = lok.Text;

                                if (this.VoucherHeaderName == "")
                                {

                                    this.VoucherHeaderName = custo.CustomerName;
                                    //             
                                }
                                else
                                    if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                                    this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                else
                                    this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                RaiseOnCustomerSelectedEvent();
                            }
                        }
                }

        }

        private void lookUpEditContact_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.ContactId = Convert.ToInt32(lok.EditValue);
                    Contact contact = new Contact();
                    contact = contact.Load(Convert.ToInt32(this.ContactId));
                    this.GetAddress1(contact.ContactInfoId);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {

                        this.VoucherHeaderName = contact.ContactName;
                    }
                    RaiseOnContactSelectedEvent();
                }

        }

        private void lookUpEditPersonnel_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.PersonnelId = Convert.ToInt32(lok.EditValue);
                    Personnel personnel = new Personnel();
                    personnel = personnel.Load(Convert.ToInt32(this.PersonnelId));
                    this.GetAddress1(personnel.ContactInfoId);


                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        this.VoucherHeaderName = personnel.PersonName;
                    }

                    RaiseOnPersonnelSelectedEvent();
                }

        }


        private void lookUpEditMember_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.MemberId = Convert.ToInt32(lok.EditValue);
                    Member member = Member.GetByMemberId(Convert.ToInt32(this.MemberId));
                    this.GetAddress1(member.ContactInfoId);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {
                        this.VoucherHeaderName = member.MemberName;
                    }
                    RaiseOnMemberSelectedEvent();
                }
        }

        private void lookUpEditSubsidiaryAccount_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    this.SubsidiaryAccountId = Convert.ToInt32(lok.EditValue);
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(this.SubsidiaryAccountId));
                    this.GetAddress1(SubsidiaryAccount.ContactInfoId);
                    this.VoucherHeaderName = lok.Text;
                    if (this.VoucherHeaderName == "")
                    {

                        this.VoucherHeaderName = SubsidiaryAccount.AccountName;
                    }
                    RaiseOnSubsidiaryAccountSelectedEvent();
                }
        }
        private void lookUpEditBranch_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            BranchId = Convert.ToInt32(sndr.EditValue);
            var branch = Branch.GetByBranchId(Convert.ToInt32(BranchId)) as Branch;
            if (branch != null)
            {
                this.GetAddress1(branch.ContactInfoId);
                this.VoucherHeaderName = branch.BranchName.Trim();
                branch = null;
                RaiseOnBranchSelectedEvent();
            }
        }

        private void textEditName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditName.EditValue != null)
            {
                this.VoucherHeaderName = this.textEditName.EditValue.ToString();

            }
        }


        private void mcSearchLookUpEditDepartment_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok.EditValue != null)
                if (!string.IsNullOrEmpty(lok.EditValue.ToString()))
                    if (Convert.ToInt32(lok.EditValue) > 0)
                    {
                        string lokval = lok.EditValue.ToString();
                        if (lok.EditValue != null)
                            if (char.IsDigit(lokval, 0))
                            {
                                this.DepartmentId = Convert.ToInt32(lok.EditValue);
                                Department departrment = null;
                                departrment = Department.GetByDepartmentId(Convert.ToInt32(this.DepartmentId), Session);
                                if (departrment != null)
                                {
                                    this.GetAddress1(departrment.ContactInfoId);

                                    this.VoucherHeaderName = lok.Text;

                                    if (this.VoucherHeaderName == "")
                                    {

                                        this.VoucherHeaderName = departrment.DepartmentName;
                                        //             
                                    }
                                    else
                                        if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                    else
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                    RaiseOnDepartmentSelectedEvent();
                                }
                            }
                    }

        }

        private void mcSearchLookUpEditDivision_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok.EditValue != null)
                if (!string.IsNullOrEmpty(lok.EditValue.ToString()))
                    if (Convert.ToInt32(lok.EditValue) > 0)
                    {
                        string lokval = lok.EditValue.ToString();
                        if (lok.EditValue != null)
                            if (char.IsDigit(lokval, 0))
                            {
                                this.DivisionId = Convert.ToInt32(lok.EditValue);
                                Division division = null;
                                division = Division.GetByDivisionId(Convert.ToInt32(this.DivisionId), Session);
                                if (division != null)
                                {
                                    this.GetAddress1(division.ContactInfoId);

                                    this.VoucherHeaderName = lok.Text;

                                    if (this.VoucherHeaderName == "")
                                    {

                                        this.VoucherHeaderName = division.DivisionName;
                                        //             
                                    }
                                    else
                                        if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                    else
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                    RaiseOnDivisionSelectedEvent();
                                }
                            }
                    }
        }

        private void mcSearchLookUpEditSection_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok.EditValue != null)
                if (!string.IsNullOrEmpty(lok.EditValue.ToString()))
                    if (Convert.ToInt32(lok.EditValue) > 0)
                    {
                        string lokval = lok.EditValue.ToString();
                        if (lok.EditValue != null)
                            if (char.IsDigit(lokval, 0))
                            {
                                this.SectionId = Convert.ToInt32(lok.EditValue);
                                Section section = null;
                                section = Section.GetBySectionId(Convert.ToInt32(this.SectionId), Session);
                                if (section != null)
                                {
                                    this.GetAddress1(section.ContactInfoId);

                                    this.VoucherHeaderName = lok.Text;

                                    if (this.VoucherHeaderName == "")
                                    {

                                        this.VoucherHeaderName = section.SectionName;
                                        //             
                                    }
                                    else
                                        if (this.VoucherHeaderName.ToString().ToLower().Contains("walk-in"))
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                    else
                                        this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                                    RaiseOnSectionSelectedEvent();
                                }
                            }
                    }
        }



        #endregion

        #region "double_Clicked"
        private void lookUpEditProvider_DoubleClick(object sender, EventArgs e)
        {
            xfrmProvider xfrm = new xfrmProvider();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Provider != null)
                {
                    Enterprise.Controls.Globals.ProviderLookUpRefresh();
                    this.lookUpEditSupplier.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
                    //this.xpDataViewProviders1.LoadData();
                    //this.lookUpEditProvider.Properties.DataSource = this.xpDataViewProviders1;
                    this.lookUpEditSupplier.EditValue = Convert.ToInt32(xfrm.Provider.ProviderId);
                    this.lookUpEditSupplier.Refresh();
                }
            }
        }

        private void lookUpEditCustomer_DoubleClick(object sender, EventArgs e)
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Customer != null)
                {
                    Enterprise.Controls.Globals.CustomerLookUpRefresh();
                    this.lookUpEditCustomer.Properties.DataSource = Enterprise.Controls.Globals.CustomerLookUp;
                    //this.xpDataViewCustomer1.LoadData();
                    //this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
                    this.lookUpEditCustomer.EditValue = xfrm.Customer.CustomerId;
                    this.lookUpEditCustomer.Refresh();
                }
            }
        }

        private void lookUpEditContact_DoubleClick(object sender, EventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmContact xfrm = new UI.Dialogs.xfrmContact();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Contact != null)
                {
                    Enterprise.Controls.Globals.ContactLookUpRefresh();
                    this.lookUpEditContact.Properties.DataSource = Enterprise.Controls.Globals.ContactLookUp;
                    //this.xpDataViewContact1.LoadData();
                    //this.lookUpEditContact.Properties.DataSource = this.xpDataViewContact1;
                    this.lookUpEditContact.EditValue = xfrm.Contact.ContactId;
                    this.lookUpEditContact.Refresh();
                }
            }
        }

        private void lookUpEditPersonnel_DoubleClick(object sender, EventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmPerson xfrm = new UI.Dialogs.xfrmPerson();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Person != null)
                {
                    Enterprise.Controls.Globals.PersonnelLookUpRefresh();

                    this.lookUpEditPersonnel.Properties.DataSource = Enterprise.Controls.Globals.PersonnelLookUp;
                    //this.xpDataViewPersonnel1.LoadData();
                    //this.lookUpEditPersonnel.Properties.DataSource = this.xpDataViewPersonnel1;
                    this.lookUpEditPersonnel.EditValue = xfrm.Person.PersonnelId;
                    this.lookUpEditPersonnel.Refresh();
                }
            }
        }


        private void lookUpEditMember_DoubleClick(object sender, EventArgs e)
        {
            xfrmMember xfrm = new xfrmMember();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Member != null)
                {
                    Enterprise.Controls.Globals.MemberLookUpRefresh();
                    this.lookUpEditMember.Properties.DataSource = Enterprise.Controls.Globals.MemberLookUp;
                    //this.xpDataViewMembers1.LoadData();
                    //this.lookUpEditMember.Properties.DataSource = this.xpDataViewMembers1;
                    this.lookUpEditMember.EditValue = Convert.ToInt32(xfrm.Member.MemberId);
                    this.lookUpEditMember.Refresh();
                }
            }
        }


        #endregion

        #region "Popup/CloseUp"


        private void lookUpEditProvider_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
                searchLookUp.SaveGridLayout(this.Name);
            }
            //lookUpEditSupplier.SaveGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.searchLookUpEditProviderView.Name, view);
        }

        private void lookUpEditProvider_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.searchLookUpEditProviderView.Name, view);
        }


       private void lookUpEditCustomer_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
             SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);

            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //     McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridViewCustomer.Name, view);
           // lookUpEditCustomer.SaveGridLayout(this.Name);
        }

        private void lookUpEditCustomer_Popup(object sender, EventArgs e)
        {
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridViewCustomer.Name, view);
            lookUpEditCustomer.RestoreGridLayout(this.Name);
        }
        private void lookUpEditPersonnel_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditPersonnel.SaveGridLayout(this.Name);
        }

        private void lookUpEditPersonnel_Popup(object sender, EventArgs e)
        {
            lookUpEditPersonnel.RestoreGridLayout(this.Name);
        }

        private void lookUpEditContact_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

            lookUpEditContact.SaveGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridViewContact.Name, view);

        }

        private void lookUpEditContact_Popup(object sender, EventArgs e)
        {
            lookUpEditContact.RestoreGridLayout(this.Name);
            //GridView view = (sender as SearchLookUpEdit).Properties.View;
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridViewContact.Name, view);
        }


        private void lookUpEditMember_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditMember.SaveGridLayout(this.Name);
        }

        private void lookUpEditMember_Popup(object sender, EventArgs e)
        {
            lookUpEditMember.RestoreGridLayout(this.Name);

        }

        private void lookUpEditBranch_Popup(object sender, EventArgs e)
        {
            lookUpEditBranch.RestoreGridLayout(this.Name);

        }

        private void lookUpEditBranch_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditBranch.SaveGridLayout(this.Name);

        }


        private void lookUpEditSubsidiaryAccount_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            lookUpEditSubsidiaryAccount.SaveGridLayout(this.Name);
        }

        private void lookUpEditSubsidiaryAccount_Popup(object sender, EventArgs e)
        {
            lookUpEditSubsidiaryAccount.RestoreGridLayout(this.Name);

        }

        #endregion


        #region "Control Methods"
        public void SetDefaultNameClass(string classname)
        {
            IsDoNotRestoreLayout = true;
            this.radioGroupNameType.EditValue = classname;
            SetNameClass();
        }

        private void SetNameClass()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                IsCustomer = false;
                IsContact = false;
                IsPersonnel = false;
                IsProvider = false;
                IsClient = false;
                IsMember = false;
                IsBranch = false;
                IsSubsidiary = false;
                IsDepartment = false;
                IsDivision = false;
                IsSection = false;

                if (radioGroupNameType.EditValue != null)
                    switch (radioGroupNameType.EditValue.ToString().ToLower())
                    {
                        case "supplier":
                            this.layoutControlItemSupplier.RestoreFromCustomization();
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            Enterprise.Controls.Globals.ProviderClass = "GS";
                            this.lookUpEditSupplier.Properties.DataSource = Globals.ProviderLookUp;
                            IsProvider = true;
                            break;
                        case "provider":
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemSupplier.RestoreFromCustomization();
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            Enterprise.Controls.Globals.ProviderClass = "GS";
                            this.lookUpEditSupplier.Properties.DataSource = Globals.ProviderLookUp;
                            IsProvider = true;
                            break;

                        case "customer":
                            this.layoutControlItemCustomer.RestoreFromCustomization();
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            this.lookUpEditCustomer.Properties.DataSource = Globals.CustomerLookUp;
                            if (Globals.CompanyAccountSetup != null)
                                if (Globals.CompanyAccountSetup.DefaultCustomerId != null)
                                    this.lookUpEditCustomer.EditValue = Convert.ToInt32(Globals.CompanyAccountSetup.DefaultCustomerId);
                            IsCustomer = true;
                            break;
                        case "personnel":
                            this.layoutControlItemPersonnel.RestoreFromCustomization();
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            this.lookUpEditPersonnel.Properties.DataSource = Globals.PersonnelLookUp;
                            IsPersonnel = true;
                            break;
                        case "contact":
                            this.layoutControlItemContact.RestoreFromCustomization();
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            this.lookUpEditContact.Properties.DataSource = Globals.ContactLookUp;
                            IsContact = true;
                            break;
                        case "member":
                            this.layoutControlItemMember.RestoreFromCustomization();
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                            this.lookUpEditMember.Properties.DataSource = Globals.MemberLookUp;
                            IsMember = true;
                            break;
                        case "branch":
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemBranch.RestoreFromCustomization();
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            this.lookUpEditBranch.Properties.DataSource = Globals.BranchLookUp;
                            IsBranch = true;
                            break;
                        case "subsidiary":
                            this.layoutControlItemSubsidiary.RestoreFromCustomization();
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            Globals.SubsidiaryLookUp.WhereClause = WhereClause;
                            this.lookUpEditSubsidiaryAccount.Properties.DataSource = Globals.SubsidiaryLookUp;
                            IsSubsidiary = true;
                            break;
                        case "client":
                            this.layoutControlItemClient.RestoreFromCustomization();
                            this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                            this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                            this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                            Globals.SubsidiaryLookUp.WhereClause = WhereClause;
                            this.lookUpEditSubsidiaryAccount.Properties.DataSource = Globals.ClientLookUp;
                            IsSubsidiary = true;
                            break;
                    }
            }
        }

        public void RefreshSubsidiaryLookup()
        {
            Globals.SubsidiaryLookUp.LoadData();
        }

        public void ClearEntries()
        {
            this.lookUpEditContact.EditValue = null;
            this.lookUpEditBranch.EditValue = null;
            this.lookUpEditCustomer.EditValue = null;
            this.lookUpEditCustomer.Text = null;
            this.lookUpEditPersonnel.EditValue = null;
            this.lookUpEditSupplier.EditValue = null;
            this.lookUpEditMember.EditValue = null;
            this.lookUpEditSubsidiaryAccount.EditValue = null;
            this.textEditAddress.EditValue = null;
            this.lookUpEditClient.EditValue = null;
            this.textEditName.EditValue = null;
           

            this.ContactId = null;
            this.CustomerId = null;
            this.PersonnelId = null;
            this.ProviderId = null;
            this.MemberId = null;
            this.BranchId = null;
            this.ClientId = null;
            this.SubsidiaryAccountId = null;
            this.CustomerName = null;
        }

        private void radioGroupNameType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                if (this.layoutControlItemNameType.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                {
                    SetNameClass();
                }
            }
        }
        private void radioGroupNameType_EditValueChanged(object sender, EventArgs e)
        {

            if (this.radioGroupNameType.EditValue == null)
                return;

            this.lookUpEditContact.Enabled = false;
            this.lookUpEditBranch.Enabled = false;
            this.lookUpEditCustomer.Enabled = false;
            this.lookUpEditPersonnel.Enabled = false;
            this.lookUpEditSupplier.Enabled = false;
            this.lookUpEditMember.Enabled = false;
            this.lookUpEditSubsidiaryAccount.Enabled = false;
            this.lookUpEditClient.Enabled = false;
            this.mcSearchLookUpEditDepartment.Enabled = false;
            this.mcSearchLookUpEditDivision.Enabled = false;
            this.mcSearchLookUpEditSection.Enabled = false;


            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "contact")
            {
                this.lookUpEditContact.Enabled = true;
                this.CustomerId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.MemberId = null;
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;
            }

            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "customer")
            {
                this.lookUpEditCustomer.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.MemberId = null;
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "personnel")
            {
                this.lookUpEditPersonnel.Enabled = true;
                //this.PersonnelId =null;
                this.ContactId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.MemberId = null;
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "supplier")
            {
                this.lookUpEditSupplier.Enabled = true;
                //this.ProviderId = null;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.MemberId = null;
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "member")
            {
                this.lookUpEditMember.Enabled = true;

                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.BranchId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "branch")
            {
                this.lookUpEditBranch.Enabled = true;
                //this.BranchId = null;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.MemberId = null;
                this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "subsidiary")
            {
                this.lookUpEditSubsidiaryAccount.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.BranchId = null;
                this.MemberId = null;
                //this.SubsidiaryAccountId = null;
                this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "client")
            {
                this.lookUpEditClient.Enabled = true;
                this.ContactId = null;
                this.PersonnelId = null;
                this.CustomerId = null;
                this.ProviderId = null;
                this.BranchId = null;
                this.MemberId = null;
                this.SubsidiaryAccountId = null;
                //this.ClientId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }

            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "section")
            {
                this.mcSearchLookUpEditSection.Enabled = true;

                this.BranchId = null;
                this.ClientId = null;
                this.ContactId = null;
                this.CustomerId = null;
                this.MemberId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.SubsidiaryAccountId = null;
                this.DepartmentId = null;
                this.DivisionId = null;
                //this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "division")
            {
                this.mcSearchLookUpEditDivision.Enabled = true;

                this.BranchId = null;
                this.ClientId = null;
                this.ContactId = null;
                this.CustomerId = null;
                this.MemberId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.SubsidiaryAccountId = null;
                this.DepartmentId = null;
                //this.DivisionId = null;
                this.SectionId = null;

            }
            if (this.radioGroupNameType.EditValue.ToString().ToLower() == "department")
            {
                this.mcSearchLookUpEditDepartment.Enabled = true;

                this.BranchId = null;
                this.ClientId = null;
                this.ContactId = null;
                this.CustomerId = null;
                this.MemberId = null;
                this.PersonnelId = null;
                this.ProviderId = null;
                this.SubsidiaryAccountId = null;
                //this.DepartmentId = null;
                this.DivisionId = null;
                this.SectionId = null;

            }
            RaiseOnEntityTypeChangedEvent();

        }

        private void GetAddress1(int? contactInfoId)
        {
            if (contactInfoId!=null)
            {
                var addressInfo = ContactInfo.GetByContactInfoId(Convert.ToInt32(contactInfoId));
                if (addressInfo != null)
                    this.textEditAddress.EditValue = addressInfo.Address1;
                addressInfo = null;
            }
        }

        private void makeCaptionSmaller(object sender, EventArgs e)
        {
            this.SetFontSmaller();
        }

        private void makeCaptionBigger(object sender, EventArgs e)
        {
            this.SetFontBigger();
        }


        private void changeCaptionFont(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }


        public void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            // RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            //this.RestoreLayoutFromXML(frm.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            var layoutCtrl = this.layoutControl as DevExpress.XtraLayout.LayoutControl;
            if (!IsDoNotRestoreLayout)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm.Name, ref layoutCtrl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frm.Name, ctl: layoutCtrl, IsResetDefaults: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            oldSize = this.Size;

        }
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            //var layoutCtrl = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;
            //if (!IsDoNotRestoreLayout)
            //this.layoutControl.RestoreLayout(frmName + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            //this.layoutControl.RestoreAppearanceLayoutFromXML(frmName + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(frmName + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            oldSize = this.Size;

        }
        public new void  SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            // FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            //var layoutCtrl = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;

            // McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName+this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
           // this.layoutControl.SaveLayout(frmName + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
           // this.layoutControl.SaveAppearanceLayoutToXML(frmName + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            this.layoutControl.SaveLayout(frmName + this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frmName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        public void SaveLayout(XtraForm frm, bool IsSaveToCommon)
        {
          //  FormHelper.SaveChildControlSettings(this);

            var layoutCtrl = this.layoutControl as DevExpress.XtraLayout.LayoutControl;

            McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, layoutCtrl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(frm.Name, layoutCtrl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        public string CustomerName
        {
            get;
            set;
        }
        public int? ClientId { get; set; }      

        public void SetCustomerId(int? customerId)
        {
            if (Convert.ToInt32(customerId) > 0)
            {
                this.lookUpEditCustomer.EditValue = customerId;
                if (CustomerName != null)
                    CustomerName = this.lookUpEditCustomer.Text;
            }
        }

        public void ShowDefinedEntity()
        {
            SetNameClass();
        }

        public void SetContactId(int? ContactId)
        {
            this.lookUpEditContact.EditValue = ContactId;
        }


        public void SetPersonnelId(int? PersonnelId)
        {
            this.lookUpEditPersonnel.EditValue = PersonnelId;
        }

        public void SetClientId(int? ClientId)
        {
            this.lookUpEditPersonnel.EditValue = ClientId;
        }

        public void SetProviderId(int? ProviderId)
        {
            this.lookUpEditSupplier.EditValue = ProviderId;
        }
        public void SetMemberId(int? MemberId)
        {
            this.lookUpEditMember.EditValue = MemberId;
        }
        public void SetBranchId(int? BranchId)
        {
            this.lookUpEditBranch.EditValue = BranchId;
        }

        public void SetSubsidiaryAccountId(int? SubsidiaryAccountId)
        {
            this.lookUpEditSubsidiaryAccount.EditValue = SubsidiaryAccountId;
        }

        public void SetDepartmentId(int? DepartmentId)
        {
            this.mcSearchLookUpEditDepartment.EditValue = DepartmentId;
        }

        public void SetDivisionId(int? DivisionId)
        {
            this.mcSearchLookUpEditDivision.EditValue = DivisionId;
        }
        public void SetSectionId(int? SectionId)
        {
            this.mcSearchLookUpEditSection.EditValue = SectionId;
        }


        public void SetControlBackColor(Color color)
        {
            this.BackColor = color;
        }

        #endregion

        private void xctlEntityType_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {

                if (Globals.IsUseMember)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("member", "Member"));
                }
                if (Globals.IsUseBranch)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("branch", "Branch"));
                }
                if (Globals.IsUseSubsidiary)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("subsidiary", "Subsidiary"));
                }
                if (Globals.IsUseClient)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("client", "Client"));
                }

                if (Globals.IsUseDepartment)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("department", "Department"));
                }

                if (Globals.IsUseDivision)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("division", "Division"));
                }

                if (Globals.IsUseSection)
                {
                    this.radioGroupNameType.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem("section", "Section"));
                }

                this.layoutControlItemSupplier.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemCustomer.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemPersonnel.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemContact.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemMember.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemBranch.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemSubsidiary.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemClient.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemDepartment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemDivision.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemSection.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            }
        }

        public void EnableNameClass(string nameClass, bool status)
        {
            foreach (var item in this.radioGroupNameType.Properties.Items)
            {
                if (item is DevExpress.XtraEditors.Controls.RadioGroupItem)
                {
                    DevExpress.XtraEditors.Controls.RadioGroupItem itm = item as DevExpress.XtraEditors.Controls.RadioGroupItem;
                    if (itm.Value.ToString().ToLower() == nameClass.ToLower())
                        itm.Enabled = status;
                    
                }
            }

        }

        public void ChangeCaption(string caption)
        {
            this.radioGroupNameType.Text = caption;
            this.radioGroupNameType.Refresh();
        }

        private void layoutControlHeader_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            McLayoutControl source = (McLayoutControl)sender;
            source.McLayoutControl_PopupMenuShowing(sender, e);

            //this.PopupMenuShowing(sender, e);

           // e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Larger", makeCaptionBigger) { BeginGroup = true });
           // e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmaller));
            //e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFont));


        }

        private void searchLookUpEdit1View_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        public void SetClientId(int v)
        {
         this.lookUpEditClient.EditValue = v;
        }

        private void layoutControlItemCustomer_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemSupplier_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemPersonnel_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemContact_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemMember_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemBranch_Showing(object sender, EventArgs e)
        {

        }

        private void layoutControlItemClient_Showing(object sender, EventArgs e)
        {

        }

        private void lookUpEditClient_EditValueChanged(object sender, EventArgs e)
        {

            SearchLookUpEdit sndr = sender as SearchLookUpEdit;
            ClientId = Convert.ToInt32(sndr.EditValue);
            var client = Client.GetByClientId(Convert.ToInt32(ClientId)) as Client;
            if (client != null)
            {
                this.GetAddress1(client.ClientContactInfoId);
                this.VoucherHeaderName = client.ClientName.Trim();
                client = null;
                RaiseOnClientSelectedEvent();
            }
        }

        private void layoutControl_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            if (e.Menu != null)
                if (ParentFormName != null)
                {
                    e.Menu.Items.Add(new DXMenuItem("Save Layout", SaveLayout));
                    e.Menu.Items.Add(new DXMenuItem("Restore Layout", RestoreLayout));
                }
        }


        private void RestoreLayout(object sender, EventArgs e)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            //base.RestoreLayout(frmName);
            //this.xctlEntityType1.RestoreLayout(ParentFormName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            this.layoutControl.RestoreLayout(ParentFormName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(ParentFormName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            oldSize = this.Size;
        }

        private void SaveLayout(object sender, EventArgs e)
        {
            if (ParentFormName != null)
            {
                //FormHelper.SaveChildControlSettings(this);
                RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
                //base.SaveLayout(frmName);
               // this.gridView1.FindFilterText = null;
                //this.xctlEntityType1.SaveLayout(ParentFormName + this.Name, IsSaveToCommon: IsSaveToCommon);
                this.layoutControl.SaveLayout(ParentFormName + this.Name, IsSaveToCommon: IsSaveToCommon);
                //  McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name, this.xctlEntityType1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

                McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name, this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.layoutControl.IsResizing)
            {
                if (oldSize.Width != 0 && oldSize.Height != 0)
                {
                    // Calculate the rate of change for width and height
                    float widthRatio = (float)this.Width / oldSize.Width;
                    float heightRatio = (float)this.Height / oldSize.Height;

                    // Determine the overall scaling factor, averaging width and height scaling
                    float scaleFactor = (widthRatio + heightRatio) / 2;

                    // Recursively resize all controls
                    //if (scaleFactor != float.NaN)
                    this.Controls.ResizeControls(widthRatio, heightRatio, scaleFactor);


                    // Resize the parent control (e.g., the form) based on the container control size
                    Control container = this as Control;

                    // Example: Resize the parent control to match the size of the container control
                    if (container != null && container.Parent != null)
                    {
                        // Resize the parent control (e.g., a Panel) based on the scale factor
                        container.Parent.ResizeControl(scaleFactor);
                    }


                    // Update the old size to the current size
                    oldSize = this.Size;
                }

            }
        }
    }
}
