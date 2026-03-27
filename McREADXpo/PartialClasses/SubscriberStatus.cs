using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class SubscriberStatus
    {
        public SubscriberStatus Load(Int32 statusId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, statusId) as SubscriberStatus;

        }
        public static SelectedData GetStatusItems()
        {
            try
            {
                SelectedData resultSet = new Session().ExecuteQuery("SELECT  Description, StatusId from SubscriberStatus");
                return resultSet;
            }
            catch (Exception err)
            {       
                
                return null;
            }
        }
    }
}
