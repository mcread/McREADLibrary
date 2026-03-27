using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
