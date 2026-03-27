using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Reports
{

    public class DynamicReport : XtraReport
    {
        private DataTable _dataTable;
        private Dictionary<string, float> _columnWidths;
        private List<List<string>> _columnGroups;

        public DynamicReport(DataTable dataTable, List<List<string>> columnGroups)
        {
            _dataTable = dataTable;
            _columnWidths = new Dictionary<string, float>();
            _columnGroups = columnGroups;

            CreateDynamicReport();
        }

        private void CreateDynamicReport()
        {
            this.DataSource = _dataTable;

            this.Bands.AddRange(new Band[]
            {
            new ReportHeaderBand(),
            new PageHeaderBand(),
            new DetailBand(),
            new PageFooterBand(),
            new ReportFooterBand()
            });

            // Set band heights
            Bands[BandKind.PageHeader].HeightF = 60;  // Larger height for headers and group labels
            Bands[BandKind.Detail].HeightF = 25;
            Bands[BandKind.PageFooter].HeightF = 30;
            Bands[BandKind.ReportFooter].HeightF = 30;

            AddGroupHeaders();  // Add dynamic group headers
            AddTableColumns();  // Add columns and totals
        }

        private void AddGroupHeaders()
        {
            float currentX = 0;

            foreach (var group in _columnGroups)
            {
                string groupName = string.Join(" + ", group) + " Group";
                float groupWidth = CalculateGroupWidth(group);

                // Create a label for the group header
                XRLabel groupLabel = new XRLabel
                {
                    Text = groupName,
                    WidthF = groupWidth,
                    HeightF = 30,
                    Borders = DevExpress.XtraPrinting.BorderSide.All,
                    BackColor = Color.LightBlue,
                    TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
                    LocationF = new PointF(currentX, 0) // Positioning in the header
                };
                Bands[BandKind.PageHeader].Controls.Add(groupLabel);

                // Shift the X position for the next group
                currentX += groupWidth;
            }
        }

        private void AddTableColumns()
        {
            float currentX = 0;

            // Add each column to the header and detail bands
            foreach (DataColumn column in _dataTable.Columns)
            {
                float columnWidth = CalculateOptimalWidth(column.ColumnName, column.DataType, 100);
                _columnWidths[column.ColumnName] = columnWidth;

                AddColumnToBand(column.ColumnName, BandKind.PageHeader, columnWidth, currentX, true);
                AddColumnToBand(column.ColumnName, BandKind.Detail, columnWidth, currentX);

                if (IsNumericType(column.DataType))
                {
                    AddRunningTotal(column.ColumnName, BandKind.PageFooter, columnWidth, currentX);
                    AddRunningTotal(column.ColumnName, BandKind.ReportFooter, columnWidth, currentX, true);
                }

                currentX += columnWidth;
            }
        }

        private void AddColumnToBand(string columnName, BandKind bandKind, float width, float xPosition, bool isHeader = false)
        {
            XRLabel label = new XRLabel
            {
                WidthF = width,
                HeightF = 25,
                LocationF = new PointF(xPosition, 0),
                Borders = DevExpress.XtraPrinting.BorderSide.All,
                TextAlignment = isHeader ? DevExpress.XtraPrinting.TextAlignment.MiddleCenter : DevExpress.XtraPrinting.TextAlignment.MiddleLeft,
                BackColor = isHeader ? Color.LightGray : Color.Transparent,
                 Text = isHeader ? columnName : string.Empty
            };

            label.ExpressionBindings.Add(!isHeader ? new ExpressionBinding("BeforePrint", "Text", $"[{columnName}]") : null);

            
            Bands[bandKind].Controls.Add(label);
        }

        private void AddRunningTotal(string columnName, BandKind bandKind, float width, float xPosition, bool isGrandTotal = false)
        {
            XRLabel totalLabel = new XRLabel
            {
                WidthF = width,
                HeightF = 25,
                LocationF = new PointF(xPosition, 0),
                Borders = DevExpress.XtraPrinting.BorderSide.All,
                TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
            };

            XRSummary summary = new XRSummary
            {
                Running = isGrandTotal ? SummaryRunning.Report : SummaryRunning.Page,
                Func = SummaryFunc.Sum,
                FormatString = "{0:n2}"
            };
            totalLabel.Summary = summary;
            totalLabel.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{columnName}]"));

            Bands[bandKind].Controls.Add(totalLabel);
        }

        private float CalculateGroupWidth(List<string> group)
        {
            float totalWidth = 0;
            foreach (string columnName in group)
            {
                if (_columnWidths.ContainsKey(columnName))
                {
                    totalWidth += _columnWidths[columnName];
                }
            }
            return totalWidth + 10; // Add padding
        }

        private float CalculateOptimalWidth(string columnName, Type columnType, float defaultWidth)
        {
            using (Graphics g = Graphics.FromImage(new Bitmap(1, 1)))
            {
                float maxWidth = 0;
                SizeF headerSize = g.MeasureString(columnName, new Font("Arial", 10));
                maxWidth = Math.Max(maxWidth, headerSize.Width);

                foreach (DataRow row in _dataTable.Rows)
                {
                    string content = row[columnName]?.ToString() ?? string.Empty;
                    SizeF contentSize = g.MeasureString(content, new Font("Arial", 10));
                    maxWidth = Math.Max(maxWidth, contentSize.Width);
                }

                return Math.Max(maxWidth + 10, defaultWidth); // Add padding
            }
        }

        private bool IsNumericType(Type type)
        {
            return type == typeof(int) || type == typeof(float) ||
                   type == typeof(double) || type == typeof(decimal);
        }
    }
}
