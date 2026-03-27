using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlContactInfo
    {
        ContactInfo SaveContactInfo(int? customerId = null, int? providerId = null);
        void DisplayContactInfo(Int32 contactInfoId);
        void DisplayContactInfo(ContactInfo contactInfo);
        void DisplayContactInfo();
        void LoadRefs();
        void LoadProvinces();
        void LoadCityTowns();
        void LoadBarangays();
        void Clear();
        void RestoreLayout(XtraForm frm);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
        void RestoreDefaultLayout();
        void ResetLayout();
    }
}
