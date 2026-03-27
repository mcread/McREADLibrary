using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{

    public partial class BillRate
    {
        public static XPCollection GetByBranchIdAndSubscriberClass(int branchId, string subscriberClass, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("SubscriberClassCode", subscriberClass, BinaryOperatorType.Equal));

            XPCollection billRates = new XPCollection(session, typeof(BillRate), filter);

            return billRates;
        }

        public static XPCollection GetByBranchIdAndSubscriberClassAndWaterSource(int branchId, string subscriberClass, string source, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("SubscriberClassCode", subscriberClass, BinaryOperatorType.Equal),
                new BinaryOperator("WaterSourceCode", source, BinaryOperatorType.Equal));

            XPCollection billRates = new XPCollection(session, typeof(BillRate), filter);

            return billRates;
        }

        public static XPCollection GetByBranchIdAndSubscriberClassAndWaterSourceAndPipeSize(int branchId, string subscriberClass, string source, string pipeSize, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("SubscriberClassCode", subscriberClass.Trim(), BinaryOperatorType.Equal),
                new BinaryOperator("WaterSourceCode", source.Trim(), BinaryOperatorType.Equal),
                new BinaryOperator("PipeSize", pipeSize.Trim(), BinaryOperatorType.Equal)
                );

            XPCollection billRates = new XPCollection(session, typeof(BillRate), filter);

            return billRates;
        }
        public BillRate() : base(new Session()) { }
        public BillRate(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
