
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using DevExpress.XtraEditors;
using DevExpress.Xpo.DB;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlMember : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlMember()
        {
            InitializeComponent();
            

        }

        string whereClause;
        public Member member;
        public ContactInfo memberContactInfo;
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

        public ContactInfo SaveMemberContactInfo()
        {
            this.xctlContactInfo1.contactInfo = new ContactInfo();
            if (member != null)
            {
                this.xctlContactInfo1.contactInfo.MemberId = member.MemberId;
            }
            memberContactInfo = this.xctlContactInfo1.SaveContactInfo();
            return memberContactInfo;

        }

        public Contact SaveContactPerson()
        {
            this.xctlContactInfo2.SaveContactInfo();
            if (this.xctlContactInfo2.contactInfo != null)
                this.xctlNameInfo1.contactInfoId = xctlContactInfo2.contactInfo.ContactInfoId;
            contactPerson = this.xctlNameInfo1.SaveAsContact();
            return contactPerson;
        }



        public Member SaveMember()
        {
            try
            {
                if (this.IsNotEmpty)
                {
                    if (member == null)
                    {
                        member = new Member();
                        member.IsActive = true;
                    }

                    member.MemberName = this.textEditMemberName.Text;
                    if (this.textEditShortname.EditValue != null)
                        member.ShortName = this.textEditShortname.EditValue.ToString();
                    if (this.textEditContactPerson.EditValue != null)
                        member.ContactPerson = this.textEditContactPerson.EditValue.ToString();
                    if (this.textEditContactTitle.EditValue != null)
                        member.ContactTitle = this.textEditContactTitle.Text;
                    if (memberContactInfo != null)
                        member.ContactInfoId = memberContactInfo.ContactInfoId;
                    if (contactPerson != null)

                        member.ContactPersonContactId = contactPerson.ContactId;
                    if (this.radioGroupMemberType.EditValue != null)
                        member.MemberType = Convert.ToChar(this.radioGroupMemberType.EditValue);
                    if (this.radioGroupMemberClass.EditValue != null)
                        member.MemberClass = Convert.ToString(this.radioGroupMemberClass.EditValue);
                    if (this.radioGroupMembershipType.EditValue != null)
                        member.MembershipType = Convert.ToChar(this.radioGroupMembershipType.EditValue);

                    if (this.lookUpEditHomeCoop.EditValue != null)
                        if (this.lookUpEditHomeCoop.EditValue.ToString() != string.Empty)
                            member.HomeMemberId = Convert.ToInt32(this.lookUpEditHomeCoop.EditValue);
                    member.CompanyId = Globals.DefaultCompany.CompanyId;
                    member.BranchId = Globals.DefaultBranch.BranchId;


                    member.Save();
                    this.member = member as Member;
                }
                return member;
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.LogError(err);
                
            }
            return null;

        }

        public void DisplayMember(Int32 memberId)
        {
            if (memberId != 0)
            {
                member = new Member();
                member = Member.GetByMemberId(memberId);
                if (!Convert.IsDBNull(member.ContactInfoId))
                {
                    memberContactInfo = new ContactInfo();
                    memberContactInfo = memberContactInfo.Load(Convert.ToInt32(member.ContactInfoId));
                    this.xctlContactInfo1.DisplayContactInfo(Convert.ToInt32(member.ContactInfoId));
                    if (!this.xctlContactInfo1.IsNotEmpty)
                    {
                        this.layoutControlGroupMemberContactInfo.Expanded = false;
                    }

                }
                else
                    this.xctlContactInfo1.DisplayContactInfo();

                if (!Convert.IsDBNull(member.ContactPersonContactId))
                {
                    contactPerson = new Contact();
                    contactPerson = contactPerson.Load(Convert.ToInt32(member.ContactPersonContactId));
                    if (contactPerson != null)
                    {
                        this.xctlNameInfo1.DisplayAsContact(contactPerson.ContactId);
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
                this.textEditMemberName.Text = member.MemberName;
                if (member.BusinessStyle != null)
                    this.textEditBusinessStyle.EditValue = member.BusinessStyle;
                this.textEditShortname.Text = member.ShortName;
                this.textEditContactPerson.Text = member.ContactPerson;
                this.textEditContactTitle.Text = member.ContactTitle;
                this.radioGroupMemberClass.EditValue = member.MemberClass;
                this.radioGroupMemberType.EditValue = member.MembershipType;
                this.radioGroupMemberType.EditValue = member.MemberType;

                int i = 0;
                foreach (RadioGroupItem item in this.radioGroupMemberClass.Properties.Items)
                {
                    if (member.MemberClass != null)
                    {
                        if (item.Value.ToString().ToLower() == member.MemberClass.ToLower().TrimEnd())
                        {
                            this.radioGroupMemberClass.SelectedIndex = i;
                            this.radioGroupMemberClass.EditValue = item.Value;
                        }
                    }
                    i++;
                }

                i = 0;
                foreach (RadioGroupItem item in this.radioGroupMemberType.Properties.Items)
                {
                    if (member.MemberType != null)
                    {
                        if (item.Value.ToString() == member.MemberType.ToString())
                        {
                            this.radioGroupMemberType.SelectedIndex = i;
                            this.radioGroupMemberType.EditValue = item.Value;
                        }
                    }
                    i++;
                }
                i = 0;
                foreach (RadioGroupItem item in this.radioGroupMembershipType.Properties.Items)
                {
                    if (member.MembershipType != null)
                    {
                        if (item.Value.ToString() == member.MembershipType.ToString())
                        {
                            this.radioGroupMembershipType.SelectedIndex = i;
                            this.radioGroupMembershipType.EditValue = item.Value;
                        }
                    }
                    i++;
                }

                this.lookUpEditHomeCoop.EditValue = member.HomeMemberId;
                this.lookUpEditHomeCoop.Refresh();

            }
        }

        private void textEditMemberName_EditValueChanged(object sender, EventArgs e)
        {
            if (this.textEditMemberName.EditValue != null)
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

        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            this.xctlContactInfo1.RestoreLayout(name);
            this.xctlContactInfo2.RestoreLayout(name);
            this.xctlNameInfo1.RestoreLayout(name);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }

        public void SaveLayout(string name)
        {
            this.xctlContactInfo1.SaveLayout(name);
            this.xctlContactInfo2.SaveLayout(name);
            this.xctlNameInfo1.SaveLayout(name);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void layoutControlGroupMemberContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupContactPersonContactInfo.Expanded)
                layoutControlGroupContactPersonContactInfo.Expanded = false;
        }

        private void layoutControlGroupContactPersonContactInfo_Showing(object sender, EventArgs e)
        {
            if (layoutControlGroupMemberContactInfo.Expanded)
                layoutControlGroupMemberContactInfo.Expanded = false;
        }

        
        public string WhereClause
        {
            get { return whereClause; }
            set
            {
                whereClause = value;
            }
        }
        

        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPrimaryCoop) + " FROM Member ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData coop = new Session().ExecuteQuery(strSQL);
                this.xpDataViewPrimaryCoop.LoadData(coop);

            }
        }

        private void radioGroupMemberClass_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup grp = sender as RadioGroup;
            if (grp.EditValue != null)
                if (grp.EditValue.ToString() == "S")
                {
                    this.lookUpEditHomeCoop.Properties.ReadOnly = false;
                }
                else
                    this.lookUpEditHomeCoop.Properties.ReadOnly = true;
        }

        private void xctlMember_Load(object sender, EventArgs e)
        {
            //this.layoutControlItemHomeCoop.Enabled = false;
            this.lookUpEditHomeCoop.Properties.ReadOnly = true;
            this.WhereClause = " MemberClass='P' ";
            this.LoadRef();

        }

        private void searchLookUpEdit1View_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }
    }
}
