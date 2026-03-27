using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlPOHeader
    {
        bool IsPOHeaderOK();
        PurchaseOrder SavePOHeader(Session session);
        PurchaseOrder SavePOHeader(DataViewRecord record, Session session, bool IsSaveSeries = true);
        void GetNextDocNo();
        void LoadPQHeader();
        void LoadPRHeader();
        void LoadRef(Session session = null);
        bool IsValid();
        void LoadControls(PurchaseOrder po);
        void ClearEntries();
        void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false);
        void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false);
        void ProviderContactLoadData(int providerId);
    }
}
