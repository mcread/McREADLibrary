using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class ItemTracking : IEntityReadOnly
    {


        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(ItemTracking));
        }


        public static ItemTracking GetByItemTrackingId(Int32 ItemTrackingId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(ItemTracking), ItemTrackingId) as ItemTracking;

        }

        public static XPCollection GetByStockInventoryId(int stockInventoryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("StockInventoryId", stockInventoryId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }

        public static ItemTracking GetByStockInventoryIdAndSerialNumber(int stockInventoryId, string serialNumber, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = GroupOperator.And(new BinaryOperator("StockInventoryId", stockInventoryId, BinaryOperatorType.Equal), new BinaryOperator("SerialNumber", serialNumber, BinaryOperatorType.Equal));

            var itms = new XPCollection(new Session(), typeof(ItemTracking), criteria);
            ItemTracking item = null;

            foreach (ItemTracking itm in itms)
            {
                item = itm;
                break;
            }
            return item;
        }


        public static ItemTracking GetByStockIdAndSerialNumber(int stockId, string serialNumber, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            serialNumber = serialNumber.Trim();

            var criteria = GroupOperator.And(new BinaryOperator("StockId", stockId, BinaryOperatorType.Equal), new BinaryOperator("SerialNumber", serialNumber, BinaryOperatorType.Equal));

            var itms = new XPCollection(session, typeof(ItemTracking), criteria);

            ItemTracking item = null;

            foreach (ItemTracking itm in itms)
            {
                item = itm;
                break;
            }

            return item;
        }
   public static ItemTracking GetBySerialNumber(string serialNumber, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

           BinaryOperator criteria = new BinaryOperator("SerialNumber", serialNumber, BinaryOperatorType.Equal);

            var itms = new XPCollection(session, typeof(ItemTracking), criteria);

            ItemTracking item = null;

            foreach (ItemTracking itm in itms)
            {
                item = itm;
                break;
            }

            return item;
        }
        public static XPCollection GetByStockReceiptDetailId(int stockReceiptDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockReceiptDetailId", stockReceiptDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }


        public static XPCollection GetBySalesReturnDetailId(int salesReturnDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("SalesReturnDetailId", salesReturnDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }


        public static XPCollection GetByStockConversionInDetailId(int StockConversionInDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockConversionInDetailId", StockConversionInDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }

        public static XPCollection GetByStockBeginningBalanceDetailId(int stockBeginningBalanceDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockBeginningBalanceDetailId", stockBeginningBalanceDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }

        public static XPCollection GetByDeliveryDetailId(int deliveryDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("DeliveryDetailId", deliveryDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }
        public static XPCollection GetBySalesDetailId(int salesDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("SalesDetailId", salesDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }
 public static XPCollection GetByStockConversionOutDetailId(int StockConversionOutDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockConversionOutDetailId", StockConversionOutDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }
        public static XPCollection GetByJobOrderDetailId(int jobOrderDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("SalesDetailId", jobOrderDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }


        public static XPCollection GetByStockIssuanceDetailId(int StockIssuanceDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockIssuanceDetailId", StockIssuanceDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }

        public static XPCollection GetByStockAdjustmentDetailId(int StockAdjustmentDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("StockAdjustmentDetailId", StockAdjustmentDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }

        public static XPCollection GetByPurchaseReturnDetailId(int deliveryDetailId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("PurchaseReturnDetailId", deliveryDetailId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ItemTracking), criteria);
        }


        public ItemTracking() : base(new Session()) { }
        public ItemTracking(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
