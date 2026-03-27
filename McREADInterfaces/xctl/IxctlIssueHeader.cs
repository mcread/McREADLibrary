using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlIssueHeader
    {
        void LoadWarehouse();
        void LoadSalesPersons();
        void ShowIssueToDialog();
        StockIssuance SaveIssueHeader(bool IsEditOnly = false);
        void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false);
        void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false);
        void LoadRef();
        void LoadIssuanceHeader();
        void ChangeCaptionIssueTo(string caption);
        void ChangeCaptionIssueBy(string caption);
        void ChangeCaptionIssueNo(string caption);
        void ChangeCaptionIssueType(string caption);
        void ChangeCaptionStockLocation(string caption);
        void SaveIssuanceToVoucher(IxctlIssueHeader xctlIssueHeader1, IxctlIssueDetail xctlIssueDetail1);
        void ClearItems();
        bool IsValid();
        void SetDefaultNameClass(string classname);
        void SetDefaultIssueType(int? IssueTypeId = null);
        void GetNextDocNo();
        void LoadStockIssuanceHeaderEntries();
    }
}
