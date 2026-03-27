using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CheckReceipt
    {
        public CheckReceipt Load(Int32 CheckReceiptId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CheckReceiptId) as CheckReceipt;

        }

        public static CheckReceipt SaveCheckReceipt(int cashReceiptId, string bankName, DateTime checkDate, string checkNumber, decimal checkAmount, Session session)
        {
            var CheckReceipt = new CheckReceipt(session);
            CheckReceipt.CashReceiptId = cashReceiptId;
            CheckReceipt.PayingBank = bankName;
            CheckReceipt.CheckDate = checkDate;
            CheckReceipt.CheckNumber = checkNumber;
            CheckReceipt.CheckAmount = checkAmount;

            CheckReceipt.Save();
            CheckReceipt.Reload();
            return CheckReceipt;
        }

        public static XPCollection GetByCashReceiptId(int cashReceiptId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator op = new BinaryOperator("CashReceiptId", cashReceiptId, BinaryOperatorType.Equal);

            return new XPCollection(session,typeof(CheckReceipt), op);
        }

        public static void UndoCheckReceipt(int cashReceiptId, Session session)
        {
            XPCollection checkReceipts = CheckReceipt.GetByCashReceiptId(cashReceiptId,session);
            
            foreach(CheckPayment chk in checkReceipts)
            {
                chk.Delete();
            }
            
        }

    }
}
