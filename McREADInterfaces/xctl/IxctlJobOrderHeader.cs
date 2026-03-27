using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlJobOrderHeader
    {
        JobOrder SaveJobOrderHeader();
        JobOrder SaveEditedJobOrderHeader();
        void ClearEntries();
        void LoadRef();
        void LoadJobOrder();
        void GetNextDocNo();
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name, bool IsSaveToCommon = false);
        void LoadCostCenter();
    }
}
