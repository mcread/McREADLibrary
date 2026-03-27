using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Timekeeping_User
    {
        public static Timekeeping_User GetByUserId(int UserId, Session session = null)
        {
            Timekeeping_User Emp = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                Emp = session.GetObjectByKey(typeof(Timekeeping_User), UserId) as Timekeeping_User;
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
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                BinaryOperator filter = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Timekeeping_User), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static bool IsExistUserId(int UserId, Session session = null)
        {
            Timekeeping_User Emp = null;
            bool retVal = false;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                Emp = session.GetObjectByKey(typeof(Timekeeping_User), UserId) as Timekeeping_User;
                if (Emp != null)
                    retVal = true;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return retVal;
        }

        public static Timekeeping_User GetByUserName(string UserName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                var keys = UserName.Split(' ');

                if (keys.Length > 2)
                {
                    var key = keys[0] + " " + keys[1];
                    keys[0] = key;
                }
                var op1 = new InOperator("FirstName", keys);
                var op2 = new InOperator("LastName", keys);

                // var op3 = new BinaryOperator("FirstName", keys[0], BinaryOperatorType.Equal);
                //XPCollection personnel1 = new XPCollection(session, typeof(Timekeeping_User),op1);
                //XPCollection personnel2 = new XPCollection(session, typeof(Timekeeping_User),op2);
                //XPCollection personnel3 = new XPCollection(session, typeof(Timekeeping_User),op3);

                XPCollection personnel = new XPCollection(session, typeof(Timekeeping_User), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
                if (personnel.Count == 1)
                    return personnel[0] as Timekeeping_User;

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static bool AddIfNotExistUserId(int UserId, Session session = null)
        {
            Timekeeping_User Emp = null;
            bool retVal = false;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                Emp = session.GetObjectByKey(typeof(Timekeeping_User), UserId) as Timekeeping_User;
                if (Emp != null)
                    retVal = true;

                else
                {
                    Emp = new Timekeeping_User(session);
                    Emp.User_Id = UserId;
                    Emp.Save();

                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return retVal;
        }
        public static Timekeeping_User GetByEmployeeId(int employeeId)
        {

            XPCollection personnel = new XPCollection(new Session(), typeof(Timekeeping_User), CriteriaOperator.Parse(String.Format("Employee_Id={0}", employeeId)));
            if (personnel.Count == 1)
                return personnel[0] as Timekeeping_User;
            return null;
        }

        public String Fullname
        {
            get { return LastName + ", " + FirstName; }

        }
        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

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

        public static XPCollection GetByLastNameAndFirstName(string lastName, string firstName)
        {

            XPCollection personnel = new XPCollection(new Session(), typeof(Timekeeping_User), CriteriaOperator.Parse(String.Format("LastName='{0}' and FirstName='{1}'", lastName, firstName)));
            return personnel;
        }

        public static bool HasDuplicate(string firstName, string lastName, out Timekeeping_User user)
        {
            bool retval = false;
            user = null;
            XPCollection names = new XPCollection(new Session(), typeof(Timekeeping_User), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {
                retval = true;
                user = names[0] as Timekeeping_User;
            }
            names = null;
            return retval;
        }

        public static SelectedData GetEnrolledUsersByOfficeCode(string officeCode)
        {
            SelectedData resultSet = null;
            if (Generated.XPO.Timekeeping.EnrollData.GetRowCount() > 0)
            {
                string strSQL = "SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + dbo.[User].MiddleName as UserName, dbo.Office.ShortName AS Office, dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus, dbo.[User].IsActive, dbo.[User].Photo, dbo.[User].DateHired, dbo.[User].DateOut FROM dbo.[User] INNER JOIN  dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId INNER JOIN  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode INNER JOIN  dbo.EnrollData ON dbo.[User].User_Id = dbo.EnrollData.EnrollNumber ";
                if (officeCode.Trim() != "")
                    strSQL += " WHERE(dbo.Office.OfficeCode ='" + officeCode + "')";
                resultSet = new Session().ExecuteQuery(strSQL);
            }

            return resultSet;

        }


        public static XPCollection GetByDeviceDeptId(int deviceDeptId, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


                BinaryOperator filter = new BinaryOperator("DeviceDeptId", deviceDeptId, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Timekeeping_User), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }



        public static XPCollection GetByDepartmentId(int DepartmentId, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


                BinaryOperator filter = new BinaryOperator("DepartmentId", DepartmentId, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Timekeeping_User), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }



        public static XPCollection GetByDivisionId(int DivisionId, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


                BinaryOperator filter = new BinaryOperator("DivisionId", DivisionId, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Timekeeping_User), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }

        public static XPCollection GetBySectionId(int SectionId, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


                BinaryOperator filter = new BinaryOperator("SectionId", SectionId, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Timekeeping_User), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static SelectedData GetUserByMachineId(int machineId)
        {
            SelectedData resultSet = null;
            //string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            //strSQL += " dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus, dbo.[User].IsActive, dbo.[User].Photo, dbo.[User].DateHired, dbo.[User].DateOut ";
            //strSQL += " FROM dbo.[User] INNER JOIN ";
            //strSQL += " dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId INNER JOIN ";
            //strSQL += "  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode ";
            //if (EnrollData.GetRowCount() > 0)
            //{
            // strSQL = "SELECT dbo.EnrollData.EnrollNumber, dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + IsNull(dbo.[User].MiddleName,'') as UserName, dbo.Office.ShortName AS Office, dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus, dbo.[User].IsActive, dbo.[User].Photo, dbo.[User].DateHired, dbo.[User].DateOut FROM dbo.[User] INNER JOIN  dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId INNER JOIN  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode LEFT OUTER JOIN EnrollData ON EnrollData.EnrollNumber = [User].User_Id ";
            string strSQL = " SELECT DISTINCT [User].User_Id, [User].LastName + ', ' + [User].FirstName + ' ' + ISNULL([User].MiddleName, '') AS UserName, Office.ShortName AS Office, ";
            strSQL += " JobPosition.JobPositionDescription AS Designation, [User].JobStatus, UserOnDeviceRegistry.IsActive, [User].Photo, [User].DateHired, [User].DateOut ";
            strSQL += " FROM [User] ";
            strSQL += " INNER JOIN Office ON [User].DeviceDeptId = Office.DeviceDeptId INNER JOIN ";
            strSQL += " JobPosition ON [User].JobPositionCode = JobPosition.JobPositionCode INNER JOIN ";
            strSQL += " UserOnDeviceRegistry ON [User].User_Id = UserOnDeviceRegistry.User_Id ";

            if (machineId != 0)
            {
                strSQL += " WHERE [User].User_Id IN (Select User_Id FROM UserOnDeviceRegistry WHERE Machine_ID=" + machineId + ") AND Machine_ID=" + machineId;
            }

            resultSet = new Session().ExecuteQuery(strSQL);

            // }

            return resultSet;

        }



        public static SelectedData GetUsersByDeviceDeptId(int DeviceDeptId, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].FullName AS UserName, dbo.Office.ShortName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus, dbo.[User].IsActive, dbo.[User].Photo, dbo.[User].DateHired, dbo.[User].DateOut ";
            strSQL += " FROM dbo.[User]";

            if (DeviceDeptId == 0)
                strSQL += " LEFT OUTER JOIN ";
            else
                strSQL += " INNER JOIN ";

            strSQL += " dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId LEFT OUTER JOIN ";
            strSQL += "  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode ";
            //if (EnrollData.GetRowCount() > 0)
            //{
            // strSQL = "SELECT dbo.EnrollData.EnrollNumber, dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + IsNull(dbo.[User].MiddleName,'') as UserName, dbo.Office.ShortName AS Office, dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus, dbo.[User].IsActive, dbo.[User].Photo, dbo.[User].DateHired, dbo.[User].DateOut FROM dbo.[User] INNER JOIN  dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId INNER JOIN  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode LEFT OUTER JOIN EnrollData ON EnrollData.EnrollNumber = [User].User_Id ";
            if (DeviceDeptId != 0)
            {
                strSQL += " WHERE (dbo.Office.DeviceDeptId =" + DeviceDeptId + ") ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }


        public static SelectedData GetUsersByDepartmentId(int DepartmentId, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT User_Id, FullName AS UserName, DepartmentName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " JobPositionDescription AS Designation, JobStatus, IsActive, Photo, DateAdded as DateHired, DateOut ";
            strSQL += " FROM DeviceUsersView";

            if (DepartmentId != 0)
            {
                strSQL += " WHERE ( DepartmentId =" + DepartmentId + ") ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }



        public static SelectedData GetUsersByDivisionId(int DivisionId, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT User_Id, FullName AS UserName, DivisionName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " JobPositionDescription AS Designation, JobStatus, IsActive, Photo, DateAdded as DateHired, DateOut ";
            strSQL += " FROM DeviceUsersView";

            if (DivisionId != 0)
            {
                strSQL += " WHERE ( DivisionId =" + DivisionId + ") ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }


        public static SelectedData GetUsersBySectionId(int SectionId, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT User_Id, FullName AS UserName, SectionName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " JobPositionDescription AS Designation, JobStatus, IsActive, Photo, DateAdded as DateHired, DateOut ";
            strSQL += " FROM DeviceUsersView";

            if (SectionId != 0)
            {
                strSQL += " WHERE ( SectionId =" + SectionId + ") ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }

        public static SelectedData GetUsersByOfficeCode(string OfficeCode, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT User_Id, FullName AS UserName, DepartmentName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " JobPositionDescription AS Designation, JobStatus, IsActive, Photo, DateAdded as DateHired, DateOut ";
            strSQL += " FROM DeviceUsersView";

            if (!string.IsNullOrEmpty(OfficeCode))
            {
                strSQL += " WHERE ( OfficeCode ='" + OfficeCode + "') ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }

        public static SelectedData GetUsersByHostBranchId(int HostBranchId, bool IsFace = false, bool IsCard = false)
        {
            SelectedData resultSet = null;
            string strSQL = " SELECT User_Id, FullName AS UserName, DepartmentName AS Office, ";

            // string strSQL = " SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + ISNULL(dbo.[User].MiddleName, '') AS UserName, dbo.Office.ShortName AS Office, ";
            strSQL += " JobPositionDescription AS Designation, JobStatus, IsActive, Photo, DateAdded as DateHired, DateOut ";
            strSQL += " FROM DeviceUsersView";

            if (HostBranchId != 0)
            {
                strSQL += " WHERE ( HostBranchId =" + HostBranchId + ") ";
                //if (IsFace)
                //    strSQL += " AND EnrollData.BackupNumber=17";
                //else
                //{
                //    if (IsCard)
                //        strSQL += " AND EnrollData.BackupNumber=11";
                //}
            }
            else
            {
                //if (IsFace)
                //    strSQL += " WHERE EnrollData.BackupNumber=17";
                //else
                //{
                //    strSQL += " WHERE EnrollData.BackupNumber=11";
                //}
            }

            resultSet = new Session().ExecuteQuery(strSQL);
            // }

            return resultSet;

        }



        //public static SelectedData GetUsersByDeviceDeptId(int DeviceDeptId)
        //       {
        //           SelectedData resultSet = null;
        //           if (EnrollData.GetRowCount() > 0)
        //           {
        //               string strSQL = "SELECT dbo.[User].User_Id, dbo.[User].LastName + ', ' + dbo.[User].FirstName + ' ' + dbo.[User].MiddleName as UserName, dbo.Office.ShortName AS Office, dbo.JobPosition.JobPositionDescription AS Designation, dbo.[User].JobStatus FROM dbo.[User] INNER JOIN  dbo.Office ON dbo.[User].DeviceDeptId = dbo.Office.DeviceDeptId INNER JOIN  dbo.JobPosition ON dbo.[User].JobPositionCode = dbo.JobPosition.JobPositionCode  " +
        //                        " WHERE (dbo.Office.DeviceDeptId =" + DeviceDeptId +")";
        //               resultSet = new Session().ExecuteQuery(strSQL);
        //           }

        //           return resultSet;

        //       }

        public Timekeeping_User() : base(Session.DefaultSession) { }
        public Timekeeping_User(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
