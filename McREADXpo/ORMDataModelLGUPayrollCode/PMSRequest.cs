using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class PMSRequest
    {
        public static bool IsNewRequest(string emailUID)
        {
            PMSRequest pmsRqst = PMSRequest.GetByEmailMessageId(emailUID);
            if (pmsRqst != null)
            {
                pmsRqst = null;
                return false;
            }
            else                
                return true;
        }

        public static PMSRequest GetByEmailMessageId(string emailUID,Session session=null)
        {
            if (session==null)
            {
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            }

          return  session.GetObjectByKey(typeof(PMSRequest), emailUID) as PMSRequest;
        }
        public PMSRequest(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
