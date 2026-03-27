using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class BuyerDiscount
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(BuyerDiscount));
        }

        public static XPCollection GetByProviderIdAndBranchId(Int32 ProviderId,int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("PrimaryBuyerId", ProviderId, BinaryOperatorType.Equal);
             var criteria2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
           XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), GroupOperator.Combine(GroupOperatorType.And,criteria1,criteria2) );
            if (BuyerDiscountList.Count > 0)
                return BuyerDiscountList;
            else
                return null;
        }

   
        public static XPCollection GetByContactIdAndBranchId(Int32 ContactId, int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("ContactId", ContactId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
            XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), GroupOperator.Combine(GroupOperatorType.And, criteria1, criteria2));
            if (BuyerDiscountList.Count > 0)
                return BuyerDiscountList;
            else
                return null;
        }
    public static XPCollection GetByCustomerIdAndBranchId(Int32 CustomerId, int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("CustomerId", CustomerId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
            XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), GroupOperator.Combine(GroupOperatorType.And, criteria1, criteria2));
            if (BuyerDiscountList.Count > 0)
                return BuyerDiscountList;
            else
                return null;
        }
        public static BuyerDiscount GetByBuyerIsDealerAndBranchId(bool isDealer, int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("BuyerIsDealer", isDealer, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("HomeBranchId", branchId, BinaryOperatorType.Equal);
            var criteria3 = new BinaryOperator("CustomerId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria4 = new BinaryOperator("PersonnelId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria5 = new BinaryOperator("ContactId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria6 = new BinaryOperator("SubsidiaryAccountId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria7 = new BinaryOperator("ClientId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria8 = new BinaryOperator("MemberId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria9 = new BinaryOperator("BranchId", DBNull.Value, BinaryOperatorType.Equal);
            XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), GroupOperator.Combine(GroupOperatorType.And, criteria1, criteria2));//, criteria3, criteria4, criteria5, criteria6, criteria7, criteria8, criteria9));
            if (BuyerDiscountList.Count > 0)
                return BuyerDiscountList[0] as BuyerDiscount;
            else
                return null;
        }


        public static BuyerDiscount GetByStockClassIdAndBranchId(int stockClassId, int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // var criteria1 = new BinaryOperator("IsDealer", true, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("HomeBranchId", branchId, BinaryOperatorType.Equal);
            var criteria3 = new BinaryOperator("CustomerId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria4 = new BinaryOperator("PersonnelId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria5 = new BinaryOperator("ContactId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria6 = new BinaryOperator("SubsidiaryAccountId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria7 = new BinaryOperator("ClientId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria8 = new BinaryOperator("MemberId", DBNull.Value, BinaryOperatorType.Equal);
            var criteria9 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
            var criteria10 = new BinaryOperator("StockClassId", stockClassId, BinaryOperatorType.Equal);
            XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), GroupOperator.Combine(GroupOperatorType.And, criteria2, criteria3, criteria4, criteria5, criteria6, criteria7, criteria8, criteria9, criteria10));
            if (BuyerDiscountList.Count > 0)
                return BuyerDiscountList[0] as BuyerDiscount;
            else
                return null;
        }


        public static BuyerDiscount GetByBuyerDiscountId(int BuyerDiscountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return (BuyerDiscount)session.GetObjectByKey(typeof(BuyerDiscount), BuyerDiscountId);

        }

        public static BuyerDiscount GetByPartNumber(string partNumber, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("PartNumber", partNumber, BinaryOperatorType.Equal);
            BuyerDiscount BuyerDiscount = null;
            MeasurementUnit uom = null;
            XPCollection BuyerDiscountList = new XPCollection(session, typeof(BuyerDiscount), criteria);
            if (BuyerDiscountList.Count > 0)
            {
                return BuyerDiscountList[0] as BuyerDiscount;
                //  uom = MeasurementUnit.GetByUoM(BuyerDiscount.UnitOfMeasure, session);

                //if (BuyerDiscount.ParentBuyerDiscountCode != null)
                //    BuyerDiscount = BuyerDiscount.GetByItemCode(BuyerDiscount.ParentBuyerDiscountCode);

                // return BuyerDiscount;
            }
            else
                return null;
        }
   


    
    }

}
