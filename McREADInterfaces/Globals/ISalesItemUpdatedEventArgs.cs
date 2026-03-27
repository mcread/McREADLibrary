using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
