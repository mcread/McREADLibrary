using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{

    public partial class Subscriber
    {
        public Subscriber() : base(new Session()) { }
        public Subscriber(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static Subscriber GetByCustomerId(int customerId)
        {
            string criteria = "CustomerId=" + customerId;
            XPCollection subscriberList = new XPCollection(new Session(), typeof(Subscriber), CriteriaOperator.Parse(criteria));
            if (subscriberList.Count > 0)
                return subscriberList[0] as Subscriber;
            else
                return null;
        }
  public static Subscriber GetBySubsidiaryAccountId(int SubsidiaryAccountId)
        {
            string criteria = "SubsidiaryAccountId=" + SubsidiaryAccountId;
            XPCollection subscriberList = new XPCollection(new Session(), typeof(Subscriber), CriteriaOperator.Parse(criteria));
            if (subscriberList.Count > 0)
                return subscriberList[0] as Subscriber;
            else
                return null;
        }
        public static Subscriber GetBySubscriberId(int subscriberId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return (Subscriber)session.GetObjectByKey(typeof(Subscriber), (int)subscriberId);
        }

        public static XPCollection GetByBranchIdDistrictIdandPhase(int branchId, int districtId,string phase, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("Phase", phase, BinaryOperatorType.Equal),
                new BinaryOperator("DistrictId", districtId, BinaryOperatorType.Equal));



            XPCollection subscriberList = new XPCollection(session, typeof(Subscriber), filter);


            return subscriberList;
        }
   

        public static XPCollection GetByBranchId(int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);

            XPCollection subscriberList = new XPCollection(session, typeof(Subscriber), filter);


            return subscriberList;
        }
         public static XPCollection GetByBranchIdAndDistrictId(int branchId, int districtId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("DistrictId", districtId, BinaryOperatorType.Equal));

            XPCollection subscriberList = new XPCollection(session, typeof(Subscriber), filter);


            return subscriberList;
        }
    
    
    }

}
