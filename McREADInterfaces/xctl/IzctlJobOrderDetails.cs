using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IzctlJobOrderDetails
    {
        void LoadRef();
        void LoadPOStockItems(int purchaseOrderId);
        void LoadRRStockItems(int stockReceiptId);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string formName, bool IsSaveToCommon = false);
        void SaveJobOrder(JobOrder jobOrder);
        void ClearEntries();
        void LoadCostCenter();
        void AddKeyColumn();
        void AddIsModifiedColumn();
    }
}
