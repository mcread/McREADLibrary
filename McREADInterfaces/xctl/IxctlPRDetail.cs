using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using System.Collections.Generic;

namespace McREAD.Interfaces
{
    public interface IxctlPRDetail
    {
        DataRow AppendStock(int? stockId = null, int? stockGenericDescriptionId = null, int? stockInventoryId = null);
        DataRow AppendStock(DataViewRecord drStock);
        void LoadRef();
        void GetPRStockDetails(Int32 purchaseRequestId);
        void SavePRDetails(Int32 purchaseRequestId, Session session);
        void SaveSODetails(int salesOrderId, Session session);
        void SavePRDetails(Int32 purchaseRequestId, ref Dictionary<int, XPCustomObject> prDict);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string formName, bool IsSaveToCommon = false);
        void EnableEdit(bool isEnable);
        bool IsValid();
        void LoadCostCenter();
    }
}
