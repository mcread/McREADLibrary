using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CheckPayment
    {
        public CheckPayment Load(Int32 CheckPaymentId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CheckPaymentId) as CheckPayment;

        }

        public static CheckPayment SaveCheckPayment(int voucherId, string bankName, DateTime checkDate, string checkNumber, decimal checkAmount, Session session)
        {
            var checkPayment = new CheckPayment(session);
            checkPayment.VoucherId = voucherId;
            checkPayment.PayingBank = bankName;
            checkPayment.CheckDate = checkDate;
            checkPayment.CheckNumber = checkNumber;
            checkPayment.CheckAmount = checkAmount;

            checkPayment.Save();
            checkPayment.Reload();
            return checkPayment;
        }

    }
}
