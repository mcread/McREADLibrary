using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.Timekeeping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types
{
    public static class SerialNumberHelper
    {

        public class CustomSerial : XPObject
        {
            public string ObjectType { get; set; }
            public int LastValue { get; set; }

            public CustomSerial(Session session) : base(session) { }
            public override void AfterConstruction() { base.AfterConstruction(); }

        }

        public static int GenerateNextSerial(UnitOfWork uow, string objectType)
        {
            var serial = uow.FindObject<CustomSerial>(
                CriteriaOperator.Parse("ObjectType = ?", objectType)
            );

            if (serial == null)
            {
                serial = new CustomSerial(uow)
                {
                    ObjectType = objectType,
                    LastValue = 1
                };
            }
            else
            {
                serial.LastValue++;
            }

            serial.Save();
            uow.CommitChanges(); // Commit immediately to avoid race condition
            return serial.LastValue;
        }


        public static T FindByID<T>(string serialProperty, int serialValue, Session session = null) where T : XPObject
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if (string.IsNullOrEmpty(serialProperty))
                throw new ArgumentException("Serial property cannot be null or empty.", nameof(serialProperty));

            return session.FindObject<T>(
                CriteriaOperator.Parse($"{serialProperty} = ?", serialValue)
            );
        }

        //public override void AfterConstruction()
        //{
        //    base.AfterConstruction();
        //    if (!IsLoading)
        //    {
        //        Employee_Id = SerialNumberHelper.GenerateNextSerial(Session as UnitOfWork, "Employee");
        //    }
        //}
    }
}
