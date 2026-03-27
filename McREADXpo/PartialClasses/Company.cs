using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Company
    {
        public Company Load(Int32 CompanyId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CompanyId) as Company;

        }

       public static Company GetByCompanyId(Int32 CompanyId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            return session.GetObjectByKey(typeof(Company), CompanyId) as Company;

        }

        public static Enterprise.Types.GeneratedTypes.XPO.Company GetCompany(Session session = null)
        {
            XPCollection companyList;
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            }
            companyList = new XPCollection(session, typeof(Company),true);
            if (companyList.Count == 0)
                return null;
            else
                return companyList[0] as Company;
        }
        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}
            var rows = session.ExecuteScalar("Select Count(*) from Company");
            return Convert.ToInt32(rows);
        }


    }
}
