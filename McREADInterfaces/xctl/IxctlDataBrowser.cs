using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlDataBrowser
    {
        void RestoreLayoutFromXML(string parentName, bool IsRestoreFromCommon = false, string folderPath = "", string filePath = "");
        void SaveChartLayout();
        void ResetChartLayout();
        void LoadChartLayout();
        void SaveLayoutToXML(string viewName, bool IsSaveToCommon = false, string folderPath = "");
        void HideEmptyColumns();
        void LoadXpDataViewData(string ViewName = "", bool IsLoadProperties = false);
    }
}
