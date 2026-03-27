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
    public partial class PersonnelView
    {
        public PersonnelView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


        public static PersonnelView GetByPersonnelId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " PersonnelId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(PersonnelView), session);

            string strSQL = "SELECT " + strFields + " FROM PersonnelView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<PersonnelView>(strSQL);

            PersonnelView doclog = null;

            if (docs.Count == 1)
                foreach (PersonnelView doc in docs)
                {
                    doclog = doc as PersonnelView;
                    break;
                }
            return doclog;
        }

    }

}
