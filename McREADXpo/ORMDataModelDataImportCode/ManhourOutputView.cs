using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Collections;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.Generated.XPO.Views
{

    public partial class ManhourOutputView
    {
        // Get ClassInfo for the non-persistent class
        XPClassInfo classInfo = XpoDefault.Dictionary.QueryClassInfo(typeof(ManhourOutputView));
        public static ICollection GetByOfficeStartDateEndDateProcessFlag(string officeCode, DateTime startDate, DateTime endDate, bool isProcessed, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op_office = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
            //var op_period = new BinaryOperator("Period", period, BinaryOperatorType.Equal);
            var op_start = new BinaryOperator("StartDate", startDate, BinaryOperatorType.Equal);
            var op_end = new BinaryOperator("EndDate", endDate, BinaryOperatorType.Equal);
            var op_processFlag = new BinaryOperator("Process_Flag", isProcessed, BinaryOperatorType.Equal);

            ICollection manhoursOutputList;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("FullName", SortingDirection.Ascending));

       

            manhoursOutputList =session.GetObjects(session.GetClassInfo(typeof(ManhourOutputView)), GroupOperator.Combine(GroupOperatorType.And, op_office, op_start, op_end, op_processFlag), sortCollection, 100, false, true);
            
            return manhoursOutputList;
        
        }

        public static ICollection GetByStartDateEndDateProcessFlag(DateTime startDate, DateTime endDate, bool isProcessed, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            //var op_office = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
            //var op_period = new BinaryOperator("Period", period, BinaryOperatorType.Equal);
            var op_start = new BinaryOperator("StartDate", startDate, BinaryOperatorType.Equal);
            var op_end = new BinaryOperator("EndDate", endDate, BinaryOperatorType.Equal);
            var op_processFlag = new BinaryOperator("Process_Flag", isProcessed, BinaryOperatorType.Equal);

            ICollection manhoursOutputList;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("OfficeName", SortingDirection.Ascending));
            sortCollection.Add(new SortProperty("FullName", SortingDirection.Ascending));



            manhoursOutputList = session.GetObjects(session.GetClassInfo(typeof(ManhourOutputView)), GroupOperator.Combine(GroupOperatorType.And, op_start, op_end, op_processFlag), sortCollection, 100, false, true);

            return manhoursOutputList;

        }


        public ManhourOutputView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
