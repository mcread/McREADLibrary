using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;
using System.Collections.Generic;

namespace McREAD.Interfaces
{
    public interface IxctlPRHeader
    {
        PurchaseRequest SavePRHeader(Session session);
        McREAD.Types.GeneratedTypes.XPO.PurchaseRequest SavePRHeader(ref Dictionary<int, XPCustomObject> prDict, Session session);
        void LoadRef();
        void GetNextDocNo();
        void EnableEdit(bool isEnable);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void ResetLayout();
    }
}
