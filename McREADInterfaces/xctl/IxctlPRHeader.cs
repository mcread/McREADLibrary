using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using System.Collections.Generic;

namespace McREAD.Interfaces
{
    public interface IxctlPRHeader
    {
        PurchaseRequest SavePRHeader(Session session);
        Enterprise.Types.GeneratedTypes.XPO.PurchaseRequest SavePRHeader(ref Dictionary<int, XPCustomObject> prDict, Session session);
        void LoadRef();
        void GetNextDocNo();
        void EnableEdit(bool isEnable);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void ResetLayout();
    }
}
