using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Timekeeping;
using System.Drawing;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlOffice
    {
        Office_tk SaveOffice();
        void LoadOfficeControls();
        void MarkReadOnly(bool status = true);
        void RestoreLayout(XtraForm frm);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm);
    }
}
