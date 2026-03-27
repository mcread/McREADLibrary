using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlPOStockDetail
    {
        void RemovePrimaryKeys();
        void SaveToPODetailsforStock(Int32 purchaseOrderID, Session session);
     //   object GeneratePrepaymentVoucher(EnterpriseDataset dataset, PurchaseOrder purchaseOrder, Session session, out string vouchersAffected);
     //   void SetPrepaymentBranch(EnterpriseDataset dataset, int branchId);
        void ImportPODetailsforStock(Int32 purchaseOrderID, XPDataView poItems, Session session);
        void LoadRef();
        void GetPRStockDetails(Int32 purchaseRequestId);
        void GetPRStockDetailsViaXPDataView(Int32 purchaseRequestId, bool ExcludeWithPO = true);
        void GetPQStockDetails(Int32 priceQuotationId);
        void GetPOStockDetails(Int32 purchaseOrderId);
        void AddPoItem(int stockId);
        void ImportCSV();
        Int32 AddIfNotExist(Nullable<Int32> stockBrandId, String unitOfMeasure, string OtherSpecs, Int32 stockGenericDescriptionId);
        Int32 AddIfNotExist(Nullable<Int32> stockBrandId, String unitOfMeasure, string OtherSpecs, string stockDescription, string stockModel = null);
        void AddBrandName();
        bool HasItemsSelected();
        bool IsItemsOk();
        void ShowColumns(bool IsCheck);
        void RestoreLayout(string name);
        void SaveLayout(string name);
        void ClearEntries();
        void LoadCostCenter();
    }
}
