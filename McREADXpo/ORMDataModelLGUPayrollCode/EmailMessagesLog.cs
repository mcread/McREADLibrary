using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class EmailMessagesLog
    {
        public static EmailMessagesLog GetByMessageId(string messageId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(EmailMessagesLog), messageId) as EmailMessagesLog ;
        }

        public EmailMessagesLog(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
