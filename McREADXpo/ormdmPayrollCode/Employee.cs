using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class Employee
    {

        public Employee Load(Int32 Id)
        {
            return this.Session.GetObjectByKey(typeof(Employee), Id) as Employee;
        }

        public static Employee GetByEmployeeId(Int32 Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Employee), Id) as Employee;
        }

        public static Employee GetByLastNameAndFirstName(string lastName, string firstName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection employee = new XPCollection(session, typeof(Employee), CriteriaOperator.Parse("Upper(LastName)='" + lastName.Trim().ToUpper() + "' and Upper(FirstName)='" + firstName.Trim().ToUpper() + "'"));
            if (employee.Count == 1)
                return employee[0] as Employee;
            else
                return null;
        }

        public static Employee GetByEmployeeName(string employeeName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection employee = new XPCollection(session, typeof(Employee), CriteriaOperator.Parse("Upper(Replace(EmployeeName,'.','')) = '" + employeeName.Trim().ToUpper() + "'"));
            if (employee.Count == 1)
                return employee[0] as Employee;
            else
                return null;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from Employee");
            return Convert.ToInt32(rows);
        }

        public static XPDataView GetEmployeeNamesByOfficeCode(string officeCode, Session session = null)
        {
            XPDataView xpd = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            if (Employee.GetRowCount(session) > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Employee.EmployeeName, Employee.Employee_Id FROM Employee  WHERE (Employee.IsActive = 1 AND OfficeCode='" + officeCode + "') ORDER BY Employee.EmployeeName");

                xpd = new XPDataView();
                xpd.AddProperty("EmployeeName", typeof(string));
                xpd.AddProperty("Employee_Id", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public Employee(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
