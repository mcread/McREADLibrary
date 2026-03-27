using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraReports.UI;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using DevExpress.LookAndFeel;
//using Enterprise.Controls.InheritedControls;


namespace Enterprise.Controls.Helpers
{
    public class ReportHelper
    {
        private static Dictionary<XRControl, float> cellColumnWidthCollection;
        public static XtraReport InitReport(DevExpress.XtraReports.UI.XtraReport report)
        {
            cellColumnWidthCollection = new Dictionary<XRControl, float>();
            CreateReportDocument(report);
            FillColumnCellWidthCollection(report);
            ApplyNewWidthToReportCells(report);
            CreateReportDocument(report);
            return report;
        }
        public static XtraReport InitReport(Enterprise.Controls.Reports.XtraReport1 report)
        {
            cellColumnWidthCollection = new Dictionary<XRControl, float>();
            FillColumnCellWidthCollection(report);
            ApplyNewWidthToReportCells(report);
            CreateReportDocument(report);

            return report;
        }


        private static void CreateReportDocument(Enterprise.Controls.Reports.XtraReport1 report)
        {
            report.CreateDocument();

        }
        private static void CreateReportDocument(DevExpress.XtraReports.UI.XtraReport report)
        {
            report.CreateDocument();
        }

        private static void ApplyNewWidthToReportCells(XtraReport report)
        {
            IEnumerable<XRTableCell> cells = report.AllControls<XRTableCell>();
            foreach (XRTableCell c in cells)
            {
                //  c.WidthF = (float)cellColumnWidthCollection[c];
            }
        }
        private static void FillColumnCellWidthCollection(XtraReport report)
        {
            foreach (PSPage page in report.Pages)
            {
                NestedBrickIterator iterator = new NestedBrickIterator(page.InnerBricks);
                while (iterator.MoveNext())
                {

                    if (iterator.CurrentBrick is VisualBrick && ((VisualBrick)iterator.CurrentBrick).BrickOwner is XRTableCell)
                    {

                        string text = ((VisualBrick)iterator.CurrentBrick).Text;
                        XRTableCell cell = ((VisualBrick)iterator.CurrentBrick).BrickOwner as XRTableCell;
                        float actualWidth = report.PrintingSystem.Graph.MeasureString(text).Width;

                        switch (report.ReportUnit)
                        {
                            case DevExpress.XtraReports.UI.ReportUnit.HundredthsOfAnInch:
                                actualWidth = GraphicsUnitConverter.Convert(actualWidth, GraphicsUnit.Document, GraphicsUnit.Inch) * 100;
                                break;
                            case DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter:
                                actualWidth = GraphicsUnitConverter.Convert(actualWidth, GraphicsUnit.Document, GraphicsUnit.Millimeter) * 10;
                                break;
                        }

                        if (!cellColumnWidthCollection.ContainsKey(cell))
                        {
                            cellColumnWidthCollection.Add(cell, actualWidth);
                        }
                        else
                        {
                            float value = cellColumnWidthCollection[cell];
                            if (actualWidth > value)
                            {
                                cellColumnWidthCollection[cell] = actualWidth;
                            }
                        }

                    }

                }
            }
        }

        public static bool RestoreReportLayout(ref Enterprise.Controls.Reports.XtraReport1 rpt, string name, string HomeFolder = null)
        {
            bool retVal = false;

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + ".repx";

            string filepath2 = filepath1;

            if (HomeFolder != null)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + ".repx";

            if (System.IO.File.Exists(filepath2))
            {
                rpt.LoadLayoutFromXml(filepath2);
                retVal = true;
            }
            else
            {
                if (System.IO.File.Exists(filepath1))
                {
                    rpt.LoadLayoutFromXml(filepath1);
                    retVal = true;
                }
            }
            return retVal;
        }


        public static void PrintAcrossThenDown(GridControl grid, GridView view, string documentName)
        {
            PrintingSystem ps = new PrintingSystem();
            PrintableComponentLink link;
            List<PrintableComponentLink> links = new List<PrintableComponentLink>();

            // Get page settings (adjust margins/orientation if needed)
            PageSettings pageSettings = new PageSettings { Landscape = true };
            Margins margins = new Margins(50, 50, 50, 50); // Example margins

            // Split columns into groups that fit the page width
            List<List<GridColumn>> columnGroups = SplitColumnsIntoPageGroups(view, pageSettings, margins);

            foreach (var columnGroup in columnGroups)
            {
                // Create a temporary GridView with the current column group
                GridView tempView = CloneGridViewWithColumns(view, columnGroup);
                UserLookAndFeel usr = new UserLookAndFeel(view);
                // Create a PrintableComponentLink for the temporary GridView
                link = new PrintableComponentLink(ps)
                {
                    Component = grid,
                   // RtfReportHeader = (links.Count == 0), // Print header only on the first page
                    PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter,
                    Landscape = pageSettings.Landscape,
                    Margins = margins
                };
                //link.Component = grid;
                link.CreateDocument(ps);
                link.ShowRibbonPreviewDialog(usr);
                links.Add(link);
            }

            // Show print preview
            ps.SetCommandVisibility(PrintingSystemCommand.File, CommandVisibility.None);
            // ps.ShowPreviewDialog();
          
        }

        private static List<List<GridColumn>> SplitColumnsIntoPageGroups(GridView view, PageSettings pageSettings, Margins margins)
        {
            List<List<GridColumn>> columnGroups = new List<List<GridColumn>>();
            List<GridColumn> currentGroup = new List<GridColumn>();
            float currentWidth = 0;

            // Calculate available page width (adjust based on DPI/units)
            float pageWidth = pageSettings.Landscape ? pageSettings.Bounds.Height : pageSettings.Bounds.Width;
            float availableWidth = pageWidth - margins.Left - margins.Right;

            foreach (GridColumn column in view.Columns)
            {
                if (column.Visible)
                {
                    float columnWidth = column.Width; // Convert units if necessary
                    if (currentWidth + columnWidth > availableWidth)
                    {
                        columnGroups.Add(currentGroup);
                        currentGroup = new List<GridColumn>();
                        currentWidth = 0;
                    }
                    currentGroup.Add(column);
                    currentWidth += columnWidth;
                }
            }

            if (currentGroup.Count > 0)
                columnGroups.Add(currentGroup);

            return columnGroups;
        }

        private static GridView CloneGridViewWithColumns(GridView source, List<GridColumn> columns)
        {
            GridView tempView = new GridView();
            tempView.OptionsView.ShowAutoFilterRow = source.OptionsView.ShowAutoFilterRow;
            tempView.OptionsPrint.UsePrintStyles = source.OptionsPrint.UsePrintStyles;

            // Clone columns
            foreach (GridColumn col in columns)
            {
                GridColumn newCol = new GridColumn();
                newCol.FieldName = col.FieldName;
                newCol.Caption = col.Caption;
                newCol.Visible = true;
                newCol.Width = col.Width;
                tempView.Columns.Add(newCol);
            }

            return tempView;
        }


    }



}
