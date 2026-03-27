using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using McREAD.Interfaces.ParameterClasses;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlAPEntry
    {
        VoucherHeader SaveAPTradeEntry(out int? liquidationVoucherId, APParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null);
        void LoadRef();
        bool IsValid();
        bool ClearEntries();
        void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
        void LoadAPTrade(int apTradeId);
        void SetDefaultNameClass(string classname);
    }
}
