using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface ICashAmountUpdatedEventArgs
    {
        decimal AmountTendered { get; set; }
        decimal TotalSales { get; set; }
        decimal ChangeAmount { get; set; }
    }
}
