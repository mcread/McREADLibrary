using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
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
