using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlSalesFooter
    {
        void SetVATExemptSales(decimal amount);
        void RestoreLayout(string nameSpace);
        void SaveLayout(string nameSpace);
        void ClearEntries();
        void GetAmountTendered();
        void DisableTendered();
        void EnableTendered();
        void HideTendered();
        void ShowTendered();
        void HideChange();
        void ShowChange();
        void DisableChange();
        void EnableChange();
        bool IsValid();
    }
}
