using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Client
    {

        public Client Load(Int32 clientId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, clientId) as Client;

        }


        public static Client GetByClientId(Int32 ClientId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Client), ClientId) as Client;

        }

        static SelectedData selectedDataClientsByCompanyAndBranchId = null;

        public static XPDataView GetClientLookupByCompanyIdAndBranchId(int CompanyId, int BranchId, bool IsRefresh = false, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            XPDataView xpd = null;
            xpd = new XPDataView();
            xpd.AddProperty("ClientName", typeof(string));
            xpd.AddProperty("ClientId", typeof(int));

            if (Client.GetRowCount() > 0 && (selectedDataClientsByCompanyAndBranchId == null || IsRefresh))
            {
                string strSQL = "SELECT Client.ClientName, Client.ClientId FROM Client  WHERE (Client.ClientName <> '' AND Client.IsActive = 1 AND CompanyId=" + CompanyId + " AND (BranchId=" + BranchId + " OR AccountIsRoaming=1)) ORDER BY Client.ClientName";
                selectedDataClientsByCompanyAndBranchId = session.ExecuteQuery(strSQL);

            }

            xpd.LoadData(selectedDataClientsByCompanyAndBranchId);

            return xpd;
        }


        public static bool HasDuplicate(string firstName, string lastName, out object foundClient, Client Client = null)
        {
            bool retval = false; object testedClient = null;
            XPCollection names = new XPCollection(new Session(), typeof(Client), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (Client != null)
                {

                    foreach (Client item in names)
                    {
                        testedClient = (Client)item;
                        if (item.ClientId == Client.ClientId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedClient = (Client)names[0] as Client;
                    else
                        testedClient = names;
                }
            }
            names = null;
            foundClient = testedClient;
            return retval;
        }




        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from Client");
            return Convert.ToInt32(rows);
        }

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
  
    
    }
}
