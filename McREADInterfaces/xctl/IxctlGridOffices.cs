using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlGridOffices
    {
        void FillOfficeNames(bool? IsActiveOnly = true, bool VisibleOnly = true);
        void LoadOffices();
        void GetSelectedOffices(Session session = null);
        void RestoreLayout();
        void SaveLayout(string formName, bool isSaveToCommon = false);
        void RestoreLayout(string formName, bool isRestoreFromCommon = false);
        void DeleteLayout();
        void RestoreDefaultLayout();
    }
}
