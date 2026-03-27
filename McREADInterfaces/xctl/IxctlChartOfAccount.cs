using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlChartOfAccount
    {
        void LoadAccount();
        ChartOfAccount SaveSelectedAccount(ChartOfAccount account);
        ChartOfAccount SaveAccount();
        void SetOtherControls(bool state);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
    }
}
