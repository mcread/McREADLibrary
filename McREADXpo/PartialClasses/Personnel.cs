using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Personnel
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Personnel));
        }

    public static Personnel GetByUsername(string userName,Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("Username",userName, BinaryOperatorType.Equal);

            var xPers = new XPCollection(session, typeof(Personnel), criteria);
            if (xPers.Count == 1)
                return xPers[0] as Personnel;
            else
                return null;
        }


        // Fields...
        private Nullable<int> _EmployeeId;

        public Nullable<int> EmployeeId
        {
            get
            {
                return _EmployeeId;
            }
            set
            {
                SetPropertyValue<Nullable<int>>("EmployeeId", ref _EmployeeId, value);
            }
        }

        public Personnel Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as Personnel;
        }

        public static Personnel GetByPersonnelId(int personnelId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Personnel), personnelId, true) as Personnel;
        }

        public String Fullname
        {
            get { return LastName + ", " + FirstName; }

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
                {
                    if (this.MiddleName == string.Empty)
                    {

                    }
                    else
                        _Name += " " + this.MiddleName.Substring(0, 1) + ".";
                }
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    if (this.NameSuffix == string.Empty)
                    { }
                    else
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
                    if (this.MiddleName == string.Empty) { }
                    else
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
                    if (this.NameSuffix == string.Empty) { }
                    else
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
                    if (this.NameSuffix == string.Empty) { }
                    else
                        _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    if (this.MiddleName == string.Empty) { }
                    else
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
        public static XPCollection GetByLastNameAndFirstName(string lastName, string firstName)
        {

            XPCollection personnel = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse(String.Format("LastName='{0}' and FirstName='{1}'", lastName, firstName)));
            return personnel;
        }
        public static bool HasDuplicate(string firstName, string lastName, out int? personnelId, string middleName=null)
        {
            bool retval = false;
            Personnel name = null;
            personnelId = null;
            XPCollection names = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {                
                retval = true;
                name = names[0] as Personnel;
                personnelId = name.PersonnelId;                
                name = null;
            }
            names = null;
            return retval;
        }


        public static bool HasDuplicate(string firstName, string lastName, out object foundPersonnel, Personnel personnel = null)
        {
            bool retval = false; object testedPersonnel = null;
            XPCollection names = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (personnel != null)
                {

                    foreach (Personnel item in names)
                    {
                        testedPersonnel = (Personnel)item;
                        if (item.PersonnelId == personnel.PersonnelId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedPersonnel = (Personnel)names[0] as Personnel;
                    else
                        testedPersonnel = names;
                }
            }
            names = null;
            foundPersonnel = testedPersonnel;
            return retval;
        }



        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var rows = session.ExecuteScalar("Select Count(*) from Personnel");
            return Convert.ToInt32(rows);
        }
      
        public static XPDataView GetPersonnelLookUpByCompanyId(int CompanyId, int branchId, Personnel loggedPersonnel)
        {
            XPDataView xpd = null;
            if (Personnel.GetRowCount() > 0)
            {
                string strSQL = "";
                if (loggedPersonnel.AccountIsRoaming)
                 strSQL = "SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Personnel.PersonName";
                else
                 strSQL = "SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + " AND BranchId="+branchId + ") ORDER BY Personnel.PersonName";

                SelectedData resultSet = new Session().ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("PersonName", typeof(string));
                xpd.AddProperty("PersonnelId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;

        }
    public static XPDataView GetPersonnelLookUpByCompanyIdAndRoleId(int CompanyId,string roleId)
        {
            XPDataView xpd = null;
            if (Personnel.GetRowCount() > 0)
            {
                string strSQL = "SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + " AND AccessRoleId like '%" + roleId +"%' ) ORDER BY Personnel.PersonName";
                SelectedData resultSet = new Session().ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("PersonName", typeof(string));
                xpd.AddProperty("PersonnelId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;

        }    
        public static XPDataView GetPersonnelLookupByCompanyIdAndBranchId(int CompanyId, int BranchId)
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + " AND (BranchId=" + BranchId + " OR AccountIsRoaming=1)) ORDER BY Personnel.PersonName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("PersonName", typeof(string));
            xpd.AddProperty("PersonnelId", typeof(int));
            xpd.LoadData(resultSet);

            return xpd;
        }
  public static XPDataView GetPersonnelLookupByCompanyIdAndBranchIdAndRoleId(int CompanyId, int BranchId, string roleId)
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + " AND AccessRoleId like '%" + roleId + "%' AND (BranchId=" + BranchId + " OR AccountIsRoaming=1)) ORDER BY Personnel.PersonName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("PersonName", typeof(string));
            xpd.AddProperty("PersonnelId", typeof(int));
            xpd.LoadData(resultSet);

            return xpd;
        }
        public static Enterprise.Types.GeneratedTypes.XPO.UserPermission GetUserPermission(int personnelId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            Enterprise.Types.GeneratedTypes.XPO.UserPermission userPermission = (Enterprise.Types.GeneratedTypes.XPO.UserPermission)session.GetObjectByKey(typeof(Enterprise.Types.GeneratedTypes.XPO.UserPermission), personnelId);
            if (userPermission == null)
            {
                userPermission = new GeneratedTypes.XPO.UserPermission(session);
                userPermission.PersonnelId = personnelId;
                userPermission.Save();
            }

            return userPermission;

        }
        public static XPCollection GetProgramUsers()
        {
            XPCollection personnel = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("Username <> ''"));
            return personnel;
        }
        public bool IsAllowed(string roleId)
        {
            bool isRoleIdExist = false;

            if (roleId != null)
            {
                if (this.AccessRoleId != null)
                    if (this.AccessRoleId != string.Empty)
                    {
                        int[] nums = Array.ConvertAll(this.AccessRoleId.Split(','), int.Parse);
                        int[] num2 = Array.ConvertAll(roleId.Split(','), int.Parse);
                        foreach (int n in nums)
                        {
                            foreach (int m in num2)
                                if (n == m)
                                {
                                    isRoleIdExist = true;
                                    break;
                                }
                        }

                    }
            }
            return isRoleIdExist;
        }


        public static XPDataView GetPersonnelLookupByBranchIdAndPersonnelIdList(int branchId, string PersonnelIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] PersonnelIds = null;
            if (Personnel.GetRowCount() > 0)
            {
                if (PersonnelIdList != null)
                {
                    PersonnelIds = PersonnelIdList.Split(',');
                    if (PersonnelIds.Length > 1)
                    {


                        strWhere = " PersonnelId IN (" + PersonnelIdList.Trim() + ")";
                    }
                    else
                        strWhere = " PersonnelId LIKE '" + PersonnelIdList + "%'";
                }
                else
                    strWhere = " PersonnelClass='G' OR PersonnelClass='S' OR PersonnelClass='GS' ";

                var strSQL = "SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Personnel.PersonName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("PersonName", typeof(string));
                xpd.AddProperty("PersonnelId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }




    }

}