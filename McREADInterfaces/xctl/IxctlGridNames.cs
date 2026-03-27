using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Timekeeping;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlGridNames
    {
        void AppendToSelectedUsers(XPCollection userList);
        void GetSelectedUsers();
        void GetNamesByDeviceDeptId();
        void GetNamesByDepartmentId();
        void FillFromHRIS();
        void UpdateActiveStatus();
        void FillUsersByDeviceDeptId();
        void FillUsersByCompanyId();
        void FillUsersByDepartmentId();
        void FillUsersByDivisionId();
        void FillUsersBySectionId();
        void FillUsersByHostBranchId();
        void FillAllUsers();
        void ReadUsersFromDevice(int machineId);
        void RestoreLayout(string formName, bool isRestoreFromCommon = false);
        void DeleteLayout();
        void SaveLayout(string formName, bool isSaveToCommon = false);
        void SaveAppearanceLayout(bool isSaveToCommon = false);
        void RestoreAppearanceLayout(bool isRestoreFromCommon = false);
        void SavePrintAppearance(bool isSaveToCommon = false);
        void RestorePrintAppearance(bool isRestoreFromCommon = false);
        void RestoreDefaultLayout();
        void UpdateSelectedUserInfo();
        void AppendSelectedUser(int UserId, Session session = null);
        void AppendSelectedUserFromFile(int UserId, Session session = null);
        void UpdateEmployee(Timekeeping_User user);
        void SetGridView();
        void SetExpTileView();
    }
}
