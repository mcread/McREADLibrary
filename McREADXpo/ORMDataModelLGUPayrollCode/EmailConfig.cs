using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class EmailInboxConfig
    {
        public static  EmailInboxConfig GetByEmailAddress(string emailAddress, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(EmailInboxConfig), emailAddress) as EmailInboxConfig; 

        }


        public EmailInboxConfig(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
