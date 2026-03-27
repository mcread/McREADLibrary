using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class District
    {
        public District Load(Int32 districtId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, districtId) as District;

        }
        public static SelectedData GetDistricts()
        {
            try
            {
                SelectedData resultSet = new Session().ExecuteQuery("SELECT DistrictName,DistrictId from District");
                return resultSet;
            }
            catch (Exception err)
            {

                return null;

            }
        }
    
    }
}
