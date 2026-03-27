using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types.Generated.XPO.Timekeeping;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class Department
    {


        public static Department GetByDepartmentId(Int32 DepartmentId, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Department), DepartmentId) as Department;

        }


        public static XPCollection GetAllDepartments(int companyId, bool IsActiveOnly = true,  Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


                //if (IsActiveOnly )
                //{
                    BinaryOperator filter1 = new BinaryOperator("IsActive", IsActiveOnly, BinaryOperatorType.Equal);
                BinaryOperator filter2 = new BinaryOperator("IsActive", IsActiveOnly, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("IsActive", (bool)IsActiveOnly, BinaryOperatorType.Equal), new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal));
                var obj = new XPCollection(session, typeof(Department), filter1);
                    return obj;
                //}
                //else
                //{
                //    CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("IsActive", (bool)IsActiveOnly, BinaryOperatorType.Equal), new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal));

                //    var obj = new XPCollection(session, typeof(Department), filter);
                //    return obj;
                //}

            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static XPDataView GetDepartmentLookupByCompanyId(int CompanyId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (Department.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Department.DepartmentName, Department.DepartmentId FROM Department  WHERE (Department.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Department.DepartmentName");

                xpd = new XPDataView();
                xpd.AddProperty("DepartmentName", typeof(string));
                xpd.AddProperty("DepartmentId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }


        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from Department");
            return Convert.ToInt32(rows);
        }

    }

}
