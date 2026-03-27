using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CashReceipt : IEntityReadOnly
    {

        public CashReceipt Load(Int32 CashReceiptId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CashReceiptId) as CashReceipt;

        }

        public static CashReceipt GetByCashReceiptId(Int32 CashReceiptId, Session session = null)
        {
            if (session == null)
                session = new Session();

            return session.GetObjectByKey(typeof(CashReceipt), CashReceiptId) as CashReceipt;

        }
        public static CashReceipt GetByDocumentId(Int32 documentId, Session session=null)
        {
            if (session == null)
                session = new Session();

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection CashReceiptList = new XPCollection(session, typeof(CashReceipt), CriteriaOperator.Parse(criteria));
            if (CashReceiptList.Count > 0)
                return CashReceiptList[0] as CashReceipt;
            else
                return null;
        }
        public static CashReceipt GetByVoucherId(Int32 VoucherId, Session session = null)
        {
            if (session == null)
                session = new Session();

            var criteria = new BinaryOperator( "VoucherId",VoucherId, BinaryOperatorType.Equal);
            XPCollection CashReceiptList = new XPCollection(session, typeof(CashReceipt), criteria);
            if (CashReceiptList.Count > 0)
                return CashReceiptList[0] as CashReceipt;
            else
                return null;
        }

        public bool CancelCR()
        {
            this.IsCancelled = true;
            this.Amount = 0;
            this.AmountTendered = 0;
            this.ChangeAmount = 0;
            this.Save();
            this.Reload();

            return this.IsCancelled;
        }


        public static XPCollection GetPaidByCustomerIdAnddReferenceDoc(Int32 customerId,string referenceDoc, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op1 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("DocReference","%"+referenceDoc.Trim()+"%" , BinaryOperatorType.Like);

            return new XPCollection(session, typeof(CashReceipt), GroupOperator.Combine(GroupOperatorType.And, op1, op2));


        }



        // Fields...
        private string _DocReference;

        public string DocReference
        {
            get
            {
                return _DocReference;
            }
            set
            {
                SetPropertyValue("DocReference", ref _DocReference, value);
            }
        }







    }
}
