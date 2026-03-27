using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IAmountTenderedEventArgs
    {
        double AmountTendered { get; set; }
        McREAD.Types.Generated.XPO.HelperClasses.PaymentInfo PaymentInfo { get; set; }
        string CashType { get; set; }
        string CheckNO { get; set; }
        string PayingBank { get; set; }
        decimal CheckAmount { get; set; }
        DateTime CheckDate { get; set; }
        string ReferenceTransactionNnumber { get; set; }
        Bank ReceivingBank { get; set; }
        decimal DepositAmount { get; set; }
        DateTime DepositDate { get; set; }
        string CardNumber { get; set; }
        int CardExppiryMonth { get; set; }
        int CardExpiryYear { get; set; }
        int CardSecurityCode { get; set; }
    }
}
