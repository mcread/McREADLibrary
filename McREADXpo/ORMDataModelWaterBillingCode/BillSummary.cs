using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{

    public partial class BillSummary
    {

        public BillSummary Load(Int32 subscriberId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, subscriberId) as BillSummary;

        }

        public static SelectedData GetBill(int billPeriodId)
        {
            SelectedData resultSet = new Session().ExecuteQuery("SELECT Customer.CustomerName, Subscriber.SubscriberId,Subscriber.MeterNumber, Subscriber.CustomerId, Subscriber.DateInstalled,  SubscriberStatus.Description AS Status, District.DistrictName AS District, Subscriber.DateRegistered, ContactInfo.Address1, SubDivision.SubDivisionName AS SubDivision,  Subscriber.Phase, Subscriber.Block as BlockNo, Subscriber.Lot as LotNo,BillSummary.PreviousReadingDate, BillSummary.PreviousReading,  BillSummary.CurrentReading, BillSummary.TotalConsumption, BillSummary.ReadingDate, BillSummary.CurrentBill, BillSummary.Arrears, BillSummary.Surcharge, BillSummary.DueDate,  BillSummary.TotalCharges, BillPeriod.BillMonth, BillPeriod.BillPeriodId, BillSummary.MeterReadId, BillSummary.IsGLPosted FROM  Subscriber INNER JOIN    Customer ON Customer.CustomerId = Subscriber.CustomerId INNER JOIN BillSummary ON Subscriber.SubscriberId = BillSummary.SubscriberId LEFT OUTER JOIN BillPeriod ON BillSummary.BillPeriodId = BillPeriod.BillPeriodId LEFT OUTER JOIN SubscriberStatus ON Subscriber.StatusId = SubscriberStatus.StatusId LEFT OUTER JOIN ContactInfo ON Subscriber.ContactInfoId = ContactInfo.ContactInfoId LEFT OUTER JOIN       SubDivision ON ContactInfo.SubdivisionId = SubDivision.SubDivisionId LEFT OUTER JOIN  District ON District.DistrictId = Subscriber.DistrictId WHERE (BillPeriod.BillPeriodId = " + billPeriodId.ToString() + " ) ORDER BY SubDivision,  Subscriber.Phase, Subscriber.Block, Subscriber.Lot ");
            return resultSet;
        }

        public BillSummary() : base(new Session()) { }
        public BillSummary(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
