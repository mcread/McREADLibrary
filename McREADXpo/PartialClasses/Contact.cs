using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Contact
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Contact));
        }


        public Contact Load(Int32 contactId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, contactId) as Contact;
        }

        public static Contact GetByContactId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(Contact), id) as Contact;
        }

        // Fields...

        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;
        }
        public String FullNameWithMiddleName()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;
        }
        public String FullNameWithLastNameFirstMiddleInitital()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            return _Name;
        }
        public String FullNameWithLastNameFirstFullMiddle()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            return _Name;
        }

        public static bool HasDuplicate(string firstName, string lastName, Contact contact)
        {
            bool retval = false;
            XPCollection names = new XPCollection(new Session(), typeof(Contact), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {
                Contact thisContact = (Contact)names[0];
                if (contact != null)
                    if (thisContact.ContactId != contact.ContactId)
                        retval = true;
                thisContact = null;
            }
            names = null;
            return retval;
        }


        public static bool HasDuplicate(string firstName, string lastName, out object foundContact, Contact contact = null)
        {
            bool retval = false; object testedContact = null;
            XPCollection names = new XPCollection(new Session(), typeof(Contact), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (contact != null)
                {

                    foreach (Contact item in names)
                    {
                        testedContact = (Contact)item;
                        if (item.ContactId == contact.ContactId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedContact = (Contact)names[0] as Contact;
                    else
                        testedContact = names;
                }
            }
            names = null;
            foundContact = testedContact;
            return retval;
        }



        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from Contact");
            return Convert.ToInt32(rows);
        }
        public static int GetRowCount(Session session)
        {
            var rows = session.ExecuteScalar("Select Count(*) from Contact");
            return Convert.ToInt32(rows);
        }
        public static XPDataView GetContactLookupByCompanyId(int CompanyId, Session session= null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (Contact.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Contact.ContactName, Contact.ContactId FROM Contact  WHERE (Contact.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Contact.ContactName");

                xpd = new XPDataView();
                xpd.AddProperty("ContactName", typeof(string));
                xpd.AddProperty("ContactId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }
        public static XPDataView GetContactLookupByCompanyIdAndBranchId(int CompanyId, int BranchId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (Contact.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Contact.ContactName, Contact.ContactId FROM Contact  WHERE (Contact.IsActive = 1 AND CompanyId=" + CompanyId + " AND (BranchId=" + BranchId + " OR AccountIsRoaming=1)) ORDER BY Contact.ContactName");

                xpd = new XPDataView();
                xpd.AddProperty("ContactName", typeof(string));
                xpd.AddProperty("ContactId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }


        public static XPDataView GetContactLookupByBranchIdAndContactIdList(int branchId, string ContactIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] ContactIds = null;
            if (Contact.GetRowCount() > 0)
            {
                if (ContactIdList != null)
                {
                    ContactIds = ContactIdList.Split(',');
                    if (ContactIds.Length > 1)
                    {


                        strWhere = " ContactId IN (" + ContactIdList.Trim() + ")";
                    }
                    else
                        strWhere = " ContactId LIKE '" + ContactIdList + "%'";
                }
                else
                    strWhere = " ContactClass='G' OR ContactClass='S' OR ContactClass='GS' ";

                var strSQL = "SELECT Contact.ContactName, Contact.ContactId FROM Contact  WHERE (Contact.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Contact.ContactName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("ContactName", typeof(string));
                xpd.AddProperty("ContactId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }
    

        // Fields...
        private int _BranchId;
        private int _CompanyId;
        private bool _IsAgentBroker;

        public bool IsAgentBroker
        {
            get
            {
                return _IsAgentBroker;
            }
            set
            {
                SetPropertyValue("IsAgentBroker", ref _IsAgentBroker, value);
            }
        }


        public int CompanyId
        {
            get
            {
                return _CompanyId;
            }
            set
            {
                SetPropertyValue("CompanyId", ref _CompanyId, value);
            }
        }


        public int BranchId
        {
            get
            {
                return _BranchId;
            }
            set
            {
                SetPropertyValue("BranchId", ref _BranchId, value);
            }
        }

    }
}
