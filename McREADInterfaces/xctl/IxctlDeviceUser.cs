using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlDeviceUser
    {
        void LoadControls();
        void SaveLayout(string name, bool isSaveToCommon = false);
        void RestoreLayout(string name, bool isRestoreFromCommon = false);
        void SaveDeviceUser();
    }
}
