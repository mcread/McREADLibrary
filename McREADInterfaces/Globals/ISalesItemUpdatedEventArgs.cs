using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface ISalesItemUpdatedEventArgs
    {
        decimal ZeroRatedSales { get; set; }
        decimal VATableSales { get; set; }
        decimal VATAmount { get; set; }
        decimal VATExemptSales { get; set; }
    }
}
