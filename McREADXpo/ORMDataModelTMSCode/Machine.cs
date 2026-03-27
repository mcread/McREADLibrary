using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Machine
    {
        public static XPCollection GetMachines(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return new XPCollection(new Session(), typeof(Machine));
        }
        public static Machine GetByMachineId(int MachineId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Machine), MachineId) as Machine;
        }

        public static Machine GetByDeviceSerialNumber(int DeviceSerialNumber, Session session = null)
        {
            XPCollection enrollEntries = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                BinaryOperator filter = new BinaryOperator("DeviceSerialNumber", DeviceSerialNumber, BinaryOperatorType.Equal);
                enrollEntries = new XPCollection(new Session(), typeof(Machine), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            if (enrollEntries.Count == 1)
                return enrollEntries[0] as Machine;
            else
                return null;
        }


        public static XPCollection GetBySDKType(string SDKtype, Session session = null)
        {
            XPCollection machines = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                BinaryOperator filter = new BinaryOperator("SDK", SDKtype, BinaryOperatorType.Equal);

                machines = new XPCollection(new Session(), typeof(Machine), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return machines;

        }


        public Machine() : base(new Session()) { }
        public Machine(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
