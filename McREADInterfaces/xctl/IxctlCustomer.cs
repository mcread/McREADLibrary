using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCustomer
    {
        ContactInfo SaveCustomerContactInfo();
        Contact SaveContactPerson();
        Customer SaveCustomer(Personnel loggedPersonnel = null, bool IsEdit = false);
        void DisplayCustomer(Int32 customerId);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
    }
}
