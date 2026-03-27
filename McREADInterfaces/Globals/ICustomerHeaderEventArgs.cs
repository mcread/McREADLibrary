using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface ICustomerHeaderEventArgs
    {
        SalesOrder SalesOrder { get; set; }
        SalesHeader SalesHeader { get; set; }
        JobOrder JobOrder { get; set; }
        Delivery Delivery { get; set; }
        int WarehouseId { get; set; }
    }
}
