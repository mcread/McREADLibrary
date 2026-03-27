using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Database
{

    public partial class SalesHeaderView
    {
        public SalesHeaderView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static SalesHeaderView GetBySalesHeaderId(int salesHeaderId,Session session=null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " SalesHeaderId=" + salesHeaderId.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(SalesHeaderView), session);

            string strSQL = "SELECT " + strFields + " FROM SalesHeaderView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<SalesHeaderView>(strSQL);

            SalesHeaderView doclog = null;

            if (docs.Count == 1)
                foreach (SalesHeaderView doc in docs)
                {
                    doclog = doc as SalesHeaderView;
                    break;
                }
            return doclog;
        }
    }

}
