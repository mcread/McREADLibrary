using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlAdjustDetail
    {
        void LoadRef();
        void SaveLayout(string nameSpace);
        void RestoreLayout(string nameSpace);
        void LoadInventory(int warehouseID = 0);
        void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI);
        void SaveToSales(SalesHeader sales, Int32 transactionId);
        void SaveToAdjustment(StockAdjustment adjustHeader, Session session = null);
        void SaveToDelivery(Delivery adjustHeader);
        void SaveToRequest(StockRequest adjustHeader);
        void LoadStockRequestItems(int stockRequestId, Session session = null);
        void AddItemForAdjustment(int stockInvId, decimal Qty = 0);
        void LoadInventoryList();
        void RemoveEmptyStocks();
    }
}
