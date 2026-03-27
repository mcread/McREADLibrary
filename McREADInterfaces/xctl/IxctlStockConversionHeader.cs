using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlStockConversionHeader
    {
        void LoadWarehouse();
        StockConversion SaveStockConversion();
        void GetNextDocNo();
        void SaveLayout(string formName, bool IsSaveToCommon = false);
        void RestoreLayout(string formName, bool IsRestoreFromCommon = false);
    }
}
