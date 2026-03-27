using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.SMSMessaging
{

    public partial class SMS_Outbox
    {
        public SMS_Outbox(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }




        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from SMS_Outbox");
            return Convert.ToInt32(rows);
        }

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(SMS_Outbox));
        }
        public static SMS_Outbox GetBySMS_OutboxId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(SMS_Outbox), id) as SMS_Outbox;
        }

        public static SMS_Outbox SendSMS(string message, string receiverPhone, int? personnelId = null, int? hostBranchId = null, bool isSystemGenerated = false, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SMS_Outbox smsOut = new SMS_Outbox(session);
            smsOut.Message = message;
            smsOut.ReceiverPhone = receiverPhone;
            smsOut.RequestTimeStamp = DateTime.Now;
            smsOut.IsSent = false;
            smsOut.NumberOfRetries = 0;
            if (personnelId != null)
                smsOut.PersonnelId = personnelId;
            smsOut.IsSystemGenerated = isSystemGenerated;
            if (hostBranchId != null)
                smsOut.HostBranchId = (int)hostBranchId;
            smsOut.Save();
            smsOut.Reload();

            return smsOut;

        }

    }

}
