using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class BankDeposit
    {
        public BankDeposit Load(Int32 BankDepositId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, BankDepositId) as BankDeposit;

        }

        public static BankDeposit SaveBankDeposit(int cashReceiptId, string TransactionNumber, int BankId, DateTime depositDate, decimal depositAmount, Session session)
        {
           // var BankDeposit = new BankDeposit(session);
            var depositSlip = new BankDeposit(session);
            depositSlip.BankId = BankId;
            depositSlip.DepositAmount = depositAmount;
            depositSlip.DepositDate = depositDate;
            depositSlip.TransactionNumber = TransactionNumber;
            depositSlip.CashReceiptId = cashReceiptId;
            depositSlip.Save();
            
            depositSlip.Save();
            depositSlip.Reload();

            return depositSlip;
        }

        public static XPCollection GetByCashReceiptId(int cashReceiptId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator op = new BinaryOperator("CashReceiptId", cashReceiptId, BinaryOperatorType.Equal);

            return new XPCollection(session,typeof(BankDeposit), op);
        }

        public static void UndoBankDeposit(int cashReceiptId, Session session)
        {
            XPCollection bankDeposits = BankDeposit.GetByCashReceiptId(cashReceiptId, session);

            foreach (BankDeposit deposit in bankDeposits)
            {
                deposit.Delete();
            }

        }


    }
}
