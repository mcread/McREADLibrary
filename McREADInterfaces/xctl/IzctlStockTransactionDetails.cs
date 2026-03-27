using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using System.Collections.Generic;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using McREAD.Interfaces.ParameterClasses;

namespace McREAD.Interfaces
{
    public interface IzctlStockTransactionDetails
    {
        void Init();
        void SaveToReceiving(StockReceipt stockReceipt, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false);
        void SaveToReceiving(SalesReturn salesReturn, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false);
        void SaveToStockConversion(StockConversion StockConversion, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false);
        int SaveDetailToStockConversionIn(DataRowView drStock, StockConversion stockConversion, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, bool hasParentStock = false, Session session = null, bool IsEdit = false);
        void ApplyFreightCharges(StockReceipt stockReceipt, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false);
        DataRowView UpdateStockConversion(decimal totalCost, decimal totalPrice);
        void InitInventoryItems(int WarehouseID);
        void DeleteXMLFile();
        void SaveXMLDoc();
        void LoadRef();
        void LoadInventoryFromWarehouse(int warehouseId);
        void ImportCSV();
        void LoadPOStockItems(int purchaseOrderId);
        void ChangeReferencePONumber(int purchaseOrderId);
        void LoadPO_Items(int[] poItems);
        void LoadDRStockItems(int deliveryId, Session session = null);
        void AddKeyColumn();
        void AddIsModifiedColumn();
        void AddColumn(string columnName, Type dataType);
        void LoadFormulation(int formulationId, int multiplier = 0, Session session = null);
        void ComputeFormulation(int formulationId, int multiplier = 0, Session session = null);
        void LoadFormulation(XPCollection DRs, int multiplier = 0, bool IsAappend = true, Session session = null);
        void ComputeIngredientsUsed(int FormulationId, int warehouseId, int TargetQuantity);
        void ComputeFreight(decimal TotalFreightCharge, bool IsFreightIn = true);
        void GetTotalCostForFreightComputation(DataRowView drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, bool IsFreightIn = true);
        void ComputeDetailFreight2(DataRowView drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, decimal packedTotalCost, bool IsFreightIn = true);
        void ComputeDetailFreight(DataRow drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, bool IsFreightIn = true);
        void ComputeDetailFreight2(DataRow drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, decimal packedTotalCost, bool IsFreightIn = true);
        void adjustFreight(decimal billedAmount, string columnFieldName);
        void SaveAsBeginningBalance(StockBeginningBalanceHeader stockReceipt, Int32 transactionId, int? WarehouseID = null, bool IsDoNotUpdateInventory = false, Session session = null, bool IsEdit = false);
        void SaveToFormulation(Formulation formulationHeader);
        void LoadStockBegBalItems(int stockBeginningBalanceHeaderId);
        void LoadRRStockItems(int stockReceiptId, bool IsClearRows = true, bool IsAddKeyColumn = true);
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name, bool IsSaveToCommon = false);
        void RestoreGridLayout(string formName, bool IsRestoreFromCommon = false, BaseView focusedView = null);
        void SaveGridLayout(string formName, bool IsSaveToCommon = false, GridView focusedView = null);
        void LoadStockList();
        void RemoveEmptyStocks();
        void ChangeCaptionOfUoMQty(string caption);
        void ChangeCaptionOfPackedQty(string caption);
        void ChangeCaptionRqstdQty(string caption);
        void ChangeCaptionQtyPerItem(string caption);
        void RecomputeCost();
        void AppendStock(int stockId, int? stockInventoryId = null);
        void AppendStock(StockInItem stockInItem);
        void SetColumnsEditable(bool editable);
        void EnableColumnEdit(GridColumn column, bool IsEnable);
        bool CancelRREntries(int transactionId, bool isUndoOperation = false);
        void SetGridEditMode(bool status);
        string LoadGridLayout();
        bool IsValid(int? providerId = null, bool IsNotify = true);
        string GetPOReference(bool IsWithCost = false);
        StockReceivingCostingInfo GetCurrentLiquidation(int prepaymentVoucherId);
        StockReceivingCostingInfo GetCurrentAdjustment(int salesVoucherId);
        List<StockReceivingCostingInfo> GetNoPrepayment();
        List<StockReceivingCostingInfoByPO> GetTotalByPurchaseOrder();
        List<StockReceivingCostingInfoBySalesInvoice> GetTotalBySalesInvoice();
        void LoadCostCenter();
    }
}
