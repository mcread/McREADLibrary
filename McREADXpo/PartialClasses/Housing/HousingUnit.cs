using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.Generated.XPO.Enterprise.Housing
{

    public partial class HousingUnit
    {
        public static HousingUnit Load(Int32 HousingUnitId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(HousingUnit), HousingUnitId) as HousingUnit;
        }




    }
}
