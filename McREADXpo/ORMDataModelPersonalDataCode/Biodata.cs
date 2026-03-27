using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.PersonalData
{

    public partial class Biodata
    {
        public static Biodata GetByBiodataId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Biodata), id) as Biodata;
        }
        public Biodata(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
