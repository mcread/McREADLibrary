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
    public interface IxctlNameInfo
    {
        Enterprise.Types.Generated.XPO.Timekeeping.Timekeeping_User SaveAsBiometricUser(int userId);
        Customer SaveAsCustomer(bool IsEdit = false);
        Personnel SaveAsPerson(bool IsEdit = false);
        Provider SaveAsProvider(bool IsEdit = false);
        Contact SaveAsContact(bool IsEdit = false);
        Client SaveAsClient(bool IsEdit = false);
        Member SaveAsMember(bool IsEdit = false);
        Boolean IsNotEmpty();
        void Clear();
        void DisplayName(string lastname, string firstname, string middlename, string suffix, string nickname);
        void DisplayName();
        void LoadControls();
        void DisplayAsContact(Int32 contactId);
        Personnel DisplayAsPerson(Int32 personnelId);
        void DisplayAsBiometricDeviceUser(Int32 BiometricDeviceUsernelId);
        void DisplayAsCustomer(Int32 customerId);
        void DisplayAsProvider(Int32 providerId);
        void DisplayContact();
        void RestoreDefaultLayout();
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
    }
}
