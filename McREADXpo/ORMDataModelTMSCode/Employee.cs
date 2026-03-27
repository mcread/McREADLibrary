using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Employee_tk
    {
        
        public static Employee_tk GetByEmployeeId(int employeeId, Session session = null)
        {
            Employee_tk Emp = null;
            if (session == null)
                session = new Session();

            try
            {
                Emp = session.GetObjectByKey(typeof(Employee_tk), employeeId) as Employee_tk;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return Emp;
        }
        
        public static XPCollection GetByOfficeCode(string officeCode, Session session = null)
        {
            try

            {

                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                BinaryOperator filter = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Employee_tk), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) from Employee");
            return Convert.ToInt32(rows);
        }

        public static XPDataView GetEmployeeNamesByOfficeCode(string officeCode, Session session = null)
        {
            XPDataView xpd = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            if (Employee_tk.GetRowCount(session) > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Employee.EmployeeName, Employee.EmployeeId FROM Employee  WHERE (Employee.IsActive = 1 AND OfficeCode='" + officeCode + "') ORDER BY Employee.EmployeeName");

                xpd = new XPDataView();
                xpd.AddProperty("EmployeeName", typeof(string));
                xpd.AddProperty("EmployeeId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static SelectedData GetEnrolledEmployeeByOfficeCode(string officeCode)
        {
            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = "SELECT        dbo.Employee.EmployeeId, dbo.Employee.EmployeeName, dbo.Office.ShortName AS Office, dbo.JobPosition.JobPositionDescription AS Designation, dbo.Employee.JobStatus" +
" FROM            dbo.Employee INNER JOIN " +
                         " dbo.Office ON dbo.Employee.OfficeCode = dbo.Office.OfficeCode INNER JOIN " +
                         " dbo.JobPosition ON dbo.Employee.JobPositionCode = dbo.JobPosition.JobPositionCode INNER JOIN " +
                         " dbo.EnrollData ON dbo.Employee.EmployeeId = dbo.EnrollData.EnrollNumber " +
                         " WHERE(dbo.Employee.OfficeCode ='" + officeCode + "')";
                resultSet = new Session().ExecuteQuery(strSQL);
            }

            return resultSet;

        }

        public new static bool HasDuplicate(string firstName, string lastName, out int? employeeId)
        {
            bool retval = false;
            Employee_tk name = null;
            employeeId = null;
            XPCollection names = new XPCollection(new Session(), typeof(Employee_tk), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {
                retval = true;
                name = names[0] as Employee_tk;
                employeeId = name.EmployeeId;
                name = null;
            }
            names = null;
            return retval;
        }



        //public static Employee GetByEmployeeId(int employeeId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    return session.GetObjectByKey(typeof(Employee), employeeId, true) as Employee;
        //}


        public virtual String Fullname
        {
            get { return LastName + ", " + FirstName; }

        }
        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

            //if (this.TitleOfCourtesy != null)
            //{
            //    if (this.TitleOfCourtesy != "")
            //        _Name = this.TitleOfCourtesy;
            //}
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
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    _Name += ", " + this.Suffix;
            }
            return _Name;

        }
        public String FullNameWithMiddleName()
        {
            String _Name = "";

            //if (this.TitleOfCourtesy != null)
            //{
            //    if (this.TitleOfCourtesy != "")
            //        _Name = this.TitleOfCourtesy;
            //}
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
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    _Name += ", " + this.Suffix;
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
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    _Name += " " + this.Suffix;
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
            if (this.Suffix != null)
            {
                if (this.Suffix != "")
                    _Name += " " + this.Suffix;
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

            XPCollection employee = new XPCollection(new Session(), typeof(Employee_tk), CriteriaOperator.Parse(String.Format("LastName='{0}' and FirstName='{1}'", lastName, firstName)));
            return employee;
        }

        //public static bool HasDuplicate(string firstName, string lastName, out int? employeeId)
        //{
        //    bool retval = false;
        //    Employee name = null;
        //    employeeId = null;
        //    XPCollection names = new XPCollection(new Session(), typeof(Employee), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
        //    if (names.Count > 0)
        //    {
        //        retval = true;
        //        name = names[0] as Employee;
        //        employeeId = name.EmployeeId;
        //        name = null;
        //    }
        //    names = null;
        //    return retval;
        //}


        //public static int GetRowCount()
        //{
        //    var rows = new Session().ExecuteScalar("Select Count(*) from Personnel");
        //    return Convert.ToInt32(rows);
        //}
        //public static int GetRowCount(Session session)
        //{
        //    var rows = session.ExecuteScalar("Select Count(*) from Personnel");
        //    return Convert.ToInt32(rows);
        //}
        //public static XPDataView GetPersonnelLookUpByCompanyId(int CompanyId)
        //{
        //    XPDataView xpd = null;
        //    if (Personnel.GetRowCount() > 0)
        //    {
        //        string strSQL = "SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Personnel.PersonName";
        //        SelectedData resultSet = new Session().ExecuteQuery(strSQL);

        //        xpd = new XPDataView();
        //        xpd.AddProperty("PersonName", typeof(string));
        //        xpd.AddProperty("PersonnelId", typeof(int));
        //        xpd.LoadData(resultSet);
        //    }
        //    return xpd;

        //}
        //public static XPDataView GetPersonnelLookupByCompanyIdAndBranchId(int CompanyId, int BranchId)
        //{
        //    SelectedData resultSet = new Session().ExecuteQuery("SELECT Personnel.PersonName, Personnel.PersonnelId FROM Personnel  WHERE (Personnel.IsActive = 1 AND CompanyId=" + CompanyId + " AND (BranchId=" + BranchId + " OR AccountIsRoaming=1)) ORDER BY Personnel.PersonName");

        //    XPDataView xpd = new XPDataView();
        //    xpd.AddProperty("Personnel Name", typeof(string));
        //    xpd.AddProperty("PersonnelId", typeof(int));
        //    xpd.LoadData(resultSet);

        //    return xpd;
        //}


        public Employee_tk() : base(new Session()) { }
        public Employee_tk(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
