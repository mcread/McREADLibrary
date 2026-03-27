using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class Subscriber
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Subscriber));
        }



        public static Subscriber Load(Int32 contactInfoId)
        {
            return new Session().GetObjectByKey(typeof(Subscriber), contactInfoId) as Subscriber;

        }

        public static SelectedData GetSubscribers(string WhereClause = "")
        {
            try
            {
                if (WhereClause != string.Empty)
                    WhereClause = " WHERE " + WhereClause;
                SelectedData resultSet = new Session().ExecuteQuery("SELECT Customer.CustomerName, Subscriber.SubscriberId, Subscriber.MeterNumber, Subscriber.CustomerId, Subscriber.DateInstalled, SubscriberStatus.Description AS Status, District.DistrictName AS District, Subscriber.DateRegistered, ContactInfo.Address1, SubDivision.SubDivisionName AS SubDivision, Subscriber.Phase, Subscriber.Block, Subscriber.Lot, Subscriber.LastMeterReadId, MeterReading.ReadingDate FROM Subscriber INNER JOIN Customer ON Customer.CustomerId = Subscriber.CustomerId LEFT OUTER JOIN  SubscriberStatus ON Subscriber.StatusId = SubscriberStatus.StatusId LEFT OUTER JOIN  ContactInfo ON Subscriber.ContactInfoId = ContactInfo.ContactInfoId LEFT OUTER JOIN SubDivision ON ContactInfo.SubdivisionId = SubDivision.SubDivisionId LEFT OUTER JOIN  District ON District.DistrictId = Subscriber.DistrictId INNER JOIN MeterReading ON Subscriber.LastMeterReadId=MeterReading.MeterReadId " + WhereClause + " ORDER BY Customer.CustomerName "  );
                return resultSet;
            }
            catch (Exception err)
            {
                //MessageBox.Show(err.Message);
                return null;
            }
        }
    }
}
