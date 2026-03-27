using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Barangay
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Barangay));
        }
        public Barangay Load(string id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as Barangay;
        }


        public Barangay GetByName(string barangayName, int cityTownId)
        {
            string criteria = "BarangayName='" + barangayName.ToString() + "' and CityTownID=" + cityTownId;
            SortingCollection sortCollection = new SortingCollection();
            ICollection barangays;
            Barangay item = null;
            sortCollection.Add(new SortProperty("BarangayName", SortingDirection.Ascending));


            barangays = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (barangays.Count == 1)
                foreach (Barangay barangay in barangays)
                {
                    item = barangay;
                }
            return item;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rowCount = session.ExecuteScalar("Select Count(*) from Barangay");
            return Convert.ToInt32(rowCount);
        }


        public static XPDataView GetBarangaysByCityId(int cityTownId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            XPDataView xpd = null;
            if (Barangay.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("Select BarangayName, BarangayID, CityTownID from Barangay Where CityTownID=" + Convert.ToInt32(cityTownId) + " Order by BarangayName ");

                xpd = new XPDataView();
                xpd.AddProperty("BarangayName", typeof(string));
                xpd.AddProperty("BarangayID", typeof(int));
                xpd.AddProperty("CityTownID", typeof(int));

                xpd.LoadData(resultSet);
            }
            return xpd;

            // SelectedData resultSet = new Session().ExecuteQuery("Select BarangayName, BarangayID, CityTownID from Barangay Where CityTownID=" + Convert.ToInt32(barangayId) +" Order by BarangayName ");

            //  return resultSet;
        }





    }
}
