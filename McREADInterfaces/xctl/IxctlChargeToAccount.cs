using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
