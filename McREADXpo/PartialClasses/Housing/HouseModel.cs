using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Enterprise.Housing
{
    public partial class HouseModel
    {

        public static HouseModel Load(Int32 HousingUnitId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(HouseModel), HousingUnitId) as HouseModel;
        }
        public static XPDataView GetHouseModelLookUp()
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT HouseModel.HouseModelName, HouseModel.HouseModelId FROM HouseModel  ORDER BY HouseModel.HouseModelName");

            XPDataView xpd = new XPDataView();
            xpd.AddProperty("HouseModelName", typeof(string));
            xpd.AddProperty("HouseModelId", typeof(int));
            xpd.LoadData(resultSet);

            return xpd;
        }

     
    }
}
