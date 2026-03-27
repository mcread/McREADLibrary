using System;
using System.Collections;
using System.Linq;
using System.Text;
using  DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Job
    {
        public Job Load(Int32 JobId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, JobId) as Job;

        }


        public static Job GetByJobId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Job), id) as Job;
        }

    }
}
