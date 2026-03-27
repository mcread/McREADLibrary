using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class ItemTrackingLedger 
    {

        public static ItemTrackingLedger GetByItemTrackingLedgerId(Int32 ItemTrackingLedgerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(ItemTrackingLedger), ItemTrackingLedgerId) as ItemTrackingLedger;

        }

        public static XPCollection GetByItemTrackingId(Int32 ItemTrackingId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "ItemTrackingId=" + ItemTrackingId.ToString();
          return new XPCollection(session, typeof(ItemTrackingLedger), CriteriaOperator.Parse(criteria));
           
        }

        public static ItemTrackingLedger GetByItemTrackingIdAndDeliveryDetailId(int itemTrackingId, int deliveryDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = GroupOperator.And(new BinaryOperator("ItemTrackingId", itemTrackingId, BinaryOperatorType.Equal), new BinaryOperator("DeliveryDetailId", deliveryDetailId, BinaryOperatorType.Equal));

            var itms = new XPCollection(new Session(), typeof(ItemTrackingLedger), criteria);
            ItemTrackingLedger item = null;

            foreach (ItemTrackingLedger itm in itms)
            {
                item = itm;
                break;
            }
            return item;
        }

        //public ICollection GetByItemTrackingId(Int32 itemTrackingId, Session session = null)
        //{
        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

        //    string criteria = "ItemTrackingId=" + itemTrackingId.ToString();
        //    string selectQry = "Select * from ItemTrackingLedger where " + criteria + " Order By ItemTrackingLedgerId";
        //    ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
        //    return LedgerList;
        //}

        public ItemTrackingLedger() : base(new Session()) { }
        public ItemTrackingLedger(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
