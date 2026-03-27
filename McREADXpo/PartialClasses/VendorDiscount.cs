using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class VendorDiscount
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(VendorDiscount));
        }

        public static XPCollection GetByProviderIdAndBranchId(Int32 ProviderId,int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("PrimaryVendorId", ProviderId, BinaryOperatorType.Equal);
             var criteria2 = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);
           XPCollection VendorDiscountList = new XPCollection(session, typeof(VendorDiscount), GroupOperator.Combine(GroupOperatorType.And,criteria1,criteria2) );
            if (VendorDiscountList.Count > 0)
                return VendorDiscountList;
            else
                return null;
        }


        public static VendorDiscount GetByVendorDiscountId(int VendorDiscountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return (VendorDiscount)session.GetObjectByKey(typeof(VendorDiscount), VendorDiscountId);

        }

        public static VendorDiscount GetByPartNumber(string partNumber, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("PartNumber", partNumber, BinaryOperatorType.Equal);
            VendorDiscount VendorDiscount = null;
            MeasurementUnit uom = null;
            XPCollection VendorDiscountList = new XPCollection(session, typeof(VendorDiscount), criteria);
            if (VendorDiscountList.Count > 0)
            {
                return VendorDiscountList[0] as VendorDiscount;
                //  uom = MeasurementUnit.GetByUoM(VendorDiscount.UnitOfMeasure, session);

                //if (VendorDiscount.ParentVendorDiscountCode != null)
                //    VendorDiscount = VendorDiscount.GetByItemCode(VendorDiscount.ParentVendorDiscountCode);

                // return VendorDiscount;
            }
            else
                return null;
        }
   


    
    }

}
