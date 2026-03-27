using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class PersonnelType
    {

        public static PersonnelType GetByTypeCode(string PersonnelTypeCode, Session session = null)
        {
            PersonnelType personnelType = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                // PersonnelTypeId = PersonnelTypeId.Trim().PadLeft(2,' ');
                personnelType = session.GetObjectByKey(typeof(PersonnelType), PersonnelTypeCode) as PersonnelType;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return personnelType;
        }

        public static XPCollection<PersonnelType> GetAllPersonnelTypes(Session session = null)
        {
            XPCollection<PersonnelType> personnelTypes = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                personnelTypes = new XPCollection<PersonnelType>(session); //.GetObjectByKey(typeof(PersonnelType), PersonnelTypeId) as PersonnelType;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return personnelTypes;
        }

        public PersonnelType() : base(Session.DefaultSession) { }
        public PersonnelType(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
