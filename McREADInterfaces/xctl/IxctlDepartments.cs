using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlDepartments
    {
        void FillDepartmentNames(bool IsActiveOnly = true, bool VisibleOnly = true);
        void LoadEmployees();
        void GetSelectedDepartments();
        void RestoreLayout();
        void RestoreLayout(string parentName, bool isRestoreFromCommon = false);
        void DeleteLayout();
        void SaveLayout(string formName, bool isSaveToCommon = false);
        void SaveLayout(string parentName);
        void RestoreAppearanceLayout();
        void SavePrintAppearance();
        void RestorePrintAppearance();
        void RestoreDefaultLayout();
        void SaveAppearanceLayout();
    }
}
