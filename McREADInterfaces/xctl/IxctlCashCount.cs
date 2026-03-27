using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCashCount
    {
        void AllowCustomization(bool state);
        void LoadRef();
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name);
        void Save(CashRegister cashRegister);
        void LoadValues(CashCount count);
        void ResetValues();
        void HideSpinEdits(bool status);
        void ChangeTotalAmountCaption(string caption);
        void SetTotalExpectedAmount(decimal amount);
    }
}
