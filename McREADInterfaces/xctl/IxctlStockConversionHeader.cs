using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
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
