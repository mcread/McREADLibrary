using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlChargeToAccount
    {
        void SaveLayout(string parentName, bool IsSaveToCommon = false);
        void RestoreLayout(string parentName, bool IsRestoreFromCommon = false);
        void ClearEntries();
        void SetChargeAccountId(int accountId);
    }
}
