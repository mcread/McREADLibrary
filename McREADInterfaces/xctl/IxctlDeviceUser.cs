using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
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
