using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CashReceiptDetail
    {

        public CashReceiptDetail Load(Int32 CashReceiptDetail)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CashReceiptId) as CashReceiptDetail;
        }

        public static CashReceiptDetail GetByCashReceiptDetailId(Int32 CashReceiptDetailId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(CashReceiptDetail), CashReceiptDetailId, true) as CashReceiptDetail;
        }


        public static XPCollection  GetByCashReceiptId(Int32 cashReceiptId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "CashReceiptId=" + cashReceiptId.ToString();
            CriteriaOperator filter = new BinaryOperator("CashReceiptId", cashReceiptId.ToString(), BinaryOperatorType.Equal); //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

            XPCollection CashReceiptDetailList = new XPCollection(session, typeof(CashReceiptDetail),filter);
          // XPCollection CashReceiptDetailList = new XPCollection(session, typeof(CashReceiptDetail), CriteriaOperator.Parse(criteria));
           return CashReceiptDetailList;
        }

        public static XPCollection  GetByVoucherId(Int32 voucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "VoucherId=" + voucherId.ToString();
            CashReceipt cashReceipt = CashReceipt.GetByVoucherId(voucherId, session);
            if (cashReceipt != null)
            {
                CriteriaOperator filter = new BinaryOperator("CashReceiptId", cashReceipt.CashReceiptId, BinaryOperatorType.Equal); //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                XPCollection CashReceiptDetailList = new XPCollection(session, typeof(CashReceiptDetail), filter);
                // XPCollection CashReceiptDetailList = new XPCollection(session, typeof(CashReceiptDetail), CriteriaOperator.Parse(criteria));
                cashReceipt = null;
                return CashReceiptDetailList;
            }
            return null;
        }
        // Fields...
        private string _Remarks;
        [Size(100)]
        public string Remarks
        {
            get
            {
                return _Remarks;
            }
            set
            {
                SetPropertyValue("Remarks", ref _Remarks, value);
            }
        }

    }
}
