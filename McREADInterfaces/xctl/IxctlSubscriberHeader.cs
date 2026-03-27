using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;
using McREAD.Types.GeneratedTypes.XPO.Billing;

namespace McREAD.Interfaces
{
    public interface IxctlSubscriberHeader
    {
        void LoadRefs();
        void LoadControls(Subscriber subscriber = null);
        void Save();
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name, bool IsSaveToCommon = false);
        void ClearEntries();
    }
}
