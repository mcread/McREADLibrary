using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using Enterprise.Types.GeneratedTypes.XPO.Billing;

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
