using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CityTown
    {
        public CityTown Load(string id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as CityTown;
        }

        public static CityTown AddIfNotExist(string CityTownName)
        {
            CityTown CityTown = new CityTown();
            XPCollection CityTownNames = new XPCollection(CityTown.Session, typeof(CityTown), CriteriaOperator.Parse("CityTownName='" + CityTownName.Trim() + "'"));
            if (CityTownNames.Count == 0)
            {
                CityTown.CityTownName = CityTownName.Trim();
                CityTown.ProvinceID = null;
                CityTown.Save();
                return CityTown;

            }
            else
            {
                foreach (CityTown st in CityTownNames)
                {
                    return st;
                }

            }
            return null;
        }

        public CityTown GetByName(string cityTownName,int provinceId)
        {
            string criteria = "CityTownName='" + cityTownName.ToString() + "' and ProvinceID="+ provinceId;
            SortingCollection sortCollection = new SortingCollection();
            ICollection cityTowns;
            CityTown item = null;
            sortCollection.Add(new SortProperty("CityTownName", SortingDirection.Ascending));


            cityTowns = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (cityTowns.Count == 1)
                foreach (CityTown cityTown in cityTowns)
                {
                    item = cityTown;
                }
            return item;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rowCount = session.ExecuteScalar("Select Count(*) from CityTown");
            return Convert.ToInt32(rowCount);
        }

        public static XPDataView GetCityTownsByProvinceId(int provinceId, Session session=null)
        {
            //SelectedData resultSet = new Session().ExecuteQuery("Select CityTownName,CityTownID,ProvinceID,ZipCode,IsTown from CityTown Where ProvinceID=" + Convert.ToInt32(provinceId));
            //   SelectedData resultSet = new Session().ExecuteQuery("Select CityTownName,CityTownID from CityTown Where ProvinceID=" + Convert.ToInt32(provinceId));
            //   return resultSet;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            XPDataView xpd = null;
            if (CityTown.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("Select CityTownName,CityTownID from CityTown Where ProvinceID=" + Convert.ToInt32(provinceId) +" ORDER BY CityTown.CityTownName");

                xpd = new XPDataView();
                xpd.AddProperty("CityTownName", typeof(string));
                xpd.AddProperty("CityTownID", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

    }
}
