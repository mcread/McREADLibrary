using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlProvider
    {
        ContactInfo SaveProviderContactInfo();
        Contact SaveContactPerson();
        Provider SaveProvider();
        void DisplayProvider(Int32 providerId);
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name);
    }
}
