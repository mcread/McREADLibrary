using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlDRHeader
    {
        void LoadWarehouse();
        void ShowDRToDialog();
        void SetDefaultBranch(int branch = 0);
        Delivery SaveDRHeader(string action = "DR Entry", Session session = null);
        PurchaseReturn SavePurchaserReturn(string action = "PurchaesReturn Entry", Session session = null);
        StockRequest SaveSRHeader(string action = "Stock Request Entry", Session session = null);
        void SetDefaultDeliveryType(int? IssueTypeId = null);
        void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false);
        void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon);
        void LoadSalesOrders();
        void LoadRef();
        void LoadPRHeaders();
        void LoadDeliveryReceipts();
        void LoadStockRequest(bool IsDelivered, int branchId = 0);
        void ChangeCaptionIssueTo(string caption);
        void ChangeCaptionIssueBy(string caption);
        void ChangeCaptionIssueNo(string caption);
        void ChangeCaptionIssueType(string caption);
        void ChangeCaptionStockLocation(string caption);
        void LoadDelivery(int deliveryId, bool IsDisplay = false);
        void LoadRequest(int requestId, bool IsDisplay = false);
        bool IsValid();
        void ClearEntries(bool IsExcludeTransactionDate = false);
        void GetNextDocNo();
        void ShowEntity();
        void LoadSalesOrder(SalesOrder salesOrder);
        void LoadCostCenter();
    }
}
