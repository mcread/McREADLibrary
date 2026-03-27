using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
