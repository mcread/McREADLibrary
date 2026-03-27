using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.SMSMessaging
{

    public partial class SMS_Inbox
    {
        public SMS_Inbox(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }



        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from SMS_Inbox");
            return Convert.ToInt32(rows);
        }

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(SMS_Inbox));
        }
        public static SMS_Inbox GetBySMS_InboxId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(SMS_Inbox), id) as SMS_Inbox;
        }

        public static SMS_Inbox GetByTimestamp(string timeStamp, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op = new BinaryOperator("TimeStamp", timeStamp, BinaryOperatorType.Equal);
            XPCollection AccountsReceivableTradeList = new XPCollection(session, typeof(SMS_Inbox), op);
            if (AccountsReceivableTradeList.Count > 0)
                return AccountsReceivableTradeList[0] as SMS_Inbox;
            return null;
        }

    }

}
