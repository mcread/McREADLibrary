using System;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors;

namespace Enterprise.Controls.Interfaces
{
    public interface IGridView
    {
        bool IsReportLandscape();
        void FontGrow();
        void FontShrink();
        void SetGridFont();

        void SetGridHeaderFont();

        void SetColumnPrintHeaderFont();

        void SetPrintFont();
        void ResetGridView();
        void FontGrow(GridHitInfo hitInfo);
        void FontShrink(GridHitInfo hitInfo);
        void ChangeGridFont(GridHitInfo hitInfo);
        void ChangePrintFont(GridHitInfo hitInfo);
        void SaveAppearance(bool IsSaveToCommon = false);
        void SavePrintAppearance(bool IsSaveToCommon = false);
      //  void SaveLayout(bool IsSaveToCommon = false, string name=null, string folderPath="");
        string SaveLayout(bool IsSaveToCommon = false, string name = null, string viewName = null, string folderPath="");

        void PrintPreview();
        void PrintPreview(XtraForm xfrm);
        void DesignGrid();

        void DesignReport(XtraForm xfrm);
    }


}
