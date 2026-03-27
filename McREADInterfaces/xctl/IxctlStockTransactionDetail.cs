using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlStockTransactionDetail
    {
        void SaveToReceiving(StockReceipt stockReceipt, Int32 transactionId);
        void ImportCSV();
        void LoadPOStockItems(int purchaseOrderId);
    }
}
