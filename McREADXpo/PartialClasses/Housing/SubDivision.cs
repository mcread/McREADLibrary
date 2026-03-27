using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.Generated.XPO.Enterprise.Housing
{
    public partial class SubDivision
    {

        public static SubDivision Load(Int32 subDivisionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(SubDivision), subDivisionId) as SubDivision;
       
        }
        #region Methods
        //public SubDivision Load(string id)
        //{
        //    return new Session().GetObjectByKey(this.ClassInfo, id, true) as SubDivision;
        //}


        public SubDivision GetByName(string SubDivisionName)
        {
            string criteria = "SubDivisionName='" + SubDivisionName.ToString() + "'";
            SortingCollection sortCollection = new SortingCollection();
            ICollection SubDivisions;
            SubDivision item = null;
            sortCollection.Add(new SortProperty(" SubDivisionName", SortingDirection.Ascending));


            SubDivisions = new Session().GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (SubDivisions.Count == 1)
                foreach (SubDivision prov in SubDivisions)
                {
                    item = prov;
                }
            return item;
        }


        public static XPView GetSubDivisions()
        {
            return new XPView(XpoDefault.Session, typeof(SubDivision));

        }

        public static XPDataView GetSubDivisionLookUp()
        {
            XPDataView xpd = null;
            if (SubDivision.GetRowCount() > 0)
            {
                SelectedData resultSet = new Session().ExecuteQuery("SELECT SubDivision.SubDivisionName, SubDivision.SubDivisionId FROM SubDivision  WHERE SubDivision.IsActive = 1 ORDER BY SubDivision.SubDivisionName");

                xpd = new XPDataView();
                xpd.AddProperty("SubDivisionName", typeof(string));
                xpd.AddProperty("SubDivisionId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static XPDataView GetSubDivisionLookupByCompanyId(int CompanyId)
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT SubDivision.SubDivisionName, SubDivision.SubDivisionId FROM SubDivision  WHERE (SubDivision.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY SubDivision.SubDivisionName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("SubDivisionName", typeof(string));
            xpd.AddProperty("SubDivisionId", typeof(int));
            xpd.LoadData(resultSet);

            return xpd;
        }
        public static XPDataView GetSubDivisionLookupByBranchId(int BranchId)
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT SubDivision.SubDivisionName, SubDivision.SubDivisionId FROM SubDivision  WHERE (SubDivision.IsActive = 1 AND BranchId=" + BranchId + ") ORDER BY SubDivision.SubDivisionName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("SubDivisionName", typeof(string));
            xpd.AddProperty("SubDivisionId", typeof(int));
            xpd.LoadData(resultSet);

            return xpd;
        }

        public static int GetRowCount()
        {
            int rowCount = 0;
            rowCount=(int) new Session().ExecuteScalar("Select Count(*) from SubDivision");
            return rowCount;
        }
        public static int GetRowCount(Session session)
        {
            int rowCount = 0;
            rowCount=(int) session.ExecuteScalar("Select Count(*) from SubDivision");
            return rowCount;
        }

        #endregion
    }
}
