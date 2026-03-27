using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlIssueDetail
    {
        void LoadRef();
        void SetLookUpDataSource(bool IsByStockReceipts);
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name, bool IsSaveToCommon = false);
        void LoadInventory(int warehouseID = 0);
        void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI);
        void SaveToIssuance(StockIssuance issueHeader, bool IsEditOnly = false);
        void AddIntColumn(string columnName);
        void SaveToFormulation(Formulation formulationHeader);
        bool IsValid(DateTime TransactionDate);
        void SaveToDelivery(Delivery deliveryHeader, bool IsDoNotUpdateInventory = false);
        void SaveToPurchaseReturn(PurchaseReturn purchaseReturnHeader, bool IsDoNotUpdateInventory = false);
        void SaveToRequest(StockRequest issueHeader);
        void LoadStockRequestItems(int stockRequestId, Session session = null);
        void LoadByPurchaseRequestId(int purchaseRequestId, Session session = null);
        void LoadStockIssuanceItems(int stockIssuanceId, Session session = null);
        void LoadStockDeliveryItems(int purchaseReturnId, bool IsUpdateFreight = false, Session session = null);
        void LoadForDeliveryItems(int stockReceiptDetailId, Session session = null);
        void LoadStockFromSales(int salesHeaderId, int wareHouseId, Session session = null);
        void LoadStockFromSalesOrder(int salesHeaderId, int wareHouseId, Session session = null);
        void LoadStockFromSalesOrderByContents(int salesHeaderId, int wareHouseId, Session session = null);
        void GetPRStockDetailsViaXPDataView(Int32 purchaseRequestId, string strWhere = null);
        void ComputeIngredientsUsed(int FormulationId, int warehouseId, int TargetQuantity);
        void LoadFormulation(XPCollection DRs, int multiplier = 0, bool IsAappend = true, Session session = null);
        string GetRemarksFromAllItems();
        decimal SaveEditedToStockIssuance(StockIssuance issuanceHeader, Int32 transactionId, bool isDoNotUpdateInventory);
        decimal SaveEditedToStockDeliveries(Delivery deliveryHeader, Int32 transactionId, bool isDoNotUpdateInventory, Session session);
        decimal SaveEditedToPurchaseReturn(PurchaseReturn purchaseReturnHeader, Int32 transactionId, bool isDoNotUpdateInventory, Session session);
        void AddItemRqstd(int stockInvId, decimal Qty = 0);
        void LoadInventoryList();
        void RemoveEmptyStocks();
        void ClearItems(bool IsPerformDelete = false);
        void ChangeCaptionOfUoMQty(string caption);
        void ChangeCaptionOfPackedQty(string caption);
        void ChangeCaptionRqstdQty(string caption);
        void ChangeCaptionQtyPerItem(string caption);
        void AddItemIssued(int stockInvId, decimal Qty = 0, DataViewRecord xpdvRow = null, string serialNumber = null);
        void AddItemIssued(Enterprise.Types.GeneratedTypes.XPO.StockOutItem stockOutItem);
        void AddSaleItem(StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0, decimal unitCost = 0, bool IsIgnoreCost = false, string serialNumbers = null);
        void AddSaleItem(Enterprise.Types.GeneratedTypes.XPO.StockOutItem stockOutItem, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0);
        void AddSaleItem2(int orderNumber, StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = false);
        bool CancelWithdrawalEntries(int transactionId);
        bool CancelDeliveryEntries(int transactionId, Delivery deliveryHeader);
        bool CancelPurchaseReturnEntries(int transactionId, PurchaseReturn purchaseReturnHeader);
        void SetGridEditMode(bool status);
        void SetBuyer(Customer customer = null, Member member = null, Branch branch = null, Contact contact = null, Personnel personnel = null, Provider provider = null);
        void LoadStocks();
        void LoadCostCenter();
        void AppendStock(StockOutItem stockOutItem, int? stockIssuanceTypeId);
    }
}
