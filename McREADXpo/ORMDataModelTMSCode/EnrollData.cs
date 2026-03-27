using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class EnrollData
    {
        public static XPCollection GetByEnrollNumber(int enrollNumber,string SDK="SBX", Session session = null)
        {
            XPCollection enrollEntries = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                CriteriaOperator op = GroupOperator.Combine(GroupOperatorType.And,
                    new BinaryOperator("CompoundKey.EnrollNumber", enrollNumber, BinaryOperatorType.Equal),
                  new BinaryOperator("Machine_SDK", SDK, BinaryOperatorType.Equal));

               
                
                enrollEntries = new XPCollection(new Session(), typeof(EnrollData),op);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return enrollEntries;
        }
        public static XPCollection GetByMachineId(int machineId, Session session = null)
        {
            XPCollection enrollEntries = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                BinaryOperator filter = new BinaryOperator("EMachineNumber", machineId, BinaryOperatorType.Equal);

                enrollEntries = new XPCollection(new Session(), typeof(EnrollData), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return enrollEntries;
        }

        public static XPCollection GetAllEnrollData(Session session = null)
        {
            XPCollection enrollEntries = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                //BinaryOperator filter = new BinaryOperator("EMachineNumber", machineId, BinaryOperatorType.Equal);
                enrollEntries = new XPCollection(new Session(), typeof(EnrollData));
                //enrollEntries = new XPCollection(new Session(), typeof(EnrollData), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return enrollEntries;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            if (session.Connection != null)
            {
             //   session.Connection = new SqlConnection();
                session.Connection.Close();
                session.Connection.Open();
            }
            var rows = session.ExecuteScalar("Select Count(*) from EnrollData");
            return Convert.ToInt32(rows);
        }
        public static SelectedData GetEnrollDataViewByMachineID(int machineID)
        {
            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = " SELECT EnrollData.EnrollNumber, dbo.[DeviceUser].User_Id, dbo.[DeviceUser].LastName + ', ' + dbo.[DeviceUser].FirstName  + ISNULL(dbo.[DeviceUser].NameSuffix,'') + ' ' + ISNULL(dbo.[DeviceUser].MiddleName,'') as UserName, dbo.Office.Shortname, dbo.VerificationMode.Description as Mode, dbo.EnrollData.TextData, dbo.EnrollData.EMachineNumber as Source, dbo.EnrollData.Privilege, dbo.EnrollData.BackupNumber" +
" FROM  dbo.Office RIGHT OUTER JOIN " +
                       "  dbo.[DeviceUser] ON dbo.Office.DeviceDeptId = dbo.[DeviceUser].DeviceDeptId RIGHT OUTER JOIN " +
                       "  dbo.VerificationMode INNER JOIN " +
                       "  dbo.EnrollData ON dbo.VerificationMode.BackupNumber = dbo.EnrollData.BackupNumber ON dbo.[DeviceUser].User_Id = dbo.EnrollData.EnrollNumber " +
 " WHERE(dbo.EnrollData.EMachineNumber =" + machineID.ToString() + ")";
                resultSet = new Session().ExecuteQuery(strSQL);
            }

            return resultSet;
        }
      public static SelectedData GetEnrollDataViewByEnrollNumber(int enrollNumber)
        {
            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = " SELECT EnrollData.EnrollNumber, dbo.[DeviceUser].User_Id, dbo.[DeviceUser].LastName + ', ' + dbo.[DeviceUser].FirstName  + ISNULL(dbo.[DeviceUser].NameSuffix,'') + ' ' + ISNULL(dbo.[DeviceUser].MiddleName,'') as UserName, dbo.Office.Shortname, dbo.VerificationMode.Description as Mode, dbo.EnrollData.TextData, dbo.EnrollData.EMachineNumber as Source, dbo.EnrollData.Privilege, dbo.EnrollData.BackupNumber" +
" FROM  dbo.Office RIGHT OUTER JOIN " +
                       "  dbo.[DeviceUser] ON dbo.Office.DeviceDeptId = dbo.[DeviceUser].DeviceDeptId RIGHT OUTER JOIN " +
                       "  dbo.VerificationMode INNER JOIN " +
                       "  dbo.EnrollData ON dbo.VerificationMode.BackupNumber = dbo.EnrollData.BackupNumber ON dbo.[DeviceUser].User_Id = dbo.EnrollData.EnrollNumber " +
 " WHERE(dbo.EnrollData.EnrollNumber =" + enrollNumber.ToString() + ")";
                resultSet = new Session().ExecuteQuery(strSQL);
            }

            return resultSet;
        }
  public static SelectedData GetEnrollDataViewByDeptId(int deptId)
        {
            SelectedData resultSet = null;
            if (EnrollData.GetRowCount() > 0)
            {
                string strSQL = " SELECT EnrollData.EnrollNumber, dbo.[DeviceUser].User_Id, dbo.[DeviceUser].LastName + ', ' + dbo.[DeviceUser].FirstName + ISNULL(dbo.[DeviceUser].NameSuffix,'') + ' ' + ISNULL(dbo.[DeviceUser].MiddleName,'') as UserName, dbo.Office.Shortname, dbo.VerificationMode.Description as Mode, dbo.EnrollData.TextData, dbo.EnrollData.EMachineNumber as Source, dbo.EnrollData.Privilege, dbo.EnrollData.BackupNumber" +
" FROM  dbo.Office RIGHT OUTER JOIN " +
                       "  dbo.[DeviceUser] ON dbo.Office.DeviceDeptId = dbo.[DeviceUser].DeviceDeptId RIGHT OUTER JOIN " +
                       "  dbo.VerificationMode INNER JOIN " +
                       "  dbo.EnrollData ON dbo.VerificationMode.BackupNumber = dbo.EnrollData.BackupNumber ON dbo.[DeviceUser].User_Id = dbo.EnrollData.EnrollNumber " +
 " WHERE(dbo.Office.DeviceDeptId  =" + deptId.ToString() + ")";
                resultSet = new Session().ExecuteQuery(strSQL);
            }

            return resultSet;
        }

        public static bool IsDuplicate(int enrollNumber, int backupNumber, Session session = null)
        {
            bool retVal = false;

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CompoundKeyStruct key1 = new CompoundKeyStruct();
            key1.EnrollNumber = enrollNumber;
            key1.BackupNumber = backupNumber;

            EnrollData enrollData = session.GetObjectByKey(typeof(EnrollData), key1) as EnrollData;

            if (enrollData != null)
                retVal = true;

            return retVal;

        }
        public static EnrollData GetByEnrollNumberAndBackupNumber(int enrollNumber, int backupNumber, Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CompoundKeyStruct key1 = new CompoundKeyStruct();
            key1.EnrollNumber = enrollNumber;
            key1.BackupNumber = backupNumber;

            return session.GetObjectByKey(typeof(EnrollData), key1) as EnrollData;

        }
        public EnrollData() : base(new Session()) { }
        public EnrollData(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
