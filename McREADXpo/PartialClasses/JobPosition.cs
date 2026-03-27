using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class JobPosition
    {

        public static XPDataView GetJobPositionLookup(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (JobPosition.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT JobPosition.JobPositionDescription, JobPosition.JobPositionCode FROM JobPosition  ORDER BY JobPosition.JobPositionDescription");

                xpd = new XPDataView();
                xpd.AddProperty("JobPositionDescription", typeof(string));
                xpd.AddProperty("JobPositionCode", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from JobPosition");
            return Convert.ToInt32(rows);
        }


    }

}
