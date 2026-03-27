using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class Division
    {



        public static Division GetByDivisionId(Int32 DivisionId, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Division), DivisionId) as Division;

        }


        public static XPCollection GetAllDivisions(int companyId, int? divisionId=null, bool IsActiveOnly = true, bool VisibleOnly = false, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


              
                    BinaryOperator filter1 = new BinaryOperator("IsActive",IsActiveOnly,  BinaryOperatorType.Equal);
                    var obj = new XPCollection(session, typeof(Division), filter1);
                    return obj;
              

            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }

        public static XPDataView GetDivisionLookupByCompanyId(int CompanyId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (Division.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Division.DivisionName, Division.DivisionId FROM Division  WHERE (Division.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Division.DivisionName");

                xpd = new XPDataView();
                xpd.AddProperty("DivisionName", typeof(string));
                xpd.AddProperty("DivisionId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }


        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from Division");
            return Convert.ToInt32(rows);
        }

    }

}
