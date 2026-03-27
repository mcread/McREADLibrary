using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IDataSources
    {
        Session SetDefaultSession(Enterprise.Types.GeneratedTypes.XPO.DataSource dataSource);
        System.Collections.ArrayList DataSourceList { get; set; }
        DataSource MainDataSource { get; set; }
        DevExpress.Xpo.Session SessionHRIS { get; set; }
        DevExpress.Xpo.Session SessionATT { get; set; }
        DevExpress.Xpo.Session SessionAMS { get; set; }
        DevExpress.Xpo.Session SessionPMS { get; set; }
        DevExpress.Xpo.Session SessionLocal { get; set; }
        DevExpress.Xpo.Session SessionCloud { get; set; }
        DevExpress.Xpo.Session SessionMain { get; set; }
        DevExpress.Xpo.Session SessionSafeThreading { get; set; }
        DevExpress.Xpo.Session SessionDocs { get; set; }
        DevExpress.Xpo.Session SessionState { get; set; }
    }
}
