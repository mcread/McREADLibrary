using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlEntityType
    {
        void SetDefaultNameClass(string classname);
        void RefreshSubsidiaryLookup();
        void ClearEntries();
        void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon);
        void SetCustomerId(int? customerId);
        void ShowDefinedEntity();
        void SetContactId(int ContactId);
        void SetPersonnelId(int PersonnelId);
        void SetProviderId(int ProviderId);
        void SetMemberId(int MemberId);
        void SetBranchId(int BranchId);
        void SetSubsidiaryAccountId(int SubsidiaryAccountId);
        void SetControlBackColor(Color color);
        void EnableNameClass(string nameClass, bool status);
        void ChangeCaption(string caption);
        void SetClientId(int v);
    }
}
