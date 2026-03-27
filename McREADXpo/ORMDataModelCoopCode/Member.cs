using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.Generated.XPO.Coop
{

    public partial class Member
    {     

        string fBusinessStyle;
        [Size(100)]
        public string BusinessStyle
        {
            get { return fBusinessStyle; }
            set { SetPropertyValue<string>("BusinessStyle", ref fBusinessStyle, value); }
        }

        string fLastName;
        [Size(25)]
        public string LastName
        {
            get { return fLastName; }
            set { SetPropertyValue<string>("LastName", ref fLastName, value); }
        }
        string fFirstName;
        [Size(25)]
        public string FirstName
        {
            get { return fFirstName; }
            set { SetPropertyValue<string>("FirstName", ref fFirstName, value); }
        }
        string fMiddleName;
        [Size(25)]
        public string MiddleName
        {
            get { return fMiddleName; }
            set { SetPropertyValue<string>("MiddleName", ref fMiddleName, value); }
        }
        string fNameSuffix;
        [Size(10)]
        public string NameSuffix
        {
            get { return fNameSuffix; }
            set { SetPropertyValue<string>("NameSuffix", ref fNameSuffix, value); }
        }
        string fTitleOfCourtesy;
        [Size(10)]
        public string TitleOfCourtesy
        {
            get { return fTitleOfCourtesy; }
            set { SetPropertyValue<string>("TitleOfCourtesy", ref fTitleOfCourtesy, value); }
        }
        public static Member GetByMemberId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(Member), id) as Member;
        }

        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) From Member");
            return Convert.ToInt32(rows);
        }

        public static XPDataView GetMemberLookupByBranchId(int branchId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            if (Member.GetRowCount() > 0)
            {

                //if (MemberClass == null)
                //    strWhere = " (MemberClass='G' OR MemberClass='S' OR  OR MemberClass='GS') ";
                //if (MemberClass ==null)
                //    strWhere = " MemberClass='G' OR MemberClass='S' OR MemberClass='GS' ";

                //if (MemberClass == "S")
                //    strWhere = " MemberClass='S' OR MemberClass='GS' ";
                // strWhere = " MemberClass = 'S'";
                //if (MemberClass == "G")                 
                // strWhere = " MemberClass='G' OR MemberClass='GS' ";

                //if (MemberClass == "GS")
                //    strWhere = " MemberClass='G' OR MemberClass='S' OR MemberClass='GS' ";
                var strSQL = "SELECT Member.MemberName, Member.MemberId, Member.MemberClass FROM Member  WHERE (Member.IsActive = 1  AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Member.MemberName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("MemberName", typeof(string));
                xpd.AddProperty("MemberId", typeof(int));
                xpd.AddProperty("MemberClass", typeof(string));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }


        public static XPDataView GetMemberLookupByBranchIdAndClassId(int branchId, string MemberClass)
        {
            string strWhere = null; ;
            XPDataView xpd = null;
            if (Member.GetRowCount() > 0)
            {

               if (MemberClass == null)
                    strWhere = " MemberClass='C' OR MemberClass='S' OR MemberClass='B' ";

                if (MemberClass == "S")
                    strWhere = " MemberClass='S' OR MemberClass='B' ";

                if (MemberClass == "C")
                    strWhere = " MemberClass='C' OR MemberClass='B' ";

                if (MemberClass == "B")
                    strWhere = " MemberClass='C' OR MemberClass='S' OR MemberClass='B' ";
                var strSQL = "SELECT Member.MemberName, Member.MemberId FROM Member  WHERE (Member.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Member.MemberName";
                SelectedData resultSet = new Session().ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("MemberName", typeof(string));
                xpd.AddProperty("MemberId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }

        public static bool HasDuplicate(string firstName, string lastName)
        {
            bool retval = false;
            XPCollection names = new XPCollection(new Session(), typeof(Member), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
                retval = true;
            names = null;
            return retval;
        }


        public static bool HasDuplicate(string firstName, string lastName, out object foundMember, Member member = null)
        {
            bool retval = false; object testedMember = null;
            XPCollection names = new XPCollection(new Session(), typeof(Member), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (member != null)
                {

                    foreach (Member item in names)
                    {
                        testedMember = (Member)item;
                        if (item.MemberId == member.MemberId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedMember = (Member)names[0] as Member;
                    else
                        testedMember = names;
                }
            }
            names = null;
            foundMember = testedMember;
            return retval;
        }



        public static bool HasDuplicate(string businessName)
        {
            bool retval = false;
            businessName = businessName.Replace("'", " ");
            businessName = businessName.Replace('"', Convert.ToChar(" "));
            XPCollection names = new XPCollection(new Session(), typeof(Member), CriteriaOperator.Parse("MemberName='" + businessName + "' "));
            if (names.Count > 0)
                retval = true;
            names = null;
            return retval;
        }

        public static XPDataView GetMemberLookupByBranchIdAndMemberIdList(int branchId, string MemberIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] MemberIds = null;
            if (Member.GetRowCount() > 0)
            {
                if (MemberIdList != null)
                {
                    MemberIds = MemberIdList.Split(',');
                    if (MemberIds.Length > 1)
                    {


                        strWhere = " MemberId IN (" + MemberIdList.Trim() + ")";
                    }
                    else
                        strWhere = " MemberId LIKE '" + MemberIdList + "%'";
                }
                else
                    strWhere = " MemberClass='G' OR MemberClass='S' OR MemberClass='GS' ";

                var strSQL = "SELECT Member.MemberName, Member.MemberId FROM Member  WHERE (Member.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Member.MemberName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("MemberName", typeof(string));
                xpd.AddProperty("MemberId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }



        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;

        }
        public String FullNameWithMiddleName()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;

        }
        public String FullNameWithLastNameFirstMiddleInitital()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            return _Name;

        }
        public String FullNameWithLastNameFirstFullMiddle()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            return _Name;

        }


        public Member() : base(new Session()) { }
        public Member(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

      
    }

}
