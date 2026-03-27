using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IDataImport
    {
         void ImportStockDataDefinition();
         void ImportBarangayList();
         void ImportChartOfAccountList();
         void ImportProviders();
         void ImportCustomers();
         void ImportPersonnel(Session session = null);
         void ImportEmployee();
         void InitInventory(Stock stock, int warehouseId, decimal retailPrice = 0, decimal unitCost = 0, decimal OnHand = 0, string itemCode = null);
    }
}
