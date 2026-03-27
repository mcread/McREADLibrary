using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class MeterReading
    {
        public MeterReading Load(Int32 statusId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, statusId) as MeterReading;

        }

        public static MeterReading GetByMeterReadingId(Int32 MeterReadingId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(MeterReading), MeterReadingId) as MeterReading;

        }

    }
}
