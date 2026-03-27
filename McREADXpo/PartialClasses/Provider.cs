using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Provider
    {

        #region Methods


        public static bool HasDuplicate(string firstName, string lastName, out object foundProvider, Provider   provider = null)
        {
            bool retval = false; object testedProvider = null;
            XPCollection names = new XPCollection(new Session(), typeof(Provider), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (provider != null)
                {

                    foreach (Provider item in names)
                    {
                        testedProvider = (Provider)item;
                        if (item.ProviderId == provider.ProviderId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedProvider = (Provider)names[0] as Provider;
                    else
                        testedProvider = names;
                }
            }
            names = null;
            foundProvider = testedProvider;
            return retval;
        }



        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Provider));
        }


        public Provider Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as Provider;
        }
        public static Provider GetByProviderId(Int32 id)
        {
            return new Session().GetObjectByKey(typeof(Provider), id) as Provider;
        }
        public static Provider GetByProviderId(Int32 id, Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Provider), id) as Provider;
        }
        public static bool HasDuplicate(string firstName, string lastName)
        {
            bool retval = false;
            XPCollection names = new XPCollection(new Session(), typeof(Provider), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
                retval = true;
            names = null;
            return retval;
        }
  public static bool HasDuplicate(string businessName)
        {
            bool retval = false;
            businessName = businessName.Replace("'", " ");
            businessName = businessName.Replace('"', Convert.ToChar(" "));
            XPCollection names = new XPCollection(new Session(), typeof(Provider), CriteriaOperator.Parse("ProviderName='" + businessName + "' "));
            if (names.Count > 0)
                retval = true;
            names = null;
            return retval;
        }
        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) From Provider");
            return Convert.ToInt32(rows);
        }

        public static int GetRowCount(Session session)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var rows = session.ExecuteScalar("Select Count(*) From Provider");
            return Convert.ToInt32(rows);
        }
        public static XPDataView GetProviderLookupByCompanyId(int CompanyId)
        {
            XPDataView xpd = null;
            var rows = Provider.GetRowCount();
            if (rows > 0)
            {
                SelectedData resultSet = new Session().ExecuteQuery("SELECT Provider.ProviderName, Provider.ProviderId FROM Provider  WHERE (Provider.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Provider.ProviderName");

                xpd = new XPDataView();
                xpd.AddProperty("ProviderName", typeof(string));
                xpd.AddProperty("ProviderId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }
        public static XPDataView GetProviderLookupByCompanyIdAndBranchId(int CompanyId, int BranchId)
        {
            XPDataView xpd = null;
            if (Provider.GetRowCount() > 0)
            {
                SelectedData resultSet = new Session().ExecuteQuery("SELECT Provider.ProviderName, Provider.ProviderId FROM Provider  WHERE (Provider.IsActive = 1 AND CompanyId=" + CompanyId + " AND BranchId=" + BranchId + ") ORDER BY Provider.ProviderName");

                xpd = new XPDataView();
                xpd.AddProperty("ProviderName", typeof(string));
                xpd.AddProperty("ProviderId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }


        public static XPDataView GetProviderLookupByBranchIdAndProviderClass(int branchId, string providerClass, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            if (Provider.GetRowCount() > 0)
            {

                //if (providerClass == null)
                //    strWhere = " (ProviderClass='G' OR ProviderClass='S' OR  OR ProviderClass='GS') ";
                if (providerClass ==null)
                    strWhere = " ProviderClass='G' OR ProviderClass='S' OR ProviderClass='GS' ";

                if (providerClass == "S")
                    strWhere = " ProviderClass='S' OR ProviderClass='GS' ";
                  // strWhere = " ProviderClass = 'S'";
                if (providerClass == "G")                 
                 strWhere = " ProviderClass='G' OR ProviderClass='GS' ";

                if (providerClass == "GS")
                    strWhere = " ProviderClass='G' OR ProviderClass='S' OR ProviderClass='GS' ";
               
                var strSQL = "SELECT Provider.ProviderName, Provider.ProviderId FROM Provider  WHERE (Provider.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Provider.ProviderName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("ProviderName", typeof(string));
                xpd.AddProperty("ProviderId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }


        public static XPDataView GetProviderLookupByBranchIdAndProviderIdList(int branchId, string providerIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] providerIds = null;
            if (Provider.GetRowCount() > 0)
            {
                if (providerIdList != null)
                {
                    providerIds = providerIdList.Split(',');
                    if (providerIds.Length > 1)
                    {


                        strWhere = " ProviderId IN (" + providerIdList.Trim() + ")";
                    }
                    else
                        strWhere = " ProviderId LIKE '" + providerIdList + "%'";
                }
                else
                    strWhere = " ProviderClass='G' OR ProviderClass='S' OR ProviderClass='GS' ";

                var strSQL = "SELECT Provider.ProviderName, Provider.ProviderId FROM Provider  WHERE (Provider.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Provider.ProviderName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("ProviderName", typeof(string));
                xpd.AddProperty("ProviderId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }

        public static Provider GetByProviderCode(string ProviderCode, Session session=null)
        {
            if (session == null)
                try
                {
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                    string criteria = "ProviderCode='" + ProviderCode.ToString().Trim() + "'";
                    SortingCollection sortCollection = new SortingCollection();
                    ICollection providers;
                    Provider item = null;
                    sortCollection.Add(new SortProperty(" ProviderCode", SortingDirection.Ascending));


                    providers = new XPCollection(session,typeof(Provider), CriteriaOperator.Parse(criteria));
                    if (providers.Count == 1)
                        foreach (Provider supplier in providers)
                        {
                            item = supplier;
                        }
                    return item;

                }
                catch (Exception ex)
                {
                    
                }
                finally
                {
                    
                }

            return null;
        }


        #endregion

        #region Properties
        // Fields...
        private int _BranchId;
        private int _CompanyId;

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

        #endregion

    }
}
