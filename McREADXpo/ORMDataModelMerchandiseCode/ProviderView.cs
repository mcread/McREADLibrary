using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.Serialization;
namespace Enterprise.Types.Generated.XPO.Database
{
    [DataContract]
    public partial class ProviderView
    {


        public static ProviderView GetByProviderId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " ProviderId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(ProviderView), session);

            string strSQL = "SELECT " + strFields + " FROM ProviderView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var Provideres = session.GetObjectsFromQuery<ProviderView>(strSQL);

            ProviderView Provider = null;

            if (Provideres.Count == 1)
                foreach (ProviderView ProviderView in Provideres)
                {
                    Provider = ProviderView as ProviderView;
                    break;
                }
            return Provider;
        }

        public ProviderView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
