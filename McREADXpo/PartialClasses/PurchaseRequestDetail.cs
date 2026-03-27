using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseRequestDetail
    {
        public PurchaseRequestDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseRequestDetail;
        }


        public static PurchaseRequestDetail GetByPurchaseRequestDetailId(Int32 PurchaseRequestDetailId, Session session = null)
        {
            if (session == null)
                return new Session().GetObjectByKey(typeof(PurchaseRequestDetail), PurchaseRequestDetailId) as PurchaseRequestDetail;
            else
                return session.GetObjectByKey(typeof(PurchaseRequestDetail), PurchaseRequestDetailId) as PurchaseRequestDetail;

        }

        public XPCollection GetByPurchaseRequestHeaderId(Int32 PurchaseRequestHeaderId)
        {
            string criteria = "PurchaseRequestHeaderId=" + PurchaseRequestHeaderId.ToString();

            XPCollection PurchaseRequestDetailList = new XPCollection(new Session(), typeof(PurchaseRequestDetail), CriteriaOperator.Parse(criteria));

            return PurchaseRequestDetailList;


        }
  
    }
}
