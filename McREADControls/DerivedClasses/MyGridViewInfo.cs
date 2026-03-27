using System;
using System.Drawing;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Columns;
using System.Collections.Generic;
using System.Linq;

namespace Enterprise.Controls.DerivedClasses
{
    public class McGridViewInfo : DevExpress.XtraGrid.Views.Grid.ViewInfo.GridViewInfo
    {
        public McGridViewInfo(DevExpress.XtraGrid.Views.Grid.GridView gridView) : base(gridView) { }

        //public override int CalcRowHeight(Graphics graphics, int rowHandle, int rowVisibleIndex, int min, int level, bool useCache, GridColumnsInfo columns)
        //{
        // //   if (columns != null)
        //     //   return base.CalcRowHeight(graphics, rowHandle, rowVisibleIndex, MinRowHeight, level, useCache, columns);
        //  //else
        //    //    return base.CalcRowHeight(graphics, rowHandle, rowVisibleIndex, level);
        //}

        public override int MinRowHeight
        {
            get
            {
                return base.MinRowHeight - 2;
            }
        }

        Dictionary<GridColumn, int> colHeights = new Dictionary<GridColumn, int>();

        void SetColumnHeight(GridColumn column)
        {
            int colToTextVIndent = ColumnsInfo[column].Bounds.Height - ColumnsInfo[column].CaptionRect.Height;
            View.ColumnPanelRowHeight = colHeights.Max(m => m.Value) + colToTextVIndent;
            colHeights.Clear();
        }

        public override int CalcColumnBestWidth(DevExpress.XtraGrid.Columns.GridColumn column)
        {
            int result = column.Width;
            View.BeginUpdate();
            try
            {
                bool oldValue = View.OptionsView.ShowColumnHeaders;
                View.OptionsView.ShowColumnHeaders = false;
                result = base.CalcColumnBestWidth(column);
                View.OptionsView.ShowColumnHeaders = oldValue;

                Graphics g = GInfo.AddGraphics(null);
                var columnInfo = ColumnsInfo[column];
                if (columnInfo != null)
                {
                    int colToTextHIndent = ColumnsInfo[column].Bounds.Width - ColumnsInfo[column].CaptionRect.Width;
                    if (colHeights.ContainsKey(column))
                        colHeights.Remove(column);
                    List<string> words = column.GetTextCaption().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    List<int> wordLength = new List<int>();
                    foreach (string word in words)
                        wordLength.Add(column.AppearanceHeader.CalcTextSize(g, word, Int32.MaxValue).ToSize().Width);
                    int textWidth = result - colToTextHIndent;
                    result = Math.Max(wordLength.Max(), textWidth) + colToTextHIndent;
                    StringFormat format = new StringFormat();
                    colHeights.Add(column, column.AppearanceHeader.CalcTextSize(g, format, column.GetCaption(), textWidth).ToSize().Height);
                    if (column == View.VisibleColumns[View.VisibleColumns.Count - 1])
                        SetColumnHeight(column);
                }
            }
            finally
            {
                View.EndUpdate();
            }
            return result;
        }
    }
}
