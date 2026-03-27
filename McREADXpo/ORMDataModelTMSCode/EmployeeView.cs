using System;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class EmployeeView
    {
        public static XPDataView GetByECode(int eCode, XPDataView xpd, Session session = null)
        {
            EmployeeView Emp = new EmployeeView();
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                string strSQL = "SELECT[Ecode] as EMployee_Id,[LastName],[FirstName],[MiddleName],[Suffix],[OfficeCode],[Office]" +
      ",[PostCode] as JobPositionCode,[PositionTitle],[Status] as JobStatus,[Grade],[Step],[Salary],[Term],[DateHired],[DateOut],[Remarks]" +
      " FROM[dbo].[EmployeeView] WHERE Ecode=" + eCode;
                //System.Collections.Generic.ICollection<EmployeeNames>
                var emps = session.ExecuteQuery(strSQL); //, new OperandValue(eCode));
                if (emps != null)
                    xpd.LoadData(emps);
                else
                    Emp = null;
                return xpd;

                //DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteQuery(strSQL);
                //return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeView)), sprocData);

                //               BinaryOperator filter = new BinaryOperator("Ecode", eCode, BinaryOperatorType.Equal);
                ////SelectedData entries = session.ExecuteQuery( strSQL); 
                //              var entries =  new XPCollection(new Session(), typeof(EmployeeView), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
                //               if (entries.Count == 1)
                //                   return entries[0] as EmployeeView;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static XPDataView GetAllHRISEmployee(XPDataView xpd, Session session = null)
        {
            EmployeeView Emp = new EmployeeView();
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                string strSQL = "SELECT[Ecode] as Employee_Id,[LastName],[FirstName],[MiddleName],[Suffix] as NameSuffix,[OfficeCode],[Office]" +
      ",[PostCode] as JobPositionCode,[PositionTitle] as Designation,[Status] as JobStatus,[Grade],[Step],[Salary],[Term],[DateHired],[DateOut],[Remarks]" +
      " FROM[dbo].[EmployeeView]";
                //System.Collections.Generic.ICollection<EmployeeNames>
                var emps = session.ExecuteQuery(strSQL); //, new OperandValue(eCode));
                if (emps != null)
                    xpd.LoadData(emps);
                else
                    Emp = null;
                return xpd;

                //DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteQuery(strSQL);
                //return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(EmployeeView)), sprocData);

                //               BinaryOperator filter = new BinaryOperator("Ecode", eCode, BinaryOperatorType.Equal);
                ////SelectedData entries = session.ExecuteQuery( strSQL); 
                //              var entries =  new XPCollection(new Session(), typeof(EmployeeView), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
                //               if (entries.Count == 1)
                //                   return entries[0] as EmployeeView;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }




        public static SelectedData GetUsersByOfficeCode(string officeCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = "";
                if (officeCode.Trim() != "")
                {
                    strSQL = "SELECT [Ecode] as User_Id,[LastName] + ', ' + [FirstName] +  ISNULL([Suffix],'') + ' ' " +
                        "+ ISNULL([MiddleName],'') as UserName ,[Office],[PositionTitle],[Status], CAST(  CASE WHEN isnull([DateOut], DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0)) >= DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0) THEN 1 ELSE 0  END AS bit) as IsActive, Photo, DateHired, DateOut FROM [HRISArchive].[dbo].[EmployeeView] " +
          " WHERE (OfficeCode ='" + officeCode + "')";
                }
                else
                    strSQL = "SELECT [Ecode] as User_Id " +
                             ",[LastName] + ', ' + [FirstName] + ISNULL([Suffix],'') + ' ' + ISNULL([MiddleName],'') as UserName " +
                             ",[Office],[PositionTitle],[Status], CAST(  CASE WHEN isnull([DateOut], DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0)) >= DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0) THEN 1 ELSE 0  END AS bit) as IsActive, Photo, DateHired, DateOut FROM  [HRISArchive].[dbo].[EmployeeView] " +
                             " ORDER BY Ecode ";
                resultSet = session.ExecuteQuery(strSQL);
            }

            return resultSet;

        }


        public static SelectedData GetAllUsers(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = "";
                //if (officeCode.Trim() != "")
                //{

                //    strSQL = "SELECT 0 as EnrollNumber, [Ecode] as User_Id,[LastName] + ', ' + [FirstName] +  ISNULL([Suffix],'') + ' ' " +
                //        "+ ISNULL([MiddleName],'') as UserName ,[Office],[PositionTitle],[Status] FROM [HRISArchive].[dbo].[EmployeeView] ";

                //}
                //else
                strSQL = "SELECT [Ecode] as User_Id " +
                         ",[LastName] + ', ' + [FirstName] + ISNULL([Suffix],'') + ' ' + ISNULL([MiddleName],'') as UserName " +
                         ",[Office],[PositionTitle],[Status], CAST(  CASE WHEN isnull([DateOut], DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0)) >= DATEADD(day, DATEDIFF(day, 0, GETDATE()), 0) THEN 1 ELSE 0  END AS bit) as IsActive, Photo, DateHired, DateOut FROM  [HRISArchive].[dbo].[EmployeeView] " +
                         " ORDER BY Ecode ";
                resultSet = session.ExecuteQuery(strSQL);
            }

            return resultSet;

        }




        public EmployeeView() : base(new Session()) { }
        public EmployeeView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
