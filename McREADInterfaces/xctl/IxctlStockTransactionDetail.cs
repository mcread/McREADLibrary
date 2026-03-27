using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
