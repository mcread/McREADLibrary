using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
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
