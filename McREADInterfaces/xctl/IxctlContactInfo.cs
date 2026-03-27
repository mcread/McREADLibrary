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
