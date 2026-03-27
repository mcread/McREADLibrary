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
    public interface IxctlAPNonTradeEntry
    {
        bool IsValid();
        void ClearEntries();
        void SaveAPNNonTradeEntry(APParameter app = null, bool isNotify = true, bool IsEdit = false);
        void SaveAPNonTradeEntryX();
        void SaveAPNonTradeEntry2(APParameter app);
        void SaveAPNonTradeEntry(APParameter app = null, bool isNotify = true, bool IsEdit = false);
        void LoadRef();
        void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName);
        void SaveLayout(XtraForm frm);
        void SetDefaultNameClass(string classname);
    }
}
