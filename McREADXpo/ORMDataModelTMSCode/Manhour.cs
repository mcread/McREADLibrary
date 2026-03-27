using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ManhourOutput
    {


        public static ManhourOutput GetByUserIdAndTikekeepingSessionIdAndManhourOutputCode(int userId, int tkSessionId, string manhourOutputCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompositeKeyStruct key = new CompositeKeyStruct();
            key.User_Id = userId;
            key.TimekeepingSessionId = tkSessionId;
            key.ManhourCode = manhourOutputCode;

            return session.GetObjectByKey(typeof(ManhourOutput), key) as ManhourOutput;
        }

        public static ManhourOutput GetByKey(CompositeKeyStruct key, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(ManhourOutput), key) as ManhourOutput;
        }
        public static XPCollection GetByTKSessionId(Int32 tkSessionId, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            var op1 = new BinaryOperator("CompositeKey.TimekeepingSessionId", tkSessionId, BinaryOperatorType.Equal);

            XPCollection salesItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ManhourRecordI", SortingDirection.Ascending));

            salesItems = new XPCollection(new Session(), typeof(ManhourOutput), op1);

            return salesItems;

        }




        public static XPCollection GetByUser_IdAndTKSessionId(Int32 user_Id, Int32 tkSessionId, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            var op1 = new BinaryOperator("CompositeKey.User_Id", tkSessionId, BinaryOperatorType.Equal);

            var op2 = new BinaryOperator("CompositeKey.TimekeepingSessionId", tkSessionId, BinaryOperatorType.Equal);

            XPCollection salesItems;

            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ManhourRecordI", SortingDirection.Ascending));

            salesItems = new XPCollection(new Session(), typeof(ManhourOutput), op1);

            return salesItems;

        }


        public ManhourOutput() : base(Session.DefaultSession) { }
        public ManhourOutput(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
