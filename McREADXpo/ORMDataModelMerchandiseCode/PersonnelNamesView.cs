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
    public partial class PersonnelNamesView
    {
        public static ICollection<PersonnelNamesView> GetAll(Session session = null)
        {
            if (session == null)
            { 
                if (XpoDefault.Session == null)
                    session = new Session(); 
                else 
                    session = XpoDefault.Session; 
            }

         
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(PersonnelNamesView), session);

            string strSQL = "SELECT " + strFields + " FROM PersonnelNamesView WHERE IsActive=1 ";

            ICollection<PersonnelNamesView> docs = session.GetObjectsFromQuery<PersonnelNamesView>(strSQL);

            return docs;
        }


        public PersonnelNamesView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
