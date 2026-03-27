using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IStockOutEventArgs
    {
        int StockId { get; set; }
        int StockInventoryId { get; set; }
        int JobId { get; set; }
        string ItemName { get; set; }
        string StockCode { get; set; }
        string Barcode { get; set; }
        string SerialNumbers { get; set; }
        string UoM { get; set; }
        int PakckageId { get; set; }
        decimal Quantity { get; set; }
        decimal UnitCost { get; set; }
        decimal UnitPrice { get; set; }
        string Remarks { get; set; }
        decimal DiscountAmount { get; set; }
        object PercentDiscount { get; set; }
        bool IsTakeOUT { get; set; }
        bool IsIgnoreCost { get; set; }
        Stock Stock { get; set; }
    }
}
