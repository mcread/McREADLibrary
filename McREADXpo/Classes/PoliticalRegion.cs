using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class PoliticalRegion
    {

        public static PoliticalRegion GetByPoliticalRegionId(int id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(PoliticalRegion), id, true) as PoliticalRegion;
        }

        public static PoliticalRegion AddIfNotExist(string PoliticalRegionName)
        {
            PoliticalRegion PoliticalRegion = new PoliticalRegion();
            XPCollection PoliticalRegionNames = new XPCollection(PoliticalRegion.Session, typeof(PoliticalRegion), CriteriaOperator.Parse("RegionName='" + PoliticalRegionName.Trim() + "'"));
            if (PoliticalRegionNames.Count == 0)
            {
                PoliticalRegion.RegionName = PoliticalRegionName.Trim();
                PoliticalRegion.Save();
                return PoliticalRegion;

            }
            else
            {
                foreach (PoliticalRegion st in PoliticalRegionNames)
                {
                    return st;
                }

            }
            return null;
        }

        public PoliticalRegion GetByName(string PoliticalRegionName, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "RegionName='" + PoliticalRegionName.ToString() + "'";
            SortingCollection sortCollection = new SortingCollection();
            ICollection PoliticalRegions;
            PoliticalRegion item = null;
            sortCollection.Add(new SortProperty(" RegionName", SortingDirection.Ascending));


            PoliticalRegions = session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (PoliticalRegions.Count == 1)
                foreach (PoliticalRegion prov in PoliticalRegions)
                {
                    item = prov;
                }
            return item;
        }



        public static XPView GetPoliticalRegions(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return new XPView(session, typeof(PoliticalRegion));

        }

        public static XPDataView GetPoliticalRegionsLookUp(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            XPDataView xpd = null;
            if (PoliticalRegion.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT PoliticalRegion.RegionName, PoliticalRegion.RegionID FROM PoliticalRegion  ORDER BY PoliticalRegion.RegionName");

                xpd = new XPDataView();
                xpd.AddProperty("RegionName", typeof(string));
                xpd.AddProperty("RegionID", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return (session.ExecuteNonQuery("Select Count(*) from PoliticalRegion"));
        }

        public PoliticalRegion() : base(new Session()) { }
        public PoliticalRegion(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
