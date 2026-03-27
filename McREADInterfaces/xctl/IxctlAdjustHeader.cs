using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlAdjustHeader
    {
        void LoadWarehouse();
        void ShowAdjustToDialog();
        StockAdjustment SaveAdjustHeader(Session session);
        void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false);
        void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false);
        void LoadRef();
        void ChangeCaptionAdjustTo(string caption);
        void ChangeCaptionAdjustBy(string caption);
        void ChangeCaptionAdjustNo(string caption);
        void ChangeCaptionAdjustType(string caption);
        void ChangeCaptionStockLocation(string caption);
    }
}
