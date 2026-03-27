using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesPerson
    {
        public static SalesPerson GetBySalesPersonId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(SalesPerson), id) as SalesPerson;
        }
        public static SalesPerson GetByPersonnelId(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                return salesPersonList[0] as SalesPerson;
            }
            else
                return null;
        }
   public static SalesPerson GetByContactId(int contactId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ContactId=" + contactId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                return salesPersonList[0] as SalesPerson;
            }
            else
                return null;
        }
        public static SalesPerson GrantSalesPersonRole(int personnelId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) 
                    session = new Session();
               else session = XpoDefault.Session; 
            }
            SalesPerson salesPerson = null;
            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                salesPerson = salesPersonList[0] as SalesPerson;
                salesPerson.IsActive = true;
                salesPerson.GrantRoleDate = DateTime.Now;
                salesPerson.Save();
            }
            else
            {
                salesPerson = new SalesPerson(session);
                salesPerson.PersonnelId = Convert.ToInt32(personnelId);
                salesPerson.IsActive = true;
                salesPerson.GrantRoleDate = DateTime.Now;
                salesPerson.Save();
            }

            return salesPerson;
        }


        public static SalesPerson RevokeSalesPersonRole(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            SalesPerson salesPerson = null;
            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                salesPerson = salesPersonList[0] as SalesPerson;
                salesPerson.IsActive = false;
                salesPerson.RevokeRoleDate = DateTime.Now;
                salesPerson.Save();
            }
            else
            {

            }

            return salesPerson;
        }

       public static SalesPerson GrantSalesPersonRoleToContact(int contactId,  Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            SalesPerson salesPerson = null;
            string criteria = "ContactId=" + contactId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                salesPerson = salesPersonList[0] as SalesPerson;
                salesPerson.IsActive = true;
                salesPerson.GrantRoleDate = DateTime.Now;
                salesPerson.Save();
            }
            else
            {
                salesPerson = new SalesPerson(session);
                salesPerson.ContactId = Convert.ToInt32(contactId);
                salesPerson.IsActive = true;
                salesPerson.GrantRoleDate = DateTime.Now;
                salesPerson.Save();
            }

            return salesPerson;
        }


        public static SalesPerson RevokeSalesPersonRoleFromContact(int contactId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            SalesPerson salesPerson = null;
            string criteria = "ContactId=" + contactId.ToString();
            XPCollection salesPersonList = new XPCollection(session, typeof(SalesPerson), CriteriaOperator.Parse(criteria));
            if (salesPersonList.Count > 0)
            {
                salesPerson = salesPersonList[0] as SalesPerson;
                salesPerson.IsActive = false;
                salesPerson.RevokeRoleDate = DateTime.Now;
                salesPerson.Save();
            }
            else
            {

            }

            return salesPerson;
        }


        public SalesPerson() : base(new Session()) { }
        public SalesPerson(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
