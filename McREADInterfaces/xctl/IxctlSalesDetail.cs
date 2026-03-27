using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlSalesDetail
    {
        void LoadRef();
        void LoadStocks();
        decimal GetVATExemptSales();
        decimal GetZeroRatedSales();
        decimal GetVATableSales();
        double ComputeDiscount(decimal discountRate);
        void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI);
        bool IsValid(DateTime TransactionDate);
        decimal SaveToSales(SalesHeader salesHeader, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null);
        decimal SaveToStockConversionOutDetail(StockConversion StockConversion, DataRowView mergeIntoStockRow, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null);
        decimal SaveToSalesXtra(SalesHeader sales, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false);
        string GetItemsAsString();
        decimal SaveToOrders(SalesOrder sales, Int32 transactionId, bool isDoNotUpdateInventory, Session session, out string items, bool IsOffLineEntry = false);
        decimal SaveEditedToSales(SalesHeader salesHeader, Int32 transactionId, bool isDoNotUpdateInventory, DocumentInfoView salesDocInfo, Session session);
        decimal SaveEditedToSalesOrder(SalesOrder salesOrder, Int32 transactionId, bool isDoNotUpdateInventory);
        decimal SaveToJobOrder(JobOrder jobOrder, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null);
        void CancelItems(SalesHeader sales, Int32 transactionId);
        void GetSaleItems(Int32 salesHeaderId, Session session = null);
        void GetJobOrderItems(Int32 jobOrderId, Session session = null);
        void GetSaleItems(SalesOrder salesOrder, Session session = null);
        void GetSaleItems(Delivery deliveryReceipt, Session session = null);
        void AddSaleItem(StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0, string serialNumbers = null, decimal unitCost = 0, bool IsIgnoreCost = false);
        void AddSaleItem2(int orderNumber, StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = false, string serialNumbers = null);
        void LoadStockList();
        void RemoveEmptyStocks();
        void ClearItems();
        void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false);
        void SaveLayout(string nameSpace, bool IsSaveToCommon = false);
        void ChangeGridViewEmptyBackColor(Color color, Color color2);
        bool IsAllTakeOUT();
        void AppendStock(int stockId, int? stockInventoryId = null);
        void SetBuyer(Customer customer = null, Member member = null, Branch branch = null, Contact contact = null, Personnel personnel = null, Provider provider = null);
        void ShowFooter(bool IsShowFooter);
        void RecomputeTax();
        void AddIntColumn(string columnName);
        void LoadCostCenter();
    }
}
