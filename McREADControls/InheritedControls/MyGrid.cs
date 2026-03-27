using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using DevExpress.XtraGrid;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using DevExpress.XtraGrid.Columns;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Interfaces;

namespace Enterprise.Controls.InheritedControls
{
    [ToolboxItem(true)]
    public class GridControl : DevExpress.XtraGrid.GridControl
    {


        

        public int GridViewWidth
    {
        get;
        set;
    }
    protected override BaseView CreateDefaultView()
        {
            return CreateView("GridView");
        }

        protected override void RegisterAvailableViewsCore(InfoCollection collection)
        {
            base.RegisterAvailableViewsCore(collection);
            collection.Add(new GridViewInfoRegistrator());
        }
    }


    public class GridViewInfoRegistrator : GridInfoRegistrator
    {
        public override string ViewName => "GridView";

        public override BaseView CreateView(DevExpress.XtraGrid.GridControl grid) { return new Enterprise.Controls.InheritedControls.GridView(grid as GridControl); }


        public override BaseViewInfo CreateViewInfo(BaseView view)
        {
            return new Enterprise.Controls.InheritedControls.GridViewInfo(view as GridView);
        }

        public override BaseViewHandler CreateHandler(BaseView view)
        {
            return new Enterprise.Controls.InheritedControls.GridViewHandler(view as GridView);
        }

        public override BaseViewPainter CreatePainter(BaseView view)
        {
            return new GridViewPainter(view as GridView);
        }
    }

    public class GridView : DevExpress.XtraGrid.Views.Grid.GridView, IGridView
    {
        bool IsLayoutChanged = false;

        string reportName;

        public string ReportName
        {
            get { return reportName; }
            set
            {
                reportName = value;
            }
        }


        public string ViewTitle
        { get; set; }

        public string ViewSubTitle
        {
            get; set;
        }

        public bool IsLandscape
        {
            get;
            set;
        }

        public GridView()
        {
        }

        public GridView(DevExpress.XtraGrid.GridControl grid) : base(grid)
        {
        }


        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // McGridView
            // 
            this.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.GridView1_PopupMenuShowing);
            this.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.GridView_CustomColumnDisplayText);
            this.LayoutUpgrade += new DevExpress.Utils.LayoutUpgradeEventHandler(this.GridView_LayoutUpgrade);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }


        protected override string ViewName => "GridView";


        public int GridViewVisibleWidth
        {
            get;
            set;
        }
        public int GetGridViewVisibleWidth() // Enterprise.Controls.InheritedControls.GridView grid)
        {
            //IEnumerable<Enterprise.Controls.InheritedControls.GridColumn> columns = grid.Columns;// erprise.Controls.InheritedControls.GridView>().SelectMany(view => view.Columns.OfType<Enterprise.Controls.InheritedControls.GridColumn>());
            int gridWidth = 0;
            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in this.Columns)
            {
                if (gridColumn.Visible)
                    gridWidth += gridColumn.Width;
            }

            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in this.Columns)
            {
                var rate = (decimal)gridColumn.Width / (decimal)gridWidth;
                if (gridColumn.Visible)
                    gridColumn.ColumnWidthRate = rate;
            }
            this.GridViewVisibleWidth = gridWidth;
            return gridWidth;
        }

        protected override DevExpress.XtraGrid.Columns.GridColumnCollection CreateColumnCollection()
        {

            return new GridColumnCollection(this);

        }

        #region IGridView

        public bool IsReportLandscape()
        {
            return this.IsLandscape;
        }

        public void FontGrow()
        {
            this.GridFontGrowOrShrink();
        }
        public void FontShrink()
        {
            this.GridFontGrowOrShrink(false);
        }

        public void SetGridHeaderFont()
        {
            this.SetHeaderFont();
        }

        public void SetColumnPrintHeaderFont()
        {
            this.SetPrintHeaderFont();
        }

        public void SetGridFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetFont(fontDlg.Font);
        }
        public void SetHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetFont(fontDlg.Font);
            this.GridHeaderSetFontColor(fontDlg.Color);
        }
        public void SetPrintHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetPrintFont(fontDlg.Font);
        }
        public void SetPrintFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.AppearancePrint.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowColor = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetPrintFont(fontDlg.Font);
            this.GridSetPrintFontColor(fontDlg.Color);

           // this.GridSetFontColor(hitInfo, fontDlg.Color);

        }
        public void FontGrow(GridHitInfo hitInfo)
        {
            this.GridFontGrowOrShrink(hitInfo);
        }
        public void FontShrink(GridHitInfo hitInfo)
        {
            this.GridFontGrowOrShrink(hitInfo, false);
        }
        public void ChangeGridFont(GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;

            if (hitInfo.InColumnPanel)
                fontDlg.Font = this.Appearance.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = this.Appearance.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = this.AppearancePrint.GroupRow.Font;

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowColor = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            ///this.GridSetFont(fontDlg.Font);
            this.GridSetFont(hitInfo, fontDlg.Font);
            this.GridSetFontColor(hitInfo, fontDlg.Color);

            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        }
        public void ChangePrintFont(GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            if (hitInfo.InColumnPanel)
                fontDlg.Font = this.Appearance.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = this.Appearance.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = this.Appearance.GroupRow.Font;

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetFont(hitInfo, fontDlg.Font, false);
            this.GridSetFontColor(hitInfo, fontDlg.Color, false);

            //this.GridSetPrintFont(fontDlg.Font);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        }
        public void ResetGridView()
        {
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.Name, this, true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public string SaveLayout(bool IsSaveToCommon = false)
        {
          return  McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void RestoreLayout(bool IsRestoreFromCommon =false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void SaveAppearance(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void SavePrintAppearance(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void PrintPreview()
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;
            report.Landscape = this.IsReportLandscape();
            bool IsSuccess = false;
            if (this.ReportName != null)
                IsSuccess = ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            if (!IsSuccess)
                ReportHelper.InitReport(report);
            //OpenFileDialog dlg = new OpenFileDialog();
            //dlg.DefaultExt = "repx";
            //dlg.ShowDialog();

            //if (dlg.FileName != null)
            //    report.LoadLayout(dlg.FileName);
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
            //ReportDesignTool designTool = new ReportDesignTool(report);
            //designTool.ShowDesignerDialog();
            //McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report);
        }
        public void PrintPreview(XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;

            bool IsSuccess = false;
            if (this.ReportName != null)
                IsSuccess = ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (!IsSuccess)
                ReportHelper.InitReport(report);

            //OpenFileDialog dlg = new OpenFileDialog();
            //dlg.DefaultExt = "repx";
            //dlg.ShowDialog();

            //if (dlg.FileName != null)
            //    report.LoadLayout(dlg.FileName);
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(report);
            designTool.ShowDesignerDialog();
            //McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report);

        }
        public void DesignReport()
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;

            bool IsSuccess = false;
            if (this.ReportName != null)
                IsSuccess = ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (!IsSuccess)
                ReportHelper.InitReport(report);            //ReportPrintTool printTool = new ReportPrintTool(report);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(report);
            designTool.ShowDesignerDialog();
            if (this.ReportName != null)
                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void DesignReport(XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;

            bool IsSuccess = false;
           
            if (this.ReportName != null)
                IsSuccess = ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          
            if (!IsSuccess)
                ReportHelper.InitReport(report);
            //ReportPrintTool printTool = new ReportPrintTool(report);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(report);
            designTool.ShowDesignerDialog();
            if (this.ReportName != null)
                McREAD.Utilities.CFunctions.SaveReportLayout(this.ReportName, report, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        public void DesignGrid()
        {
            MyGridControlDesigner myDesigner = new MyGridControlDesigner(GridControl);
            myDesigner.LevelDesignerVisible = true;
            myDesigner.Selector.AllowDesignerButton = true;
            myDesigner.ShowDesigner(null, null);
        }
        #endregion


        private void GridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Value == typeof(Decimal))
            {
                //if (e.Column.FieldName == "Debit" || e.Column.FieldName == "Credit")
                //{
                if (Convert.ToDecimal(e.Value) == 0)
                {
                    e.DisplayText = "-";
                }
                //}
            }
        }

        private void GridView_LayoutUpgrade(object sender, DevExpress.Utils.LayoutUpgradeEventArgs e)
        {
            IsLayoutChanged = true;
        }
        private void GridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Column)
            {
                e.Menu.Items.Add(new DevExpress.Utils.Menu.DXMenuItem("Fix", handler) { Tag = e.HitInfo.Column });
            }
        }

        private void handler(object sender, EventArgs e)
        {
            GridColumn column = (sender as DXMenuItem).Tag as GridColumn;
            if (column != null)
            {
                switch (column.Fixed)
                {
                    case FixedStyle.None:
                        column.Fixed = FixedStyle.Left;
                        break;
                    case FixedStyle.Left:
                        column.Fixed = FixedStyle.None;
                        break;
                    default:
                        break;
                }
            }
        }

        public void SaveLayout(bool IsSaveToCommon = false, string name = null)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        public void SaveLayout(bool IsSaveToCommon = false, string name = null, string folderPath = "")
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon, FolderPath: folderPath);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

       string IGridView.SaveLayout(bool IsSaveToCommon, string name, string viewName, string folderPath)
        {
            throw new NotImplementedException();
        }
    }

    public class GridViewInfo : DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo
    {
        public GridViewInfo(DevExpress.XtraGrid.Views.Grid.GridView view) : base(view)
        {
        }
    }

    public class GridViewHandler : DevExpress.XtraGrid.Views.Grid.Handler.GridHandler
    {
        public GridViewHandler(DevExpress.XtraGrid.Views.Grid.GridView view) : base(view)
        {
        }
    }

    public class GridViewPainter : DevExpress.XtraGrid.Views.Grid.Drawing.GridPainter
    {
        public GridViewPainter(DevExpress.XtraGrid.Views.Grid.GridView view) : base(view)
        {
        }
    }

  


}
