using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using McREAD.Types.Generated.XPO.Timekeeping;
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
