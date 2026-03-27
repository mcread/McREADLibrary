using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.SMSMessaging
{

    public partial class SMS_Stat
    {
        public SMS_Stat(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


        public static SMS_Stat IncrementOutgoingSMS(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            SMS_Stat smsStat = null;
            XPCollection stat = new XPCollection(session, typeof(SMS_Stat));
            if (stat.Count == 0)
            {
                smsStat = new SMS_Stat(session);
            }
            else
                smsStat = stat[0] as SMS_Stat;

            smsStat.Request++;
            smsStat.Save();
            smsStat.Reload();

            return smsStat;
        }
        public static SMS_Stat IncrementSMSSent(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            SMS_Stat smsStat = null;
            XPCollection stat = new XPCollection(session, typeof(SMS_Stat));
            if (stat.Count == 0)
            {
                smsStat = new SMS_Stat(session);
            }
            else
                smsStat = stat[0] as SMS_Stat;

            smsStat.SMS_Sent++;
            smsStat.Save();
            smsStat.Reload();

            return smsStat;
        }
        public static SMS_Stat IncrementSMSReceived(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            SMS_Stat smsStat = null;
            XPCollection stat = new XPCollection(session, typeof(SMS_Stat));
            if (stat.Count == 0)
            {
                smsStat = new SMS_Stat(session);
            }
            else
                smsStat = stat[0] as SMS_Stat;

            smsStat.SMS_Received++;
            smsStat.Save();
            smsStat.Reload();

            return smsStat;
        }
   
        public static SMS_Stat IncrementRequestServed(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            SMS_Stat smsStat = null;
            XPCollection stat = new XPCollection(session, typeof(SMS_Stat));
            if (stat.Count == 0)
            {
                smsStat = new SMS_Stat(session);
            }
            else
                smsStat = stat[0] as SMS_Stat;

            smsStat.RequestServed++;
            smsStat.Save();
            smsStat.Reload();

            return smsStat;
        }
   
    
    
    }

}
