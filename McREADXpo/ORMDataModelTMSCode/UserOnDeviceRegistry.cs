using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class UserOnDeviceRegistry
    {
        public static UserOnDeviceRegistry GetByUserIdAndDeviceId(int userId, int machineId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            CompositeField1Struct comp = new CompositeField1Struct();
            comp.User_Id = userId; comp.Machine_ID = machineId;
            return session.GetObjectByKey(typeof(UserOnDeviceRegistry), comp) as UserOnDeviceRegistry;
        }

        public static bool RemoveByUserIdAndDeviceId(int userId, int machineId, Session session = null)
        {
            bool retVal = false;

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            CompositeField1Struct comp = new CompositeField1Struct();
            comp.User_Id = userId; comp.Machine_ID = machineId;
            UserOnDeviceRegistry userOnDevice = session.GetObjectByKey(typeof(UserOnDeviceRegistry), comp) as UserOnDeviceRegistry;
            if (userOnDevice != null)
            {
                userOnDevice.Delete();
                if (userOnDevice.IsDeleted)
                {
                    session.PurgeDeletedObjects();
                    retVal = true;
                }
            }
            return retVal;
        }

        public static XPCollection GetByMachineId(int machineId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return new XPCollection(session, typeof(UserOnDeviceRegistry), CriteriaOperator.Parse("CompositeField1.Machine_ID=" + machineId));

        }

        public static XPCollection GetByUserId(int userId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return new XPCollection(session, typeof(UserOnDeviceRegistry), CriteriaOperator.Parse("CompositeField1.User_Id=" + userId));

        }
        public static XPCollection GetInActiveByUserId(int userId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator op = GroupOperator.Combine(GroupOperatorType.And,
                 new BinaryOperator("CompositeField1.User_Id", userId, BinaryOperatorType.Equal),
               new BinaryOperator("IsActive", false, BinaryOperatorType.Equal));

            return new XPCollection(session, typeof(UserOnDeviceRegistry), op);

        }
        public static XPCollection GetActiveByUserId(int userId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator op = GroupOperator.Combine(GroupOperatorType.And,
                 new BinaryOperator("CompositeField1.User_Id", userId, BinaryOperatorType.Equal),
               new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

            return new XPCollection(session, typeof(UserOnDeviceRegistry), op);

        }

        public static void DeleteUsersFromDevice(int machine_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strSQL = "DELETE FROM UserOnDeviceRegistry WHERE Machine_ID=" + machine_Id;
            session.ExecuteNonQuery(strSQL);
            session.PurgeDeletedObjects();
        }

        public UserOnDeviceRegistry() : base(new Session()) { }
        public UserOnDeviceRegistry(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


    }

}
