using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCompany
    {
        ContactInfo SaveCompanyContactInfo();
        Contact SaveContactPerson();
        Company SaveCompany(Personnel loggedPersonnel = null);
        void DisplayCompany(Int32 companyId);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
    }
}
