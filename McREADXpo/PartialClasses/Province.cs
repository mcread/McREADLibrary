using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Province
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Province));
        }
        public Province Load(string id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as Province;
        }

        public static Province AddIfNotExist(string ProvinceName)
        {
            Province Province = new Province();
            XPCollection ProvinceNames = new XPCollection(Province.Session, typeof(Province), CriteriaOperator.Parse("ProvinceName='" + ProvinceName.Trim() + "'"));
            if (ProvinceNames.Count == 0)
            {
                Province.ProvinceName = ProvinceName.Trim();
                Province.Save();
                return Province;

            }
            else
            {
                foreach (Province st in ProvinceNames)
                {
                    return st;
                }

            }
            return null;
        }

        public static Province GetByProvinceId(int id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(Province), id, true) as Province;
        }

        public Province GetByName(string provinceName, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ProvinceName='" + provinceName.ToString() + "'";
            SortingCollection sortCollection = new SortingCollection();
            ICollection provinces;
            Province item = null;
            sortCollection.Add(new SortProperty(" ProvinceName", SortingDirection.Ascending));


           provinces = session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (provinces.Count == 1)
                foreach (Province prov in provinces)
                {
                    item = prov;
                }
            return item;
        }



        public static XPView GetProvinces(Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return new XPView(session, typeof(Province));

        }

        public static XPDataView GetProvincesLookUp(Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            XPDataView xpd = null;
            if (Province.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Province.ProvinceName, Province.ProvinceID FROM Province  ORDER BY Province.ProvinceName");

                xpd = new XPDataView();
                xpd.AddProperty("ProvinceName", typeof(string));
                xpd.AddProperty("ProvinceID", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }   

        public static int GetRowCount(Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rowCount = session.ExecuteScalar("Select Count(*) from Province");
            return Convert.ToInt32(rowCount);
        }
  
    }
}
