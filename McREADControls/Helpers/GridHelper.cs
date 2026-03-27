using DevExpress.CodeParser;
using DevExpress.Data.ChartDataSources;
using DevExpress.Data.PivotGrid;
using DevExpress.DataProcessing.InMemoryDataProcessor;
using DevExpress.Utils;
using DevExpress.Utils.Gesture;
using DevExpress.Utils.Menu;
using DevExpress.Utils.Win;
using DevExpress.Xpo;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Popup;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Editors;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraGrid.Menu;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.Design.ParameterEditor;
using DevExpress.XtraReports.UI;
using DevExpress.XtraRichEdit.Import.Doc;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Interfaces;
using McREAD.Utilities;
using McREAD.Utilities.Helpers;
using Microsoft.Office.Interop.Excel;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
//using System.Data.Entity.Infrastructure;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using Application = System.Windows.Forms.Application;
using DataTable = System.Data.DataTable;
using Font = System.Drawing.Font;
using Point = System.Drawing.Point;
using PopupMenuShowingEventArgs = DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs;

//using DevExpress.XtraGrid;
//using Enterprise.Controls.InheritedControls;


namespace Enterprise.Controls.Helpers
{
    public static class GridHelper
    {
        #region "PivotGrid Helper"
        public static void HideEmptyValues(bool isColumn, PivotCustomFieldValueCellsEventArgs e)
        {
            for (int i = e.GetCellCount(isColumn) - 1; i >= 0; i--)
            {
                FieldValueCell cell = e.GetCell(isColumn, i);
                if (cell == null) continue;
                if (cell.EndLevel == e.GetLevelCount(isColumn) - 1)
                {
                    if (IsValueEmpty(isColumn, cell.MaxIndex, e))
                    {
                        e.Remove(cell);
                    }
                }
            }
        }

        public static bool IsValueEmpty(bool isColumn, int valueIndex, PivotCustomFieldValueCellsEventArgs e)
        {
            if (isColumn)
                return IsCollumnEmpty(valueIndex, e);
            else
                return IsRowEmpty(valueIndex, e);
        }

        public static bool IsRowEmpty(int rowIndex, PivotCustomFieldValueCellsEventArgs e)
        {
            for (int j = 0; j < e.ColumnCount; j++)
            {
                decimal value = Convert.ToDecimal(e.GetCellValue(j, rowIndex));
                if (value != 0)
                    return false;
            }
            return true;
        }


        public static bool IsCollumnEmpty(int columnIndex, PivotCustomFieldValueCellsEventArgs e)
        {

            for (int j = 0; j < e.RowCount; j++)
            {
                decimal value = Convert.ToDecimal(e.GetCellValue(columnIndex, j));
                if (value != 0)
                    return false;
            }
            return true;
        }

        public static void GridSetFont(this McPivotGridControl mcPivotGridControl1, Font font)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {

                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                mcPivotGridControl1.Appearance.FieldHeader.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.FieldValue.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FieldValueGrandTotal.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FieldValueTotal.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FilterHeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.GrandTotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.HeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.TotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.SelectedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.CustomTotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetFontColor(this McPivotGridControl mcPivotGridControl1, Color fontColor)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {

                mcPivotGridControl1.Appearance.FieldHeader.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.FieldValue.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.FieldValueGrandTotal.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.FieldValueTotal.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.FilterHeaderArea.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.FocusedCell.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.HeaderArea.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.GrandTotalCell.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.TotalCell.ForeColor = fontColor;
                mcPivotGridControl1.Appearance.SelectedCell.ForeColor = fontColor;



            }
        }

        public static void GridHeaderSetFont(this McPivotGridControl mcPivotGridControl1, Font font)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {

                float currentHeaderSize = font.Size;
                // float currentRowSize = font.Size;
                //  float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                // Font rowFont = font;
                // Font focusedFont = font;

                mcPivotGridControl1.Appearance.FieldHeader.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   mcPivotGridControl1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // mcPivotGridControl1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // mcPivotGridControl1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // mcPivotGridControl1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridHeaderSetFontColor(this McPivotGridControl mcPivotGridControl1, Color fontColor)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {
                mcPivotGridControl1.Appearance.FieldHeader.ForeColor = fontColor;
            }
        }

        public static void GridHeaderSetPrintFont(this McPivotGridControl mcPivotGridControl1, Font font)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {
                float currentHeaderSize = font.Size;
                // float currentRowSize = font.Size;
                //  float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                // Font rowFont = font;
                // Font focusedFont = font;

                mcPivotGridControl1.AppearancePrint.FieldHeader.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   mcPivotGridControl1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridHeaderSetPrintFontColor(this McPivotGridControl mcPivotGridControl1, Color fontColor)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {



                mcPivotGridControl1.AppearancePrint.FieldHeader.ForeColor = fontColor;
                // mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // mcPivotGridControl1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   mcPivotGridControl1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   mcPivotGridControl1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetPrintFont(this McPivotGridControl mcPivotGridControl1, Font font)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {
                mcPivotGridControl1.AppearancePrint.FieldHeader.Font = font;// new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValue.Font = font;// new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //mcPivotGridControl1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValueGrandTotal.Font = font;// new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //mcPivotGridControl1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.CustomTotalCell.Font = font; // new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValueTotal.Font = font;// new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.GrandTotalCell.Font = font;// new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.TotalCell.Font = font;// new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }
        public static void GridSetPrintFontColor(this McPivotGridControl mcPivotGridControl1, Color foreColor)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {
                mcPivotGridControl1.AppearancePrint.FieldHeader.ForeColor = foreColor;// new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValue.ForeColor = foreColor;// new ForeColor(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //mcPivotGridControl1.AppearancePrint.FocusedRow.ForeColor = new ForeColor(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValueGrandTotal.ForeColor = foreColor;// new ForeColor(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //mcPivotGridControl1.AppearancePrint.GroupPanel.ForeColor = new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.CustomTotalCell.ForeColor = foreColor;//new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.FieldValueTotal.ForeColor = foreColor;// new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.GrandTotalCell.ForeColor = foreColor;// new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.AppearancePrint.TotalCell.ForeColor = foreColor;// new ForeColor(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);


            }
        }

        //public static void GridSetFont(this McPivotGridControl mcPivotGridControl1, GridHitInfo hitInfo, Font font, bool IsAppearance = true)
        //{
        //    if (mcPivotGridControl1 is McPivotGridControl)
        //    {
        //        // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
        //        if (IsAppearance)
        //        {
        //            float currentFontSize = font.Size;

        //            if (hitInfo.InColumnPanel)
        //            {
        //                mcPivotGridControl1.Appearance.HeaderPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }

        //            if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.Appearance.Row.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //                mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //            //if (hitInfo.InRowCell)
        //            //{
        //            //    mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            //   // mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            //}
        //            if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
        //                mcPivotGridControl1.Appearance.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

        //        }
        //        else //if Print Appearance
        //        {
        //            float currentFontSize = font.Size;

        //            if (hitInfo.InColumnPanel)
        //                mcPivotGridControl1.AppearancePrint.HeaderPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.AppearancePrint.Row.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //                // mcPivotGridControl1.AppearancePrint.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //            if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.AppearancePrint.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //                mcPivotGridControl1.AppearancePrint.GroupFooter.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }

        //            if (hitInfo.HitTest == GridHitTest.Footer)
        //            {
        //                mcPivotGridControl1.AppearancePrint.FooterPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

        //            }

        //        }
        //    }
        //}

        //public static void GridSetFontColor(this McPivotGridControl mcPivotGridControl1, GridHitInfo hitInfo, Color fontColor, bool IsAppearance = true)
        //{
        //    if (mcPivotGridControl1 is McPivotGridControl)
        //    {
        //        // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
        //        if (IsAppearance)
        //        {
        //            // float currentFontSize = font.Size;

        //            if (hitInfo.InColumnPanel)
        //            {
        //                mcPivotGridControl1.Appearance.HeaderPanel.ForeColor = fontColor;
        //            }

        //            if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.Appearance.Row.ForeColor = fontColor;
        //                // mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //            //if (hitInfo.InRowCell)
        //            //{
        //            //    mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            //   // mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            //}
        //            if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
        //                mcPivotGridControl1.Appearance.GroupRow.ForeColor = fontColor;

        //        }
        //        else //if Print Appearance
        //        {

        //            if (hitInfo.InColumnPanel)
        //                mcPivotGridControl1.AppearancePrint.HeaderPanel.ForeColor = fontColor;

        //            if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.AppearancePrint.Row.ForeColor = fontColor;
        //                // mcPivotGridControl1.AppearancePrint.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //            }
        //            if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
        //            {
        //                mcPivotGridControl1.AppearancePrint.GroupRow.ForeColor = fontColor;
        //                mcPivotGridControl1.AppearancePrint.GroupFooter.ForeColor = fontColor;
        //            }

        //            if (hitInfo.HitTest == GridHitTest.Footer)
        //            {
        //                mcPivotGridControl1.AppearancePrint.FooterPanel.ForeColor = fontColor;

        //            }

        //        }
        //    }
        //}

        public static void GridFontGrowOrShrink(this McPivotGridControl mcPivotGridControl1, bool IsGrow = true)
        {
            if (mcPivotGridControl1 is McPivotGridControl)
            {

                float currentHeaderSize = mcPivotGridControl1.Appearance.HeaderArea.Font.Size;
                float currentRowSize = mcPivotGridControl1.Appearance.Cell.Font.Size;
                float currentFocusedRowSize = mcPivotGridControl1.Appearance.Cell.Font.Size;

                if (IsGrow)
                {
                    currentRowSize += 1.0F;
                    currentHeaderSize += 1.0F;
                    currentFocusedRowSize += 1.0F;
                }
                else
                {
                    currentRowSize -= 1.0F;
                    currentHeaderSize -= 1.0F;
                    currentFocusedRowSize -= 1.0F;
                }

                Font headerFont = mcPivotGridControl1.Appearance.HeaderArea.Font;
                Font rowFont = mcPivotGridControl1.Appearance.Cell.Font;
                Font focusedFont = mcPivotGridControl1.Appearance.Cell.Font;


                mcPivotGridControl1.Appearance.FieldHeader.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.FieldValue.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FieldValueGrandTotal.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FieldValueTotal.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FilterHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.FocusedCell.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.GrandTotalCell.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.HeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                mcPivotGridControl1.Appearance.TotalCell.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.SelectedCell.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                mcPivotGridControl1.Appearance.CustomTotalCell.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);

            }
        }

        //public static void GridFontGrowOrShrink(this McGridView mcPivotGridControl1, bool IsGrow = true)
        //{
        //    if (mcPivotGridControl1 is McGridView)
        //    {

        //        float currentHeaderSize = mcPivotGridControl1.Appearance.HeaderPanel.Font.Size;
        //        float currentRowSize = mcPivotGridControl1.Appearance.Row.Font.Size;
        //        float currentFocusedRowSize = mcPivotGridControl1.Appearance.FocusedRow.Font.Size;

        //        if (IsGrow)
        //        {
        //            currentRowSize += 1.0F;
        //            currentHeaderSize += 1.0F;
        //            currentFocusedRowSize += 1.0F;
        //        }
        //        else
        //        {
        //            currentRowSize -= 1.0F;
        //            currentHeaderSize -= 1.0F;
        //            currentFocusedRowSize -= 1.0F;
        //        }

        //        Font headerFont = mcPivotGridControl1.Appearance.HeaderPanel.Font;
        //        Font rowFont = mcPivotGridControl1.Appearance.Row.Font;
        //        Font focusedFont = mcPivotGridControl1.Appearance.FocusedRow.Font;


        //        mcPivotGridControl1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        mcPivotGridControl1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        mcPivotGridControl1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //        mcPivotGridControl1.AppearancePrint.GroupRow.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

        //    }
        //}

        //public static void GridFontGrowOrShrink(this McPivotGridControl mcPivotGridControl1, GridHitInfo hitInfo, bool IsGrow = true)
        //{
        //    if (mcPivotGridControl1 is McPivotGridControl)
        //    {

        //        float currentHeaderSize = mcPivotGridControl1.Appearance.HeaderPanel.Font.Size;
        //        float currentRowSize = mcPivotGridControl1.Appearance.Row.Font.Size;
        //        float currentFocusedRowSize = mcPivotGridControl1.Appearance.FocusedRow.Font.Size;
        //        float currentGroupRowSize = mcPivotGridControl1.Appearance.GroupRow.Font.Size;


        //        if (IsGrow)
        //        {
        //            currentRowSize += 1.0F;
        //            currentHeaderSize += 1.0F;
        //            currentFocusedRowSize += 1.0F;
        //            currentGroupRowSize += 1.0F;
        //        }
        //        else
        //        {
        //            currentRowSize -= 1.0F;
        //            currentHeaderSize -= 1.0F;
        //            currentFocusedRowSize -= 1.0F;
        //            currentGroupRowSize -= 1.0F;
        //        }

        //        Font headerFont = mcPivotGridControl1.Appearance.HeaderPanel.Font;
        //        Font rowFont = mcPivotGridControl1.Appearance.Row.Font;
        //        Font focusedRowFont = mcPivotGridControl1.Appearance.FocusedRow.Font;
        //        Font GroupRowFont = mcPivotGridControl1.Appearance.GroupRow.Font;

        //        if (hitInfo.InColumnPanel)
        //            mcPivotGridControl1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
        //        if (hitInfo.InRowCell || hitInfo.InRow)
        //        {
        //            mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //            mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        }
        //        if (hitInfo.InGroupRow)
        //        {
        //            mcPivotGridControl1.Appearance.GroupRow.Font = new Font(GroupRowFont.Name, currentGroupRowSize, GroupRowFont.Style, GroupRowFont.Unit);
        //            mcPivotGridControl1.AppearancePrint.GroupRow.Font = new Font(GroupRowFont.Name, currentGroupRowSize, GroupRowFont.Style, GroupRowFont.Unit);
        //        }
        //        if (hitInfo.InDataRow)
        //        {
        //            mcPivotGridControl1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
        //            mcPivotGridControl1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
        //        }
        //    }
        //}



        #endregion

        public static void LoadLayout(this GridControl grid, string formName)
        {
            grid.ForceInitialize();

            string layoutFileName = formName + "Layout.xml";

            if (File.Exists(layoutFileName))
            {
                grid.MainView.RestoreLayoutFromXml(layoutFileName);
            }
        }

        public static void ResetLayout(this GridControl grid, string formName)
        {
            string layoutFileName = formName + "Layout.xml";
            File.Delete(layoutFileName);
            grid.LoadLayout(formName);
        }

        public static void ResetLayoutFor<TEntity>(this GridControl grid, string formName = null)
        {
            grid.ResetLayout(formName ?? typeof(TEntity).Name);
        }

        //public static void LoadLayoutFor<TEntity>(this GridControl grid, string formName = null)
        //{
        //    var type = typeof(TEntity);
        //    grid.LoadLayout(formName ?? type.Name);

        //    foreach (var column in grid.GetAllColumns())
        //    {
        //        if (!String.IsNullOrEmpty(column.FieldName))
        //        {
        //            var metadata = MetadataProvider.Current.GetMetadataForPropertyOf<TEntity>(column.FieldName);
        //            if (metadata != null && metadata.IsRequired)
        //            {
        //                column.OptionsColumn.AllowShowHide = false;
        //            }
        //        }
        //    }            
        //}

        public static IEnumerable<GridColumn> GetAllColumns(this GridControl grid)
        {
            return grid.ViewCollection.OfType<GridView>().SelectMany(view => view.Columns.OfType<GridColumn>());
        }

        public static int GetGridViewVisibleWidth(this GridControl grid)
        {
            IEnumerable<Enterprise.Controls.InheritedControls.GridColumn> columns = grid.ViewCollection.OfType<Enterprise.Controls.InheritedControls.GridView>().SelectMany(view => view.Columns.OfType<Enterprise.Controls.InheritedControls.GridColumn>());
            int gridWidth = 0;
            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in columns)
            {
                if (gridColumn.Visible)
                    gridWidth += gridColumn.Width;
            }

            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in columns)
            {
                var rate = gridColumn.Width / gridWidth;
                if (gridColumn.Visible)
                    gridColumn.ColumnWidthRate = rate;
            }
            return gridWidth;
        }
        public static int GetGridViewVisibleWidth(Enterprise.Controls.InheritedControls.GridView grid)
        {
            //IEnumerable<Enterprise.Controls.InheritedControls.GridColumn> columns = grid.Columns;// erprise.Controls.InheritedControls.GridView>().SelectMany(view => view.Columns.OfType<Enterprise.Controls.InheritedControls.GridColumn>());
            int gridWidth = 0;
            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in grid.Columns)
            {
                if (gridColumn.Visible)
                    gridWidth += gridColumn.Width;
            }

            foreach (Enterprise.Controls.InheritedControls.GridColumn gridColumn in grid.Columns)
            {
                var rate = gridColumn.Width / gridWidth;
                if (gridColumn.Visible)
                    gridColumn.ColumnWidthRate = rate;
            }
            return gridWidth;
        }
        public static void SaveLayout(this GridControl grid, string formName)
        {
            grid.MainView.SaveLayoutToXml(formName + "Layout.xml");
        }

        //public static void UndoChanges(this GridControl grid, IaeFacilitatorContext context)
        //{
        //    var result = XtraMessageBox.Show(
        //        "You are about to undo all of your changes on this form. Are you sure that is what you want to do?",
        //        "Undo All Changes",
        //        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        //    if (result == DialogResult.Yes)
        //    {
        //        context.UndoAll();
        //        grid.RefreshDataSource();
        //    }
        //}

        public static XtraForm GetXtraFormParent(this Control child)
        {
            if (child.Parent == null)
                return null;
            var form = child.Parent as XtraForm;
            if (form != null)
                return form;

            return GetXtraFormParent(child.Parent);
        }
        public static XtraUserControl GetXtraUserControlParent(this Control child)
        {
            if (child.Parent == null)
                return null;
            var form = child.Parent as XtraUserControl;
            if (form != null)
                return form;

            return GetXtraUserControlParent(child.Parent);
        }

        public static GridControl GetGridControlParent(this Control child)
        {
            if (child.Parent == null)
                return null;
            var parent = child.Parent as GridControl;
            if (parent != null)
                return parent;
            return GetGridControlParent(child.Parent);
        }

        //public static void SetDefaultOptionsForEmbeddedGrids(this GridControl grid)
        //{
        //    var gridView = (GridView)grid.DefaultView;
        //    gridView.IndicatorWidth = 8;
        //    gridView.RowHeight = -1;
        //    gridView.OptionsView.RowAutoHeight = true;
        //    gridView.OptionsCustomization.AllowGroup = false;
        //    gridView.OptionsView.ShowGroupPanel = false;
        //    gridView.DisableGroupingContextMenuItems();
        //    gridView.ShowAllRowsOnFiltering();
        //    foreach (GridColumn column in gridView.Columns)
        //    {
        //        column.AppearanceCell.TextOptions.VAlignment = VertAlignment.Top;
        //        column.AppearanceCell.TextOptions.WordWrap = WordWrap.Wrap;
        //    }
        //    AlignCheckBoxColumnsToTop(gridView);
        //    InitializeContextMenu(grid);
        //}
        public static void SetDefaultOptions(this GridControl grid, XtraForm form, GridView gridView)
        {
            InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);

            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public static void SetDefaultOptions(this GridControl grid, XtraForm form, Enterprise.Controls.InheritedControls.GridView gridView)
        {
            InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);
            gridView.ViewTitle = form.Text;
            gridView.ReportName = form.Name;
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public static void SetDefaultOptions(this GridControl grid, XtraForm form, McGridView gridView)
        {
            // InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);
            gridView.ViewTitle = form.Text;
            gridView.ReportName = form.Name;

            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public static void SetDefaultOptions(this GridControl grid, string parentControlName, GridView gridView)
        {
            InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);

            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(parentControlName, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(parentControlName, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public static void SetDefaultOptions(this GridControl grid, DevExpress.XtraEditors.XtraUserControl form, GridView gridView)
        {
            InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form.Name, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form.Name, gridView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public static void ClearDefaultOptions(this GridControl grid, DevExpress.XtraEditors.XtraUserControl form, GridView gridView)
        {
            DeleteContextMenu(grid);//   SetDefaultOptions(grid, true);
                                    // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form.Name, gridView);
                                    // McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form.Name, gridView);

        }
        public static void ClearDefaultOptions(this GridControl grid, XtraForm form, GridView gridView)
        {
            DeleteContextMenu(grid);//   SetDefaultOptions(grid, true);
                                    // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(form, gridView);
                                    // McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(form, gridView);
        }
        public static void ClearDefaultOptions(this GridControl grid, string parentControlName, GridView gridView)
        {
            InitializeContextMenu(grid);//   SetDefaultOptions(grid, true);
                                        // McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(parentControlName, gridView);
                                        // McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(parentControlName, gridView);

        }

        public static void SetNotPrintableColumns(this McGridView grid, string nameSpace, string formName)
        {
            //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\"+grid.Name;
            object Printable = null;
            // RegistryTools.ReadRegistry(Microsoft.Win32.Registry.LocalMachine, strKey, "Printable", ref Printable);

            foreach (GridColumn column in grid.Columns)
            {
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + nameSpace + "\\" + formName + "\\" + grid.Name + "\\" + column.Name;

                Printable = null;
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);

                if (column.OptionsColumn.Printable != DefaultBoolean.Default)
                {
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
                }
                //else
                //{
                //    RegistryTools.DeleteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable");
                //}
            }

        }


        public static void GetNotPrintableColumns(this McGridView grid, string nameSpace, string formName)
        {
            //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\"+grid.Name;
            object Printable = null;

            foreach (GridColumn column in grid.Columns)
            {
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + nameSpace + "\\" + formName + "\\" + grid.Name + "\\" + column.Name;
                Printable = null;
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
                if (Printable != null)
                {
                    if (!Convert.ToBoolean(Printable))
                        column.OptionsColumn.Printable = DefaultBoolean.False;
                    else
                        column.OptionsColumn.Printable = DefaultBoolean.Default;
                }
                else
                    column.OptionsColumn.Printable = DefaultBoolean.Default;


            }

        }



        public static void SaveOtherAttributes(this McGridView gridView, string name, string AttributeName)
        {
            foreach (McGridColumn column in gridView.Columns)
            {
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + name + "\\" + column.Name;

                // Accessing properties using reflection
                PropertyInfo nameProperty = typeof(McGridColumn).GetProperty(AttributeName);
                var nameValue = nameProperty.GetValue(column);

                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, AttributeName, nameValue);

            }
        }
        public static void LoadOtherAttributes(this McGridView gridView, string name, string AttributeName)
        {
            object obj = null;
            foreach (McGridColumn column in gridView.Columns)
            {
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + name + "\\" + column.Name;

                // Accessing properties using reflection
                PropertyInfo nameProperty = typeof(McGridColumn).GetProperty(AttributeName);
                Type valType = nameProperty.PropertyType;

                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, AttributeName, ref obj);

                if (obj != null)
                {
                    
                    nameProperty.SetValue(column, Convert.ToBoolean(obj));
                }

            }
        }


        //public static void SetDefaultOptions(this GridControl grid, bool initDeleteColumn)
        //{
        //    var gridView = (GridView)grid.DefaultView;
        //    gridView.OptionsBehavior.AllowAddRows = DefaultBoolean.True;
        //    gridView.OptionsBehavior.AllowDeleteRows = DefaultBoolean.True;
        //    gridView.RowHeight = -1;
        //    gridView.OptionsView.RowAutoHeight = true;
        //    gridView.OptionsCustomization.AllowGroup = false;
        //    gridView.OptionsView.ShowAutoFilterRow = true;
        //    gridView.OptionsView.ShowGroupPanel = false;
        //    gridView.DisableGroupingContextMenuItems();
        //    gridView.OptionsNavigation.AutoFocusNewRow = true;
        //    gridView.Appearance.EvenRow.BackColor = Color.FromArgb(234, 244, 251);
        //    gridView.Appearance.EvenRow.BackColor2 = Color.FromArgb(234, 244, 251);
        //    gridView.Appearance.EvenRow.Options.UseBackColor = true;
        //    gridView.OptionsView.EnableAppearanceEvenRow = true;

        //    gridView.OptionsFind.AlwaysVisible = false;
        //    var parentForm = grid.GetXtraFormParent();
        //    if (parentForm != null)
        //        parentForm.Shown += (s, e) => gridView.ShowFindPanel();

        //    gridView.IndicatorWidth = 8;
        //    if (initDeleteColumn) gridView.InitializeDeleteColumn();

        //    foreach (GridColumn column in gridView.Columns)
        //    {
        //        column.AppearanceCell.TextOptions.VAlignment = VertAlignment.Top;
        //        //column.AppearanceCell.TextOptions.WordWrap = WordWrap.Wrap;
        //    }
        //    AlignCheckBoxColumnsToTop(gridView);
        //    FixAutoFilterRowHeight(gridView);
        //    InitializeContextMenu(grid);
        //}

        //public static void AlignCheckBoxColumnsToTop(this GridView gridView)
        //{
        //    //SelectionCheckBoxColumn will be populated only after DataSource assigning
        //    gridView.DataSourceChanged += (s, e) =>
        //    {
        //        GridView view = s as GridView;
        //        if (s == null) return;
        //        if (view != null)
        //            foreach (GridColumn column in view.VisibleColumns)
        //            {
        //                var edit = column.RealColumnEdit as RepositoryItemCheckEdit;
        //                if (edit != null) edit.GlyphVAlignment = VertAlignment.Top;
        //            }
        //    };
        //}

        private static void FixAutoFilterRowHeight(this GridView view)
        {
            view.CalcRowHeight += (s, e) =>
            {
                if (e.RowHandle == GridControl.AutoFilterRowHandle)
                {
                    if (e.RowHeight != -1)
                        e.RowHeight = -1;
                }
            };
        }

        //public static void OmitDrawingAutoFilterRowForColumns(this GridView view, params GridColumn[] colsToSkipDrawing)
        //{
        //    view.CustomDrawCell += (s, e) =>
        //    {
        //        if (e.RowHandle == GridControl.AutoFilterRowHandle
        //            && colsToSkipDrawing.Any(col => col == e.Column))
        //        {
        //            e.Handled = true;
        //        }
        //    };
        //    colsToSkipDrawing.ForEach(col => col.OptionsFilter.AllowAutoFilter = false);
        //}

        private static void DisableGroupingContextMenuItems(this GridView view)
        {
            //view.PopupMenuShowing += gridView_DisableGroupingContextMenuItems_PopupMenuShowing;
        }

        private static void gridView_DisableGroupingContextMenuItems_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Column)
            {
                var gridViewMenu = e.Menu as GridViewColumnMenu;

                if (gridViewMenu != null)
                    foreach (DXMenuItem menuItem in gridViewMenu.Items)
                    {
                        if (menuItem.Tag.Equals(GridStringId.MenuColumnGroup) || menuItem.Tag.Equals(GridStringId.MenuColumnGroupBox))
                        {
                            // hide the "Group By This Column" and the "Show Group By Box" menu items
                            menuItem.Visible = false;
                        }
                    }
            }
        }

        private static void ShowAllRowsOnFiltering(this GridView view)
        {
            view.CustomRowFilter += gridView1_ShowAllRowsOnFiltering_CustomRowFilter;
        }

        private static void gridView1_ShowAllRowsOnFiltering_CustomRowFilter(object sender, RowFilterEventArgs e)
        {
            e.Visible = true;
            e.Handled = true;
        }

        #region Grid Context Menu
        private static void InitializeContextMenu(this GridControl grid)
        {
            grid.MouseDown += grid_ContextMenu_MouseDown;
        }
        private static void DeleteContextMenu(this GridControl grid)
        {
            grid.MouseDown -= grid_ContextMenu_MouseDown;
        }
        private static void grid_ContextMenu_MouseDown(object sender, MouseEventArgs e)
        {
            var grid = sender as GridControl;
            if (grid != null)
            {
                var view = grid.DefaultView as GridView;
                if (view == null) return;
                if (e.Button == MouseButtons.Right)
                {
                    ShowContextMenu(view, view.CalcHitInfo(new Point(e.X, e.Y)));
                }
            }
        }

        private static void ShowContextMenu(GridView view, GridHitInfo hitInfo)
        {
            if (hitInfo.HitTest.HasAnyFlag(GridHitTest.RowCell, GridHitTest.Row))
            {
                GridViewMenu menu = new GridViewContextSpecificMenu(view);
                menu.Init(hitInfo);
                menu.Show(hitInfo.HitPoint);
            }
        }

        public class GridViewContextSpecificMenu : GridViewMenu
        {
            private GridHitInfo HitInfo { get; set; }

            private XtraForm xfrm { get; set; }

            private DevExpress.XtraEditors.XtraForm frm { get; set; }
            public GridViewContextSpecificMenu(GridView view) : base(view) { }

            //public GridViewContextSpecificMenu(RibbonControl view) 
            //{
            //}

            public override void Init(object info)
            {
                HitInfo = info as GridHitInfo;
                base.Init(info);
            }

            // This method is automatically called by the menu's public Init method. 
            protected override void CreateItems()
            {
                XtraForm parent = View.GridControl.GetXtraFormParent();
                if (parent == null) return;
                // Items.Clear();

                // var resources = new System.ComponentModel.ComponentResourceManager(typeof(Enterprise.UI.BaseForms.xfrmBaseForm));
                //var saveImage = (Image)resources.GetObject("nbiSave.Glyph");
                //var addImage = (Image)resources.GetObject("nbiAddNew.Glyph");
                //var cancelImage = (Image)resources.GetObject("nbiCancel.Glyph");
                //var saveViewImage = (Image)resources.GetObject("nbiSaveView.Glyph");
                //var resetViewImage = (Image)resources.GetObject("nbiResetView.Glyph");

                //if (parent is IDataToolbar)
                //{
                //    Items.Add(new DXMenuItem("Save", saveItem_Click, saveImage) { BeginGroup = true });
                //    Items.Add(new DXMenuItem("Add New Row", addNewRowItem_Click, addImage));
                //    Items.Add(new DXMenuItem("Cancel All Unsaved Changes", cancelAllUnsavedChangesItem_Click, cancelImage));
                //}

                // if (parent is Enterprise.UI.BaseForms.IGridView)
                // {
                DXSubMenuItem subMenu = new DXSubMenuItem("Font Settings");
                DXSubMenuItem subMenuLayout = new DXSubMenuItem("Layout Settings");

                if (HitInfo.InDataRow)
                {
                    subMenu.Items.Add(new DXMenuItem("Grid Fonts Larger", fontBig_Click) { BeginGroup = true });
                    subMenu.Items.Add(new DXMenuItem("Grid Fonts Smaller", fontSmall_Click));
                }
                subMenu.Items.Add(new DXMenuItem("Set Header Font", changeGridHeaderFont_Click));
                subMenu.Items.Add(new DXMenuItem("Set Print Header Font", changePrintHeaderFont_Click));
                subMenu.Items.Add(new DXMenuItem("Set Grid Font", changeGridFont_Click));
                subMenu.Items.Add(new DXMenuItem("Set Print Font", changePrintFont_Click));
                subMenuLayout.Items.Add(new DXMenuItem("Save Layout", saveLayout_Click));
                subMenuLayout.Items.Add(new DXMenuItem("Save Appearance", saveAppearance_Click));
                subMenuLayout.Items.Add(new DXMenuItem("Save Print Appearance", savePrintAppearance_Click));
                subMenuLayout.Items.Add(new DXMenuItem("Reset View", resetView_Click));
                Items.Add(new DXMenuItem("Print Preview", printPreview_Click));
                Items.Add(new DXMenuItem("Design Report", DesignReport_Click));

                if (Enterprise.Controls.Globals.IsConfigure)
                {
                    Items.Add(new DXMenuItem("Design Grid", DesignGrid_Click));
                }
                //  if (HitInfo.InDataRow)
                // {
                subMenu.Items.Add(new DXMenuItem("Fonts Larger", headerFontBig_Click) { BeginGroup = true });
                subMenu.Items.Add(new DXMenuItem("Fonts Smaller", headerFontSmall_Click));
                subMenu.Items.Add(new DXMenuItem("Change GridPart Font", changeGridPartFont_Click));
                subMenu.Items.Add(new DXMenuItem("Change PrintPart Font", changePrintPartFont_Click));

                Items.Add(subMenu);
                Items.Add(subMenuLayout);

                //}
                //	Items.Add(new DXMenuItem("Reset View", resetViewItem_Click, resetViewImage));
                // }


                //You can use _hitInfo if needed
                //if (_hitInfo.InRowCell)
                //Items.Add(new DXMenuItem("Copy", copyItem_Click) { BeginGroup = true });
                //Items.Add(new DXMenuItem("Paste", pasteItem_Click));

                //if (parent is ICopyable)
                //    Items.Add(new DXMenuItem("Duplicate", duplicateItem_Click));
                //Items.Add(new DXMenuItem("Undo", undoItem_Click));
                //Items.Add(new DXMenuItem("Redo", redoItem_Click));
            }

            private void saveItem_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as IDataToolbar;
                //if (frm == null) return;
                //frm.Save();
            }

            private void addNewRowItem_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as IDataToolbar;
                //if (frm == null) return;
                //frm.Add();
            }

            private void cancelAllUnsavedChangesItem_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as IDataToolbar;
                //if (frm == null) return;
                //frm.Cancel();
            }

            private void saveViewItem_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as IViewToolbar;
                //if (frm == null) return;
                //frm.SaveView();
            }

            private void fontBig_Click(object sender, EventArgs e)
            {
                //  var frm = GetXtraFormParent(View) as Enterprise.Controls.InheritedControls.GridView;
                var frm = View as IGridView; //.InheritedControls.GridView;
                if (frm == null)
                    return;
                else
                {
                    frm.FontGrow();
                }
            }
            private void headerFontBig_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.FontGrow(HitInfo);
                }
            }
            private void changeGridFont_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.SetGridFont();
                }
            }
            private void changeGridHeaderFont_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.SetGridHeaderFont();
                }
            }


            private void changePrintFont_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.SetPrintFont();
                }
            }
            private void changePrintHeaderFont_Click(object sender, EventArgs e)
            {
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.SetColumnPrintHeaderFont();
                }
            }

            private void changeGridPartFont_Click(object sender, EventArgs e)
            {
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.ChangeGridFont(HitInfo);
                }
            }
            private void changePrintPartFont_Click(object sender, EventArgs e)
            {
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.ChangePrintFont(HitInfo);
                }
            }
            private void fontSmall_Click(object sender, EventArgs e)
            {
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                var frm = View as IGridView;
                if (frm == null) return;
                {
                    frm.FontShrink();
                }
            }
            private void headerFontSmall_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                //var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                {
                    frm.FontShrink(HitInfo);
                }
            }
            private void resetView_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.ResetGridView();
            }
            private void printPreview_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                var xfrm = GetXtraFormParent(View.GridControl) as IGridView;
                if (frm == null) return;
                frm.PrintPreview();
            }
            private void DesignReport_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.DesignReport(xfrm);
            }
            private void DesignGrid_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.DesignGrid();
            }
            private void saveLayout_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                //  var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.SaveLayout();
            }
            private void saveAppearance_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.SaveAppearance();
            }
            private void savePrintAppearance_Click(object sender, EventArgs e)
            {
                var frm = View as IGridView;
                // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
                if (frm == null) return;
                frm.SavePrintAppearance();
            }
            //private void copyItem_Click(object sender, EventArgs e)
            //{
            //    var frm = GetXtraFormParent(View.GridControl) as ICopyable;
            //    if (frm == null) return;
            //    frm.CopyItem();		//throw new NotImplementedException();
            //}

            private void pasteItem_Click(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            private void duplicateItem_Click(object sender, EventArgs e)
            {
                //   var frm = GetXtraFormParent(View.GridControl) as ICopyable;
                //if (frm == null) return;
                //frm.DuplicateItem();
            }


            private void undoItem_Click(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            private void redoItem_Click(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            //public void CopyItem()
            //{
            //    var frm = GetXtraFormParent(View.GridControl);
            //    if (frm == null) return;
            //    GridView view = HitInfo.View;
            //    // _context.tblParkingLots.Add(entity);
            //    // _bs.Insert(0, entity);
            //    //gridView1.RefreshData();
            //    //gridView1.MoveFirst();
            //    //DevExpress.XtraGrid.Views.Base.ViewInfo. view = mainGrid.FocusedView;
            //    var currentEnt = view.GetRow(view.FocusedRowHandle) as ICloneable ;
            //    var currentContext = view.GetRow(view.FocusedRowHandle) as IContextual;

            //    var getType = currentEnt.GetType().BaseType;
            //    //var source = _context.tblParkingLots.FirstOrDefault();
            //    var clone = currentEnt.Clone();

            //    //  _context.tblParkingLots.Add(clone);

            //    //  var sourceValues = _context.Entry(source).CurrentValues;
            //    //  _context.Entry(clone).CurrentValues.SetValues(sourceValues);
            //    //_bs.Insert(0,clone);
            //    //gridView1.RefreshData();
            //    //gridView1.MoveLast();
            //    //We get the array of fields for the new type instance.
            //    FieldInfo[] fields = currentEnt.GetType().GetFields();

            //    int i = 0;

            //    //foreach (FieldInfo fi in currentEnt.GetType().GetFields())
            //    //{
            //    //    //We query if the fiels support the ICloneable interface.
            //    //    Type ICloneType = fi.FieldType.GetInterface("ICloneable", true);

            //    //    if (ICloneType != null)
            //    //    {
            //    //        //Getting the ICloneable interface from the object.
            //    //        ICloneable IClone = (ICloneable)fi.GetValue(this);

            //    //        //We use the clone method to set the new value to the field.
            //    //        fields[i].SetValue(clone, IClone.Clone());
            //    //    }
            //    //    else
            //    //    {
            //    //        //If the field doesn't support the ICloneable interface then just set it.
            //    //        fields[i].SetValue(clone, fi.GetValue(currentEnt));
            //    //    }
            //    //}
            //}


        }

        public static void SendRowToPrinter(this GridView dg, string zPrinterName = null, int StartLineNumber = 0, int StartRow = 0, int nStartColumn = 0, int nEndColumn = 0)
        {
            string str = "";
            int j = 0;
            DataViewRecord dr;
            string strPrintfile = "test.TXT"; // Functions.SaveFile("Save File As", "PRNSPL", "Text Files|*.TXT", "TXT").FileName

            int[] selectedRows; //= dg.GetSelectedRows();

            System.Text.ASCIIEncoding ASCIIEncoding = new System.Text.ASCIIEncoding();
            FileStream fs = new FileStream(strPrintfile, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);

            //nStartColumn = Math.Max(nStartColumn, 0);
            //if (nEndColumn != 0)
            //    nEndColumn = Math.Max(nEndColumn, 0);
            //for (int i = 0; i < StartLineNumber; i++)
            //{
            //    str += "\r\n";

            //}


            //// DataGridViewColumn col;
            //foreach (GridColumn col in dg.Columns)
            //{
            //    if (nEndColumn == 0)
            //        nEndColumn = dg.Columns.Count - 1;
            //    if (i > nStartColumn)
            //        str += " ";
            //    if (col.Caption != null)
            //        str += Convert.ToString(col.Caption);
            //}

            //str += "\r\n";
            //int j=0;
            dg.SelectAll();
            if (dg.SelectedRowsCount > 0)
            {
                selectedRows = dg.GetSelectedRows();
                for (int i = 0; i < selectedRows.Length; i++)
                {
                    dr = dg.GetRow(selectedRows[i]) as DataViewRecord;

                    if (dr != null)
                    {

                        if (nEndColumn == 0)
                            nEndColumn = dr.View.Properties.Count - 1;
                        //if (dg.Rows.IndexOf(dr) >= StartRow)
                        //{
                        for (j = nStartColumn; j < nEndColumn; j++)
                        {
                            if (j > nStartColumn)
                                str += " ";
                            if (dr[j] != null)
                                str += Convert.ToString(dr[j].ToString());

                        }
                        str += "\r\n";

                        //}
                    }
                }


                MessageBox.Show(str);
                fs.Write(ASCIIEncoding.GetBytes(str), 0, ASCIIEncoding.GetByteCount(str));
                fs.Close();

                // RAWPrintString(str, zPrinterName);

                fs = null;
                str = null;
                //i = 0;
                // dr = null;
                nStartColumn = 0;
                nEndColumn = 0;


            }
        }


        #endregion


        #region Font manipulation

        public static void GetFontLarger(object sender, ref Font e)
        {
            float currentFontSize = e.Size;

            currentFontSize += 1.0F;

            Font newFont = e as Font;

            e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        }

        public static void GetFontSmaller(object sender, ref Font e)
        {
            float currentFontSize = e.Size;

            currentFontSize -= 1.0F;

            Font newFont = e as Font;

            e = new Font(newFont.Name, currentFontSize, newFont.Style, newFont.Unit);
        }

        public static void MakeCaptionBigger(this object sender)
        {
            if (sender is DevExpress.XtraBars.Ribbon.RibbonControl)
            {
                DevExpress.XtraBars.Ribbon.RibbonControl rbn = (DevExpress.XtraBars.Ribbon.RibbonControl)sender;

                foreach (var item in rbn.Items)
                {
                    if (item is DevExpress.XtraBars.BarButtonItem)
                    {
                        var itm = item as DevExpress.XtraBars.BarButtonItem;
                        var font = itm.Font;
                        GetFontLarger(item, ref font);
                        itm.Appearance.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                }
            }
        }

        public static void MakeCaptionSmaller(this object sender)
        {
            if (sender is DevExpress.XtraBars.Ribbon.RibbonControl)
            {
                DevExpress.XtraBars.Ribbon.RibbonControl rbn = (DevExpress.XtraBars.Ribbon.RibbonControl)sender;

                foreach (var item in rbn.Items)
                {
                    if (item is DevExpress.XtraBars.BarButtonItem)
                    {
                        var itm = item as DevExpress.XtraBars.BarButtonItem;
                        var font = itm.Font;
                        GetFontSmaller(item, ref font);
                        itm.Appearance.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                }
            }

        }

        public static void GridSetFont(this GridView gridView1, Font font)
        {
            if (gridView1 is GridView)
            {

                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetFontColor(this GridView gridView1, Color fontColor)
        {
            if (gridView1 is GridView)
            {

                gridView1.Appearance.HeaderPanel.ForeColor = fontColor;
                gridView1.Appearance.Row.ForeColor = fontColor;
                gridView1.Appearance.FocusedRow.ForeColor = fontColor;
                gridView1.Appearance.GroupRow.ForeColor = fontColor;
                gridView1.Appearance.GroupPanel.ForeColor = fontColor;
                gridView1.Appearance.FocusedCell.ForeColor = fontColor;
                gridView1.Appearance.FooterPanel.ForeColor = fontColor;
                gridView1.Appearance.GroupFooter.ForeColor = fontColor;
                gridView1.Appearance.FilterPanel.ForeColor = fontColor;
                gridView1.Appearance.FilterPanel.ForeColor = fontColor;
            }
        }

        public static void GridHeaderSetFont(this GridView gridView1, Font font)
        {
            if (gridView1 is GridView)
            {

                float currentHeaderSize = font.Size;
                // float currentRowSize = font.Size;
                //  float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                // Font rowFont = font;
                // Font focusedFont = font;

                gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridHeaderSetFontColor(this GridView gridView1, Color fontColor)
        {
            if (gridView1 is GridView)
            {
                gridView1.Appearance.HeaderPanel.ForeColor = fontColor;
            }
        }

        public static void GridHeaderSetPrintFont(this GridView gridView1, Font font)
        {
            if (gridView1 is GridView)
            {
                float currentHeaderSize = font.Size;
                // float currentRowSize = font.Size;
                //  float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                // Font rowFont = font;
                // Font focusedFont = font;

                gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                // gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridHeaderSetPrintFontColor(this GridView gridView1, Color fontColor)
        {
            if (gridView1 is GridView)
            {



                gridView1.AppearancePrint.HeaderPanel.ForeColor = fontColor;
                // gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetPrintFont(this GridView gridView1, Font font)
        {
            if (gridView1 is GridView)
            {
                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //gridView1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //gridView1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.AppearancePrint.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetPrintFont(this McGridView gridView1, Font font)
        {
            if (gridView1 is GridView)
            {
                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //gridView1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //gridView1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.AppearancePrint.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetPrintFontColor(this GridView gridView1, Color fontColor)
        {
            if (gridView1 is GridView)
            {

                gridView1.AppearancePrint.HeaderPanel.ForeColor = fontColor;
                gridView1.AppearancePrint.Row.ForeColor = fontColor;
                //gridView1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.ForeColor = fontColor;
                //gridView1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.AppearancePrint.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FooterPanel.ForeColor = fontColor;
                gridView1.AppearancePrint.GroupFooter.ForeColor = fontColor;
                gridView1.AppearancePrint.FilterPanel.ForeColor = fontColor;

            }
        }

        public static void GridSetPrintFontColor(this McGridView gridView1, Color fontColor)
        {
            if (gridView1 is GridView)
            {

                gridView1.AppearancePrint.HeaderPanel.ForeColor = fontColor;
                gridView1.AppearancePrint.Row.ForeColor = fontColor;
                //gridView1.AppearancePrint.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.ForeColor = fontColor;
                //gridView1.AppearancePrint.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.AppearancePrint.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FooterPanel.ForeColor = fontColor;
                gridView1.AppearancePrint.GroupFooter.ForeColor = fontColor;
                gridView1.AppearancePrint.FilterPanel.ForeColor = fontColor;

            }
        }


        public static void GridSetFont(this GridView gridView1, GridHitInfo hitInfo, Font font, bool IsAppearance = true)
        {
            if (gridView1 is GridView)
            {
                // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
                if (IsAppearance)
                {
                    float currentFontSize = font.Size;

                    if (hitInfo.InColumnPanel)
                    {
                        gridView1.Appearance.HeaderPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }

                    if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
                    {
                        gridView1.Appearance.Row.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        gridView1.Appearance.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                    //if (hitInfo.InRowCell)
                    //{
                    //    gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    //   // gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    //}
                    if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
                        gridView1.Appearance.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                }
                else //if Print Appearance
                {
                    float currentFontSize = font.Size;

                    if (hitInfo.InColumnPanel)
                        gridView1.AppearancePrint.HeaderPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
                    {
                        gridView1.AppearancePrint.Row.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        // gridView1.AppearancePrint.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                    if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
                    {
                        gridView1.AppearancePrint.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        gridView1.AppearancePrint.GroupFooter.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }

                    if (hitInfo.HitTest == GridHitTest.Footer)
                    {
                        gridView1.AppearancePrint.FooterPanel.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                    }

                }
            }
        }

        public static void GridSetFontColor(this GridView gridView1, GridHitInfo hitInfo, Color fontColor, bool IsAppearance = true)
        {
            if (gridView1 is GridView)
            {
                // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
                if (IsAppearance)
                {
                    // float currentFontSize = font.Size;

                    if (hitInfo.InColumnPanel)
                    {
                        gridView1.Appearance.HeaderPanel.ForeColor = fontColor;
                    }

                    if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
                    {
                        gridView1.Appearance.Row.ForeColor = fontColor;
                        // gridView1.Appearance.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                    //if (hitInfo.InRowCell)
                    //{
                    //    gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    //   // gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    //}
                    if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
                        gridView1.Appearance.GroupRow.ForeColor = fontColor;

                }
                else //if Print Appearance
                {

                    if (hitInfo.InColumnPanel)
                        gridView1.AppearancePrint.HeaderPanel.ForeColor = fontColor;

                    if ((hitInfo.InRow || hitInfo.InRowCell) && !hitInfo.InGroupRow)
                    {
                        gridView1.AppearancePrint.Row.ForeColor = fontColor;
                        // gridView1.AppearancePrint.FocusedRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                    if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
                    {
                        gridView1.AppearancePrint.GroupRow.ForeColor = fontColor;
                        gridView1.AppearancePrint.GroupFooter.ForeColor = fontColor;
                    }

                    if (hitInfo.HitTest == GridHitTest.Footer)
                    {
                        gridView1.AppearancePrint.FooterPanel.ForeColor = fontColor;

                    }

                }
            }
        }

        public static void GridFontGrowOrShrink(this GridView gridView1, bool IsGrow = true)
        {
            if (gridView1 is GridView)
            {

                float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
                float currentRowSize = gridView1.Appearance.Row.Font.Size;
                float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;

                if (IsGrow)
                {
                    currentRowSize += 1.0F;
                    currentHeaderSize += 1.0F;
                    currentFocusedRowSize += 1.0F;
                }
                else
                {
                    currentRowSize -= 1.0F;
                    currentHeaderSize -= 1.0F;
                    currentFocusedRowSize -= 1.0F;
                }

                Font headerFont = gridView1.Appearance.HeaderPanel.Font;
                Font rowFont = gridView1.Appearance.Row.Font;
                Font focusedFont = gridView1.Appearance.FocusedRow.Font;


                gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridFontGrowOrShrink(this McGridView gridView1, bool IsGrow = true)
        {
            if (gridView1 is McGridView)
            {

                float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
                float currentRowSize = gridView1.Appearance.Row.Font.Size;
                float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;

                if (IsGrow)
                {
                    currentRowSize += 1.0F;
                    currentHeaderSize += 1.0F;
                    currentFocusedRowSize += 1.0F;
                }
                else
                {
                    currentRowSize -= 1.0F;
                    currentHeaderSize -= 1.0F;
                    currentFocusedRowSize -= 1.0F;
                }

                Font headerFont = gridView1.Appearance.HeaderPanel.Font;
                Font rowFont = gridView1.Appearance.Row.Font;
                Font focusedFont = gridView1.Appearance.FocusedRow.Font;


                gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.GroupRow.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridFontGrowOrShrink(this GridView gridView1, GridHitInfo hitInfo, bool IsGrow = true)
        {
            if (gridView1 is GridView)
            {

                float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
                float currentRowSize = gridView1.Appearance.Row.Font.Size;
                float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;
                float currentGroupRowSize = gridView1.Appearance.GroupRow.Font.Size;


                if (IsGrow)
                {
                    currentRowSize += 1.0F;
                    currentHeaderSize += 1.0F;
                    currentFocusedRowSize += 1.0F;
                    currentGroupRowSize += 1.0F;
                }
                else
                {
                    currentRowSize -= 1.0F;
                    currentHeaderSize -= 1.0F;
                    currentFocusedRowSize -= 1.0F;
                    currentGroupRowSize -= 1.0F;
                }

                Font headerFont = gridView1.Appearance.HeaderPanel.Font;
                Font rowFont = gridView1.Appearance.Row.Font;
                Font focusedRowFont = gridView1.Appearance.FocusedRow.Font;
                Font GroupRowFont = gridView1.Appearance.GroupRow.Font;

                if (hitInfo.InColumnPanel)
                    gridView1.Appearance.HeaderPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                if (hitInfo.InRowCell || hitInfo.InRow)
                {
                    gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                    gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                }
                if (hitInfo.InGroupRow)
                {
                    gridView1.Appearance.GroupRow.Font = new Font(GroupRowFont.Name, currentGroupRowSize, GroupRowFont.Style, GroupRowFont.Unit);
                    gridView1.AppearancePrint.GroupRow.Font = new Font(GroupRowFont.Name, currentGroupRowSize, GroupRowFont.Style, GroupRowFont.Unit);
                }
                if (hitInfo.InDataRow)
                {
                    gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                    gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                }
            }
        }
        #endregion

        #region "PivotGrid Extensions"


        public static void RestoreLayoutFromXML(this McPivotGridControl mcPivotGridControl, string name, string HomeFolder = "", bool IsRestoreFromCommon = false, string FolderPath = "", string FilePath = "")
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            //string filepath1 = Environment.CurrentDirectory + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";

            if (HomeFolder != String.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";
            }
            if (!string.IsNullOrEmpty(FolderPath) && string.IsNullOrEmpty(FilePath))
                filepath2 = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\pivotgrid\\" + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";
            if (string.IsNullOrEmpty(FolderPath) && !string.IsNullOrEmpty(FilePath))
                filepath2 = FilePath;


            XDocument doc = null;

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
            {
                // Load the XML document
                doc = XDocument.Load(filepath2);

                mcPivotGridControl.RestoreLayoutFromXml(filepath2, options);
            }
            else
            {
                if (File.Exists(filepath1))
                {
                    doc = XDocument.Load(filepath1);

                    mcPivotGridControl.RestoreLayoutFromXml(filepath1, options);
                }
            }

            if (doc == null)
            {
                // If no layout file found, return without restoring
                return;
            }

            mcPivotGridControl.BeginUpdate();
            try
            {
                // Restore header visibility
                var headerOptions = doc.Root.Element("HeaderOptions");
                if (headerOptions != null)
                {
                    mcPivotGridControl.OptionsView.ShowRowHeaders = bool.Parse(headerOptions.Element("RowHeaders").Value);
                    mcPivotGridControl.OptionsView.ShowColumnHeaders = bool.Parse(headerOptions.Element("ColumnHeaders").Value);
                    mcPivotGridControl.OptionsView.ShowDataHeaders = bool.Parse(headerOptions.Element("DataHeaders").Value);
                }

                // Restore field formats
                var formatOptions = doc.Root.Element("FieldFormats");
                if (formatOptions != null)
                {
                    foreach (var fieldElement in formatOptions.Elements("Field"))
                    {
                        string fieldName = fieldElement.Attribute("Name").Value;
                        var field = mcPivotGridControl.Fields[fieldName];
                        if (field != null)
                        {
                            field.CellFormat.FormatType = (FormatType)Enum.Parse(
                                typeof(FormatType), fieldElement.Attribute("FormatType").Value);

                            field.CellFormat.FormatString = fieldElement.Attribute("FormatString").Value;

                            field.SummaryDisplayType = (PivotSummaryDisplayType)Enum.Parse(
                                typeof(PivotSummaryDisplayType), fieldElement.Attribute("SummaryDisplayType").Value);
                        }
                    }
                }
            }
            finally
            {
                mcPivotGridControl.EndUpdate();
            }
        }



        public static string  SaveLayoutToXML(this McPivotGridControl mcPivotGridControl, string name, string HomeFolder = "", bool IsSaveToCommon = false, string FolderPath = "")
        {

            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            string savePath = "";
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            }
            if (!string.IsNullOrEmpty(FolderPath))
                targetDir = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\pivotgrid\\";

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            savePath = targetDir + name.ToString() + mcPivotGridControl.Name.ToString() + ".xml";
            mcPivotGridControl.SaveLayoutToXml(savePath, options);

            // Create XML document to append header visibility
            XDocument doc = XDocument.Load(savePath);

            // Add header visibility information
            var optionsElement = new XElement("HeaderOptions",
                new XElement("RowHeaders", mcPivotGridControl.OptionsView.ShowRowHeaders),
                new XElement("ColumnHeaders", mcPivotGridControl.OptionsView.ShowColumnHeaders),
                new XElement("DataHeaders", mcPivotGridControl.OptionsView.ShowDataHeaders));

            // Add field formats information
            var formatOptions = new XElement("FieldFormats");
            foreach (PivotGridField field in mcPivotGridControl.Fields)
            {
                formatOptions.Add(new XElement("Field",
                    new XAttribute("Name", field.FieldName),
                    new XAttribute("FormatType", field.CellFormat.FormatType),
                    new XAttribute("FormatString", field.CellFormat.FormatString ?? ""),
                    new XAttribute("SummaryDisplayType", field.SummaryDisplayType)));
            }

            doc.Root.Add(optionsElement);
            doc.Root.Add(formatOptions);

            doc.Save(savePath);

            return savePath;
        }




        public static void GridSetFont(this PivotGridControl gridView1, Font font)
        {
            if (gridView1 is PivotGridControl)
            {

                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                gridView1.Appearance.ColumnHeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.CustomTotalCell.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.FieldHeader.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.Appearance.FieldValue.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FieldValueGrandTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.FieldValueTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.GrandTotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.Appearance.TotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetFontColor(this PivotGridControl gridView1, Color fontColor)
        {
            if (gridView1 is PivotGridControl)
            {

                gridView1.Appearance.ColumnHeaderArea.ForeColor = fontColor;
                gridView1.Appearance.DataHeaderArea.ForeColor = fontColor;
                gridView1.Appearance.CustomTotalCell.ForeColor = fontColor;
                gridView1.Appearance.FieldHeader.ForeColor = fontColor;
                gridView1.Appearance.FieldValue.ForeColor = fontColor;
                gridView1.Appearance.FieldValueGrandTotal.ForeColor = fontColor;
                gridView1.Appearance.FieldValueTotal.ForeColor = fontColor;
                gridView1.Appearance.GrandTotalCell.ForeColor = fontColor;
                gridView1.Appearance.TotalCell.ForeColor = fontColor;
                //gridView1.Appearance.FilterPanel.ForeColor = fontColor;
            }
        }

        public static void GridHeaderSetFont(this PivotGridControl gridView1, Font font)
        {
            if (gridView1 is PivotGridControl)
            {
                gridView1.Appearance.ColumnHeaderArea.Font = font;

            }
        }

        public static void GridHeaderSetFontColor(this PivotGridControl gridView1, Color fontColor)
        {
            if (gridView1 is PivotGridControl)
            {
                gridView1.Appearance.ColumnHeaderArea.ForeColor = fontColor;

            }
        }

        public static void GridHeaderSetPrintFont(this PivotGridControl gridView1, Font font)
        {
            if (gridView1 is PivotGridControl)
            {

                gridView1.AppearancePrint.FieldHeader.Font = font;
                // gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridHeaderSetPrintFontColor(this PivotGridControl gridView1, Color fontColor)
        {
            if (gridView1 is PivotGridControl)
            {



                gridView1.AppearancePrint.FieldHeader.ForeColor = fontColor;
                // gridView1.Appearance.Row.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.FocusedRow.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                // gridView1.Appearance.GroupRow.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                //   gridView1.Appearance.GroupPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FocusedCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FooterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.GroupFooter.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //  gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //   gridView1.Appearance.FilterPanel.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }

        public static void GridSetPrintFont(this PivotGridControl gridView1, Font font)
        {
            if (gridView1 is PivotGridControl)
            {
                float currentHeaderSize = font.Size;
                float currentRowSize = font.Size;
                float currentFocusedRowSize = font.Size;

                Font headerFont = font;
                Font rowFont = font;
                Font focusedFont = font;

                //gridView1.AppearancePrint.ColumnHeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                //gridView1.AppearancePrint.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.CustomTotalCell.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.FieldHeader.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                gridView1.AppearancePrint.FieldValue.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FieldValueGrandTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.FieldValueTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.GrandTotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                gridView1.AppearancePrint.TotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }
        public static void GridSetPrintFontColor(this PivotGridControl gridView1, Color fontColor)
        {
            if (gridView1 is PivotGridControl)
            {

                //gridView1.AppearancePrint.ColumnHeaderArea.ForeColor = fontColor;
                //gridView1.AppearancePrint.DataHeaderArea.ForeColor = fontColor;
                gridView1.AppearancePrint.CustomTotalCell.ForeColor = fontColor;
                gridView1.AppearancePrint.FieldHeader.ForeColor = fontColor;
                gridView1.AppearancePrint.FieldValue.ForeColor = fontColor;
                gridView1.AppearancePrint.FieldValueGrandTotal.ForeColor = fontColor;
                gridView1.AppearancePrint.FieldValueTotal.ForeColor = fontColor;
                gridView1.AppearancePrint.GrandTotalCell.ForeColor = fontColor;
                gridView1.AppearancePrint.TotalCell.ForeColor = fontColor;

            }
        }

        public static void GridSetFont(this PivotGridControl pivotGridView1, PivotGridHitInfo hitInfo, Font font, bool IsAppearance = true)
        {
            if (pivotGridView1 is PivotGridControl)
            {
                // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
                if (IsAppearance)
                {
                    //gridView1.Appearance.ColumnHeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                    //gridView1.Appearance.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                    //gridView1.Appearance.CustomTotalCell.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                    //gridView1.Appearance.FieldHeader.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                    //gridView1.Appearance.FieldValue.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                    //gridView1.Appearance.FieldValueGrandTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                    //gridView1.Appearance.FieldValueTotal.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                    //gridView1.Appearance.GrandTotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                    //gridView1.Appearance.TotalCell.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

                    float currentFontSize = font.Size;

                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        pivotGridView1.Appearance.ColumnHeaderArea.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        pivotGridView1.Appearance.FieldValue.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        pivotGridView1.Appearance.Cell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.Appearance.TotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.Appearance.CustomTotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.Appearance.GrandTotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }


                    //if ((hitInfo.InRow || hitInfo.InRowCell) && hitInfo.InGroupRow)
                    //    gridView1.Appearance.GroupRow.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                }
                else //if Print Appearance
                {
                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        pivotGridView1.AppearancePrint.FieldHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        pivotGridView1.AppearancePrint.FieldValue.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        pivotGridView1.AppearancePrint.Cell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.AppearancePrint.TotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.AppearancePrint.CustomTotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                        pivotGridView1.AppearancePrint.GrandTotalCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }

                }
            }
        }

        public static void GridSetFontColor(this PivotGridControl gridView1, PivotGridHitInfo hitInfo, Color fontColor, bool IsAppearance = true)
        {
            if (gridView1 is PivotGridControl)
            {
                // var result = MessageBox.Show("Set Font for Grid Appearance? (Yes) or Print Appearance? (No)", "Set Font", MessageBoxButtons.YesNoCancel);
                if (IsAppearance)
                {
                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        gridView1.Appearance.ColumnHeaderArea.ForeColor = fontColor;
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        gridView1.Appearance.FieldValue.ForeColor = fontColor;

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        gridView1.Appearance.Cell.ForeColor = fontColor;
                        gridView1.Appearance.GrandTotalCell.ForeColor = fontColor;

                        gridView1.Appearance.TotalCell.ForeColor = fontColor;
                        gridView1.Appearance.CustomTotalCell.ForeColor = fontColor;

                    }

                }
                else //if Print Appearance
                {

                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        gridView1.AppearancePrint.FieldHeader.ForeColor = fontColor;
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        gridView1.AppearancePrint.FieldValue.ForeColor = fontColor;

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        gridView1.AppearancePrint.Cell.ForeColor = fontColor;
                        gridView1.AppearancePrint.GrandTotalCell.ForeColor = fontColor;
                        gridView1.AppearancePrint.TotalCell.ForeColor = fontColor;
                        gridView1.AppearancePrint.CustomTotalCell.ForeColor = fontColor;

                        // gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }

                }
            }
        }

        public static void GridFontGrowOrShrink(this PivotGridControl gridView1, bool IsGrow = true)
        {
            if (gridView1 is PivotGridControl)
            {


                if (IsGrow)
                {
                    gridView1.Appearance.MakeCaptionBigger();
                }
                else
                {
                    gridView1.Appearance.MakeCaptionSmaller();
                }

            }
        }

        public static void GridFontGrowOrShrink(this PivotGridControl gridView1, PivotGridHitInfo hitInfo, bool IsGrow = true)
        {
            if (gridView1 is PivotGridControl)
            {


                if (IsGrow)
                {
                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        gridView1.Appearance.ColumnHeaderArea.MakeCaptionBigger();
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        gridView1.Appearance.FieldValue.MakeCaptionBigger();

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        gridView1.Appearance.GrandTotalCell.MakeCaptionBigger();
                        gridView1.Appearance.TotalCell.MakeCaptionBigger();
                        gridView1.Appearance.CustomTotalCell.MakeCaptionBigger();

                        // gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                }
                else
                {
                    if (hitInfo.HitTest == PivotGridHitTest.HeadersArea)
                    {
                        gridView1.Appearance.ColumnHeaderArea.MakeCaptionSmaller();
                    }

                    if (hitInfo.HitTest == PivotGridHitTest.Value)
                    {
                        gridView1.Appearance.FieldValue.MakeCaptionSmaller();

                    }
                    if (hitInfo.HitTest == PivotGridHitTest.Cell)
                    {
                        gridView1.Appearance.GrandTotalCell.MakeCaptionSmaller();
                        gridView1.Appearance.TotalCell.MakeCaptionSmaller();
                        gridView1.Appearance.CustomTotalCell.MakeCaptionSmaller();

                        // gridView1.Appearance.FocusedCell.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    }
                }

            }
        }


        private static void setColumnCellPrintFont(this PivotGridControl view, object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                //  McGridColumn col = menuItem.Tag as McGridColumn;
                //   if (col != null)
                //   {
                FontDialog fontDlg = new FontDialog();
                fontDlg.Font = view.Appearance.FieldValue.Font;


                // fontDlg.Font = view.Appearance.FieldHeader.Font;


                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.FontMustExist = true;
                fontDlg.AllowSimulations = true;
                fontDlg.ShowDialog();
                //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                view.AppearancePrint.FieldValue.Font = fontDlg.Font;
                // this.Priycol.PrintAppearanceCell.Font = fontDlg.Font;

                //  }

            }

        }

        private static void setColumnHeaderPrintFont(this PivotGridControl view, object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                //  McGridColumn col = menuItem.Tag as McGridColumn;
                //   if (col != null)
                //   {

                FontDialog fontDlg = new FontDialog();
                fontDlg.Font = view.Appearance.FieldHeader.Font;


                //fontDlg.Font = view.Appearance.FieldHeader.Font;


                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.FontMustExist = true;
                fontDlg.AllowSimulations = true;
                fontDlg.ShowApply = true;
                fontDlg.ShowColor = true;
                fontDlg.ShowEffects = true;
                fontDlg.ShowDialog();

                //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                view.AppearancePrint.FieldHeader.Font = fontDlg.Font;


            }

        }
    




        #endregion "PivotGrid Extensions"


        #region "Report Generation"
        public static void PrintPreview(this Enterprise.Controls.InheritedControls.GridView gridView1, XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(gridView1);
            ReportHelper.InitReport(report);
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
            //ReportDesignTool designTool = new ReportDesignTool(report);
            //designTool.ShowDesignerDialog();
            //McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report);

        }

        public static void DesignReport(this Enterprise.Controls.InheritedControls.GridView gridView1, XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(gridView1);
            ReportHelper.InitReport(report);
            //ReportPrintTool printTool = new ReportPrintTool(report);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(report);
            designTool.ShowDesignerDialog();
            McREAD.Utilities.CFunctions.SaveReportLayout(xfrm.Name, report, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        #endregion



        #region Pivot GridHelper

//       public static void GridFontGrowOrShrink(this GridView gridView1, bool IsGrow = true)
//        {
//            if (gridView1 is GridView)
//            {
//                float currentHeaderSize = gridView1.Appearance.HeaderArea.Font.Size;
//                float currentRowSize = gridView1.Appearance.DataHeaderArea.Font.Size;
//                float currentFocusedRowSize = gridView1.Appearance.ColumnHeaderArea.Font.Size;

//                if (IsGrow)
//                {
//                    currentRowSize += 1.0F;
//                    currentHeaderSize += 1.0F;
//                    currentFocusedRowSize += 1.0F;
//                }
//                else
//                {
//                    currentRowSize -= 1.0F;
//                    currentHeaderSize -= 1.0F;
//                    currentFocusedRowSize -= 1.0F;
//                }

//                Font headerFont = gridView1.Appearance.HeaderArea.Font;
//                Font rowFont = gridView1.Appearance.DataHeaderArea.Font;
//                Font focusedFont = gridView1.Appearance.ColumnHeaderArea.Font;


//                gridView1.Appearance.HeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
//                gridView1.Appearance.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
//                gridView1.Appearance.ColumnHeaderArea.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);

//                // gridView1.AppearancePrint.HeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
//                //  gridView1.AppearancePrint.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
//                //  gridView1.AppearancePrint.GroupRow.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

//            }
//        }


        public static void GridFontGrowOrShrink(this DevExpress.XtraPivotGrid.PivotGridControl gridView1, GridHitInfo hitInfo, bool IsGrow = true)
        {
            if (gridView1 is DevExpress.XtraPivotGrid.PivotGridControl)
            {

                //float currentHeaderSize = gridView1.Appearance.HeaderPanel.Font.Size;
                //float currentRowSize = gridView1.Appearance.Row.Font.Size;
                //float currentFocusedRowSize = gridView1.Appearance.FocusedRow.Font.Size;
                //float currentGroupRowSize = gridView1.Appearance.GroupRow.Font.Size;

                float currentHeaderSize = gridView1.Appearance.HeaderArea.Font.Size;
                float currentRowSize = gridView1.Appearance.DataHeaderArea.Font.Size;
                float currentFocusedRowSize = gridView1.Appearance.ColumnHeaderArea.Font.Size;


                if (IsGrow)
                {
                    currentRowSize += 1.0F;
                    currentHeaderSize += 1.0F;
                    currentFocusedRowSize += 1.0F;
                    // currentGroupRowSize += 1.0F;
                }
                else
                {
                    currentRowSize -= 1.0F;
                    currentHeaderSize -= 1.0F;
                    currentFocusedRowSize -= 1.0F;
                    // currentGroupRowSize -= 1.0F;
                }

                //Font headerFont = gridView1.Appearance.HeaderPanel.Font;
                //Font rowFont = gridView1.Appearance.Row.Font;
                //Font focusedRowFont = gridView1.Appearance.FocusedRow.Font;
                //Font GroupRowFont = gridView1.Appearance.GroupRow.Font;

                Font headerFont = gridView1.Appearance.HeaderArea.Font;
                Font rowFont = gridView1.Appearance.DataHeaderArea.Font;
                Font focusedFont = gridView1.Appearance.ColumnHeaderArea.Font;




                if (hitInfo.InColumnPanel)
                    gridView1.Appearance.HeaderArea.Font = new Font(headerFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);
                if (hitInfo.InRowCell || hitInfo.InRow)
                {
                    gridView1.Appearance.DataHeaderArea.Font = new Font(rowFont.Name, currentHeaderSize, rowFont.Style, rowFont.Unit);
                    gridView1.Appearance.ColumnHeaderArea.Font = new Font(rowFont.Name, currentRowSize, rowFont.Style, rowFont.Unit);
                }

                //if (hitInfo.InGroupRow)
                //    gridView1.AppearancePrint.GroupRow.Font = new Font(GroupRowFont.Name, currentHeaderSize, headerFont.Style, headerFont.Unit);

            }
        }




        #endregion

        #region "SearchLookUpEdit"

        public static void RestoreGridLayout(this SearchLookUpEdit searchLookUpEdit, string name, string viewName = null)
        {
            DevExpress.Utils.OptionsLayoutGrid options;
            if (searchLookUpEdit != null)
            {
                options = new DevExpress.Utils.OptionsLayoutGrid();
                options.StoreAppearance = true;
                options.StoreVisualOptions = true;
                options.StoreAllOptions = true;
                options.StoreFormatRules = true;
                options.Columns.StoreAllOptions = false;
                options.Columns.StoreAppearance = true;
                options.Columns.StoreLayout = true;

                string parentFormName = "";
              //  var typ = searchLookUpEdit.Properties.View.GetPropertyValue("ParentFormName");
                parentFormName = searchLookUpEdit.Properties.View.GetType().GetProperty("ParentFormName") != null ? searchLookUpEdit.Properties.View.GetType().GetPropertyValue("ParentFormName") as string: "";

                GridView view = searchLookUpEdit.Properties.View;              
                    view = searchLookUpEdit.Properties.View; 
                if (viewName == null)
                {
                    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
                else
                {
                    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentFormName + name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }

                view.OptionsFilter.Reset();
            }
        }
      

        public static void RestoreGridLayout(this McSearchLookUpEdit searchLookUpEdit, string name, string viewName = null)
        {            
            //var popupForm = searchLookUpEdit.Properties.PopupFormSize.FindForm();
            //if (popupForm != null)
            //{
            //    popupForm.FormBorderStyle = FormBorderStyle.Sizable;
            //    popupForm.Resize += (s, args) =>
            //    {
            //        lookup.Properties.PopupFormSize = popupForm.Size;
            //    };
            //}
            DevExpress.Utils.OptionsLayoutGrid options;
            if (searchLookUpEdit != null)
            {
                options = new DevExpress.Utils.OptionsLayoutGrid();
                options.StoreAppearance = true;
                options.StoreVisualOptions = true;
                options.StoreAllOptions = true;
                options.StoreFormatRules = true;
                options.Columns.StoreAllOptions = false;
                options.Columns.StoreAppearance = true;
                options.Columns.StoreLayout = true;

                string parentFormName = "";
              //  var typ = searchLookUpEdit.Properties.View.GetPropertyValue("ParentFormName");
                parentFormName = searchLookUpEdit.Properties.View.GetType().GetProperty("ParentFormName") != null ? searchLookUpEdit.Properties.View.GetType().GetPropertyValue("ParentFormName") as string: "";

                McGridView view = searchLookUpEdit.Properties.View as McGridView;
                if (viewName == null)
                {
                    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
                else
                {
                    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentFormName + name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }

                view.OptionsFilter.Reset();
            }
        }
      
        //public static void RestoreGridLayout(this LookUpEdit searchLookUpEdit, string name, string viewName = null)
        //{
        //    DevExpress.Utils.OptionsLayoutGrid options;
        //    if (searchLookUpEdit != null)
        //    {
        //        options = new DevExpress.Utils.OptionsLayoutGrid();
        //        options.StoreAppearance = true;
        //        options.StoreVisualOptions = true;
        //        options.StoreAllOptions = true;
        //        options.StoreFormatRules = true;
        //        options.Columns.StoreAllOptions = false;
        //        options.Columns.StoreAppearance = true;
        //        options.Columns.StoreLayout = true;

        //        GridView view = searchLookUpEdit.Properties.View;
        //        if (viewName == null)
        //        {
        //            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //            //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //        }
        //        else
        //        {
        //            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //            //  McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //        }

        //        view.OptionsFilter.Reset();
        //    }
        //}
      
   
        
        //public static void RestoreGridLayout(this LookUpEdit searchLookUpEdit, string name, string viewName = null)
        //     {
        //         GridView view = searchLookUpEdit.Properties.View;
        //         if (viewName == null)
        //             McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //         else
        //             McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        //         view.OptionsFilter.Reset();
        //     }

        public static void SaveGridLayout(this SearchLookUpEdit searchLookUpEdit, string name, string viewName = null, bool IsSaveFilter=false)
        {
            if (searchLookUpEdit != null)
            {
                string parentFormName = "";
                parentFormName = searchLookUpEdit.Properties.View.GetType().GetProperty("ParentFormName") != null ? searchLookUpEdit.Properties.View.GetType().GetPropertyValue("ParentFormName") as string : "";
                GridView view = searchLookUpEdit.Properties.View;
                if (!IsSaveFilter)
                    view.FindFilterText = null;
                if (viewName == null)
                {
                    McREAD.Utilities.CFunctions.SaveLayoutToXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
                else
                {
                    McREAD.Utilities.CFunctions.SaveLayoutToXML(parentFormName + name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentFormName + name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                }
            }
        }


        public static void SaveGridLayout(this McSearchLookUpEdit searchLookUpEdit, string name, string viewName = null, bool isSaveFilter=false)
        {
            if (searchLookUpEdit != null)
            {
                string popName = $"{name}{searchLookUpEdit.Name}";
                string parentFormName = "";
                parentFormName = searchLookUpEdit.Properties.View.GetType().GetProperty("ParentFormName") != null ? searchLookUpEdit.Properties.View.GetType().GetPropertyValue("ParentFormName") as string : "";
                McGridView view = searchLookUpEdit.Properties.View as McGridView;

                //var settings = SettingsHelper.LoadSettings();
                //settings.ControlSizes[popName] = searchLookUpEdit.Properties.PopupFormSize;
                //SettingsHelper.SaveSettings(settings);


                if (!isSaveFilter)
                    view.FindFilterText = null;
                if (viewName == null)
                {
                    McREAD.Utilities.CFunctions.SaveLayoutToXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentFormName + name + view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
                else
                {
                    McREAD.Utilities.CFunctions.SaveLayoutToXML(parentFormName + name, view, viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentFormName + name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                }
            }
        }


        public static string GetFindText(this SearchLookUpEdit searchLookupEdit)
        {
            string retValue = "";
            IPopupControlEx popupControl = searchLookupEdit as IPopupControlEx;
            PopupSearchLookUpEditForm popupWindow = (PopupSearchLookUpEditForm)popupControl.PopupWindow;
            SearchEditLookUpPopup control;
            foreach (var item in popupWindow.Controls)
            {
                if (item is SearchEditLookUpPopup)
                {
                    control = (SearchEditLookUpPopup)item;
                    retValue = control.FindTextBox.Text;
                    break;
                }
            }
            return retValue;
        }
        public static void SetFindText(this SearchLookUpEdit searchLookupEdit, string findText)
        {
            IPopupControlEx popupControl = searchLookupEdit as IPopupControlEx;
            PopupSearchLookUpEditForm popupWindow = (PopupSearchLookUpEditForm)popupControl.PopupWindow;
            SearchEditLookUpPopup control = (SearchEditLookUpPopup)popupWindow.Controls[2];
            control.FindTextBox.Text = findText;
        }

        #endregion

        #region "GridView Functions"


        static GridHitInfo gHitInfo;
        static DXSubMenuItem subMenuRoles = new DXSubMenuItem("Grant Role Access");
        static DXSubMenuItem subMenuUsers = new DXSubMenuItem("Grant User Access");


        static DevExpress.XtraGrid.Views.Grid.GridView gView;
        public static void GridView_PopupMenuShowing(this DevExpress.XtraGrid.Views.Grid.GridView view, object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            gHitInfo = e.HitInfo;

            gView = view;

  
            DXSubMenuItem subMenuFont = new DXSubMenuItem("Font Settings");
            DXSubMenuItem subMenuHorizontalAlignment = new DXSubMenuItem("Horizontal Alignment");
            DXSubMenuItem subMenuVerticalAlignment = new DXSubMenuItem("Vertical Alignment");

            DXSubMenuItem subMenuLayout = new DXSubMenuItem("Layout Settings");

            if (e.HitInfo.InDataRow)
            {
                subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Larger", gridFontsLarger_Click, DXMenuItemPriority.Normal) { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Smaller", gridFontsSmaller));
                subMenuFont.Items.Add(new DXMenuItem("Fonts Larger") { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Fonts Smaller"));
                subMenuFont.Items.Add(new DXMenuItem("Set Grid Font", setGridFont) { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Set Print Font", setPrintFont));
            }

            if (e.HitInfo.InColumnPanel)
            {
                if (e.HitInfo.Column != null)
                    if (e.HitInfo.Column.Fixed == FixedStyle.None)
                    {
                        DXMenuItem dxColumnLeftFreeze = new DXMenuItem("Freeze Left", freezeLeft);
                        dxColumnLeftFreeze.Tag = e.HitInfo.Column;
                        e.Menu.Items.Add(dxColumnLeftFreeze);

                        DXMenuItem dxColumnRightFreeze = new DXMenuItem("Freeze Right", freezeRight);
                        dxColumnRightFreeze.Tag = e.HitInfo.Column;
                        e.Menu.Items.Add(dxColumnRightFreeze);
                    }
                    else
                    {
                        DXMenuItem dxColumnUnfreeze = new DXMenuItem("UnFreeze Column", UnfreezeColumn);
                        dxColumnUnfreeze.Tag = e.HitInfo.Column;
                        e.Menu.Items.Add(dxColumnUnfreeze);
                    }

                subMenuFont.Items.Add(new DXMenuItem("Set Header Font", setHeaderFont));
                subMenuFont.Items.Add(new DXMenuItem("Set Print Header Font", setPrintHeaderFont));

                DXMenuItem dxResetColumnHeaderFont = new DXMenuItem("Reset Column Header Font", resetColumnHeaderFont) { BeginGroup = true };
                dxResetColumnHeaderFont.Tag = e.HitInfo.Column;
                subMenuFont.Items.Add(dxResetColumnHeaderFont);

                //DXMenuItem dxColumnCellFont = new DXMenuItem("Set Column Cell Font", setColumnCellFont);
                //dxColumnCellFont.Tag = e.HitInfo.Column;
                //subMenuFont.Items.Add(dxColumnCellFont);

                DXMenuItem dxResetColumnCellFont = new DXMenuItem("ReSet Column Cell Font", resetColumnCellFont);
                dxResetColumnCellFont.Tag = e.HitInfo.Column;
                subMenuFont.Items.Add(dxResetColumnCellFont);

                DXMenuItem dxLeft = new DXMenuItem("Left", setHorizontalLeftAlignment);
                dxLeft.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxLeft);
                DXMenuItem dxCenter = new DXMenuItem("Center", setHorizontalCenterAlignment);
                dxCenter.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxCenter);
                DXMenuItem dxRight = new DXMenuItem("Right", setHorizontalRightAlignment);
                dxRight.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxRight);
                DXMenuItem dxDefault = new DXMenuItem("Default", setHorizontalDefaultAlignment);
                dxDefault.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxDefault);

                DXMenuItem dxVLeft = new DXMenuItem("Top", setVerticalTopAlignment);
                dxVLeft.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVLeft);
                DXMenuItem dxVCenter = new DXMenuItem("Center", setVerticalCenterAlignment);
                dxVCenter.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVCenter);
                DXMenuItem dxVRight = new DXMenuItem("Bottom", setVerticalBottomAlignment);
                dxVRight.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVRight);
                DXMenuItem dxVDefault = new DXMenuItem("Bottom", setVerticalDefaultAlignment);
                dxVDefault.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVDefault);
                //subMenuHorizontalAlignment.Items.Add(new DXMenuItem("Right", setHorizontalRightAlignment));
                // subMenuFont.Items.Add(new DXMenuItem("Rename Column Header", renameColumnHeader));
                //   DXEditMenuItem dxMi = new DXEditMenuItem("New Header Caption", new RepositoryItemTextEdit(),
                // new EventHandler(OnEditValueChanged), null, null, 100, 0);
                //       dxMi.Tag = e.HitInfo.Column;
                //  e.Menu.Items.Add(dxMi);
            }

            subMenuLayout.Items.Add(new DXMenuItem("Save Layout", SaveGridLayout) { BeginGroup = true });
            subMenuLayout.Items.Add(new DXMenuItem("Save Appearance", saveAppearanceLayout));
            subMenuLayout.Items.Add(new DXMenuItem("Save Print Appearance", savePrintAppearanceLayout));
            subMenuLayout.Items.Add(new DXMenuItem("Reset View", resetGridView));
            subMenuLayout.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));
            if (e.HitInfo.InColumnPanel)
            {
                subMenuLayout.Items.Add(new DXMenuItem("Allowed Users", setAllowedUsers));
                subMenuLayout.Items.Add(new DXMenuItem("Allowed Access Roles", setAllowedAccessRoles));
                subMenuLayout.Items.Add(subMenuHorizontalAlignment);
                subMenuLayout.Items.Add(subMenuVerticalAlignment);
            }
            if (e.Menu == null)
                e.Menu = new DevExpress.XtraGrid.Menu.GridViewMenu(view);

            e.Menu.Items.Add(new DXMenuItem("Print Preview", printPreview));

            if (Enterprise.Controls.Globals.IsConfigure)
            {
                e.Menu.Items.Add(new DXMenuItem("Design Grid", designGrid));
                e.Menu.Items.Add(new DXMenuItem("Design Report", designReport));
            }

            subMenuFont.Items.Add(new DXMenuItem("Set GridPart Font", ChangeGridPartFont) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Set PrintPart Font", ChangePrintPartFont));

            e.Menu.Items.Add(new DXMenuItem("Customize Grid Appearance", custommizeGridAppearance));
            e.Menu.Items.Add(subMenuFont);
            e.Menu.Items.Add(subMenuLayout);

        }

        private  static void UnfreezeColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                GridColumn col = menuItem.Tag as GridColumn;
                if (col != null)
                    col.Fixed = FixedStyle.None;
            }
        }

        private static void freezeRight(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                GridColumn col = menuItem.Tag as GridColumn;
                if (col != null)
                {
                    if (col.Fixed != FixedStyle.Right)
                        col.Fixed = FixedStyle.Right;
                    else
                        col.Fixed = FixedStyle.None;



                }

            }
        }

        private static void freezeLeft(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                GridColumn col = menuItem.Tag as GridColumn;
                if (col != null)
                {
                    if (col.Fixed != FixedStyle.Left)
                        col.Fixed = FixedStyle.Left;
                    else
                        col.Fixed = FixedStyle.None;



                }

            }
        }

        public static void GridView_PopupMenuShowing(this Enterprise.Controls.InheritedControls.GridView view, object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            gHitInfo = e.HitInfo;

            gView = view;

            DXSubMenuItem subMenuFont = new DXSubMenuItem("Font Settings");
            DXSubMenuItem subMenuHorizontalAlignment = new DXSubMenuItem("Horizontal Alignment");
            DXSubMenuItem subMenuVerticalAlignment = new DXSubMenuItem("Vertical Alignment");

            DXSubMenuItem subMenuLayout = new DXSubMenuItem("Layout Settings");

            if (e.HitInfo.InDataRow)
            {
                subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Larger", gridFontsLarger_Click, DXMenuItemPriority.Normal) { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Smaller", gridFontsSmaller));
                subMenuFont.Items.Add(new DXMenuItem("Fonts Larger") { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Fonts Smaller"));
                subMenuFont.Items.Add(new DXMenuItem("Set Grid Font", setGridFont) { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Set Print Font", setPrintFont));
            }

            if (e.HitInfo.InColumnPanel)
            {
                subMenuFont.Items.Add(new DXMenuItem("Set Header Font", setHeaderFont) { BeginGroup = true });
                subMenuFont.Items.Add(new DXMenuItem("Set Print Header Font", setPrintHeaderFont));

                //DXMenuItem dxColumnHeaderFont = new DXMenuItem("Set Column Header Font", setColumnHeaderFont) { BeginGroup = true };
                //dxColumnHeaderFont.Tag = e.HitInfo.Column;
                //subMenuFont.Items.Add(dxColumnHeaderFont);

                DXMenuItem dxResetColumnHeaderFont = new DXMenuItem("Reset Column Header Font", resetColumnHeaderFont) { BeginGroup = true };
                dxResetColumnHeaderFont.Tag = e.HitInfo.Column;
                subMenuFont.Items.Add(dxResetColumnHeaderFont);

                //DXMenuItem dxColumnCellFont = new DXMenuItem("Set Column Cell Font", setColumnCellFont);
                //dxColumnCellFont.Tag = e.HitInfo.Column;
                //subMenuFont.Items.Add(dxColumnCellFont);

                DXMenuItem dxResetColumnCellFont = new DXMenuItem("ReSet Column Cell Font", resetColumnCellFont);
                dxResetColumnCellFont.Tag = e.HitInfo.Column;
                subMenuFont.Items.Add(dxResetColumnCellFont);

                DXMenuItem dxLeft = new DXMenuItem("Left", setHorizontalLeftAlignment);
                dxLeft.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxLeft);
                DXMenuItem dxCenter = new DXMenuItem("Center", setHorizontalCenterAlignment);
                dxCenter.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxCenter);
                DXMenuItem dxRight = new DXMenuItem("Right", setHorizontalRightAlignment);
                dxRight.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxRight);
                DXMenuItem dxDefault = new DXMenuItem("Default", setHorizontalDefaultAlignment);
                dxDefault.Tag = e.HitInfo.Column;
                subMenuHorizontalAlignment.Items.Add(dxDefault);

                DXMenuItem dxVLeft = new DXMenuItem("Top", setVerticalTopAlignment);
                dxVLeft.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVLeft);
                DXMenuItem dxVCenter = new DXMenuItem("Center", setVerticalCenterAlignment);
                dxVCenter.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVCenter);
                DXMenuItem dxVRight = new DXMenuItem("Bottom", setVerticalBottomAlignment);
                dxVRight.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVRight);
                DXMenuItem dxVDefault = new DXMenuItem("Bottom", setVerticalDefaultAlignment);
                dxVDefault.Tag = e.HitInfo.Column;
                subMenuVerticalAlignment.Items.Add(dxVDefault);
                //subMenuHorizontalAlignment.Items.Add(new DXMenuItem("Right", setHorizontalRightAlignment));
                // subMenuFont.Items.Add(new DXMenuItem("Rename Column Header", renameColumnHeader));
             //   DXEditMenuItem dxMi = new DXEditMenuItem("New Header Caption", new RepositoryItemTextEdit(),
       // new EventHandler(OnEditValueChanged), null, null, 100, 0);
         //       dxMi.Tag = e.HitInfo.Column;
                //  e.Menu.Items.Add(dxMi);
            }

            subMenuLayout.Items.Add(new DXMenuItem("Save Layout", SaveGridLayout) { BeginGroup = true });
            subMenuLayout.Items.Add(new DXMenuItem("Save Appearance", saveAppearanceLayout));
            subMenuLayout.Items.Add(new DXMenuItem("Save Print Appearance", savePrintAppearanceLayout));
            subMenuLayout.Items.Add(new DXMenuItem("Reset View", resetGridView));
            subMenuLayout.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));
            if (e.HitInfo.InColumnPanel)
            {
                subMenuLayout.Items.Add(new DXMenuItem("Allowed Users", setAllowedUsers));
                subMenuLayout.Items.Add(new DXMenuItem("Allowed Access Roles", setAllowedAccessRoles));
                subMenuLayout.Items.Add(subMenuHorizontalAlignment);
                subMenuLayout.Items.Add(subMenuVerticalAlignment);
            }
            if (e.Menu == null)
                e.Menu = new DevExpress.XtraGrid.Menu.GridViewMenu(view);

            e.Menu.Items.Add(new DXMenuItem("Print Preview", printPreview));

            if (Enterprise.Controls.Globals.IsConfigure)
            {
                e.Menu.Items.Add(new DXMenuItem("Design Grid", designGrid));
                e.Menu.Items.Add(new DXMenuItem("Design Report", designReport));
            }

            subMenuFont.Items.Add(new DXMenuItem("Set GridPart Font", ChangeGridPartFont) { BeginGroup = true });
            subMenuFont.Items.Add(new DXMenuItem("Set PrintPart Font", ChangePrintPartFont));

            e.Menu.Items.Add(new DXMenuItem("Customize Grid Appearance", custommizeGridAppearance));
            e.Menu.Items.Add(subMenuFont);
            e.Menu.Items.Add(subMenuLayout);


        }


        private static void setColumnHeaderCaption(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.Caption = "Test";

                }

            }
        }

        private static void setColumnCellFont(this DevExpress.XtraGrid.Views.Grid.GridView view, object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font =view.Appearance.Row.Font;


                    fontDlg.Font = view.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowDialog();
                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.AppearanceCell.Font = fontDlg.Font;

                }

            }

        }

        private static void setColumnHeaderFont(this DevExpress.XtraGrid.Views.Grid.GridView view, object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {

                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font = view.Appearance.Row.Font;


                    fontDlg.Font = view.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.AppearanceHeader.Font = fontDlg.Font;


                }

            }
        }

        private static void resetColumnHeaderFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.Reset();


                }

            }
        }
        private static void resetColumnCellFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceCell.Reset();


                }

            }
        }
        private  static void setHorizontalRightAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                        col1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    }
                }
            }

        }

        private static void setHorizontalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                        col1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    }
                }
            }
        }

        private static void setHorizontalLeftAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                        col1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    }
                }
            }
        }

        private static void setHorizontalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                        col1.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    }
                }

            }
        }

        private static void setVerticalBottomAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                        col1.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    }
                }

            }

        }

        private static void setVerticalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                        col1.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    }
                }
            }
        }

        private  static void setVerticalTopAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                        col1.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    }
                }
            }
        }
        private static void setVerticalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                }
                else
                {
                    GridColumn col1 = menuItem.Tag as GridColumn;
                    if (col1 != null)
                    {
                        col1.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                        col1.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    }
                }
            }
        }
        private static void setAllowedUsers(object sender, EventArgs e)
        {
            //GridView view = (GridView)sender;
            //subMenuUsers.Items.Clear();
            //foreach (Enterprise.Types.GeneratedTypes.XPO.Personnel user in FormHelper.ProgramUsers)
            //{
            //    if (gHitInfo.Column != null)
            //    {
            //        gHitInfo.Column.Tag = view.ParentView.Name;
            //        object[] obj = { user.PersonnelId, gHitInfo.Column }; //pass aas array to gridcolumn Tag property
            //        AppendToUsersMenu(user.Username, user.PersonnelId.ToString(), FormHelper.HasColumnAccess(gHitInfo.Column.FieldName, view.ParentView.Name, user.PersonnelId), columnObject: obj);
            //    }
            //}
        }

        private static void setAllowedAccessRoles(object sender, EventArgs e)
        {
            //GridView view = (GridView)sender;

            //subMenuRoles.Items.Clear();
            //foreach (Enterprise.Types.Generated.XPO.Enterprise.AccessRole role in FormHelper.ProgramRoles)
            //{
            //    // DXMenuItem dxColumnCellFont = new DXMenuItem("Set Column Cell Font", setColumnCellFont);
            //    if (gHitInfo.Column != null)
            //    {
            //        //   object[] obj = { role.AccessRoleId, gHitInfo.Column };
            //        //   gHitInfo.Column.Tag = obj;
            //        gHitInfo.Column.Tag = view.ParentView.Name;
            //        object[] obj = { role.AccessRoleId, gHitInfo.Column }; //pass aas array to gridcolumn Tag property

            //        AppendToRolesMenu(role.Description, role.AccessRoleId.ToString(), FormHelper.HasColumnAccess(role.AccessRoleId.ToString(), gHitInfo.Column.FieldName, view.ParentView.Name), columnObject: obj);
            //    }
            //}
        }

        private static void AppendToRolesMenu(string Caption, string itemName, bool HasAccess, object[] columnObject)
        {
            if (Caption != null)
            {
                DXMenuCheckItem roleGrant = new DXMenuCheckItem(Caption);
                //roleGrant.Tag = itemName;
                //roleGrant..ButtonStyle = BarButtonStyle.Check;
                roleGrant.Click += RoleGrant_Click;
                roleGrant.Tag = columnObject;
                roleGrant.Checked = HasAccess;
                subMenuRoles.Items.Add(roleGrant);
            }
            else
            {

            }
        }

        private static void UserGrant_Click(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                object[] obj = menuItem.Tag as object[];
                McGridColumn col = obj[1] as McGridColumn;

                bool hasAccess = FormHelper.HasColumnAccess(controlName: col.FieldName, getType: col.Tag as string, PersonnelId: (int)obj[0]);

                FormHelper.SetColumnPermission(controlName: col.FieldName, getType: col.Tag as string, caption: col.Caption, PersonnelId: (int)obj[0], IsVisible: !hasAccess, IsEnabled: !hasAccess);

            }
        }

        private static void AppendToUsersMenu(string Username, string itemName, bool HasAccess, object[] columnObject)
        {
            if (Username != null)
            {
                DXMenuCheckItem userGrant = new DXMenuCheckItem(Username);
                // userGrant.Caption = itemName;
                // userGrant.ButtonStyle = BarButtonStyle.Check;
                userGrant.Click += UserGrant_Click;
                userGrant.Tag = columnObject;
                userGrant.Checked = HasAccess;

                subMenuUsers.Items.Add(userGrant);
            }
            else
            {

            }
        }

        private static void RoleGrant_Click(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                object[] obj = menuItem.Tag as object[];
                McGridColumn col = obj[1] as McGridColumn;
                bool hasAccess = FormHelper.HasColumnAccess(accessRoleId: obj[0].ToString(), controlName: col.FieldName, getType: col.Tag.ToString());

                FormHelper.SetColumnPermission(accessRoleId: (int)obj[0], controlName: col.FieldName, getType: col.Tag.ToString(), caption: col.Caption, IsVisible: !hasAccess, IsEnabled: !hasAccess);

            }
        }
        private static void loadGridLayout(object sender, EventArgs e)
        {
           gView.RestoreLayout();

        }

        private static void renameColumnHeader(object sender, EventArgs e)
        {
           // this.ChangeColumnCaption(gHitInfo);
        }

        private static void ChangeColumnCaption(GridHitInfo gHitInfo)
        {
          // gHitInfo.Column.Caption = "ColumnHeader " + gHitInfo.Column.FieldName;
        }

        private static void custommizeGridAppearance( object sender, EventArgs e)
        {
            //new GridViewApperanceForm(gView).Show();
        }

        private  static void printPreview(object sender, EventArgs e)
        {
           //gView.PrintPreview();
        }

        private static void designGrid(object sender, EventArgs e)
        {
            var frm = gView as IGridView;
            // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
            if (frm == null) return;
            frm.DesignGrid();
           // gView.DesignGrid();
        }

        private static void designReport(object sender, EventArgs e)
        {
            //var frm = gView as IGridView;
            //// var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;
            //if (frm == null) return;
            //frm.DesignReport(frm);
        }

        private static void resetGridView( object sender, EventArgs e)
        {
            gView.ResetGridView();
        }

        private static void savePrintAppearanceLayout(object sender, EventArgs e)
        {
            gView.SavePrintAppearance();
        }

        private static void saveAppearanceLayout(object sender, EventArgs e)
        {
           gView.SaveAppearance();
        }

        private  static void SaveGridLayout( object sender, EventArgs e)
        {
           gView.SaveLayout();
        }

        private static void setPrintHeaderFont( object sender, EventArgs e)
        {
           gView.SetPrintHeaderFont();
        }

        private static void setHeaderFont(object sender, EventArgs e)
        {
            gView.SetHeaderFont();
        }

        private static void setPrintFont(object sender, EventArgs e)
        {
            gView.SetPrintFont();
        }

        private static void setGridFont(object sender, EventArgs e)
        {
            gView.SetGridFont();
        }

        private static void gridFontsLarger_Click(object sender, EventArgs e)
        {
           gView.GridFontGrowOrShrink(true);
        }
        private static void gridFontsSmaller( object sender, EventArgs e)
        {
            gView.GridFontGrowOrShrink(false);
        }


        private  static void saveGridLayout(object sender, EventArgs e)
        {
            gView.SaveLayout();
        }

        public static void SaveLayout(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            SaveColumnLayout(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public  static void RestoreLayout(this DevExpress.XtraGrid.Views.Grid.GridView view, bool IsRestoreFromCommon=false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            RestoreColumnLayout(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }


        public static void RestoreColumnLayout(string name, BaseView grd, string viewName = null, string HomeFolder = "", bool isResetDefaults = false, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {         
            object IsVariableFormat = null;
            if (grd is GridView)
            {
                foreach (GridColumn column in ((GridView)grd).Columns)
                {
                    var getType = column.ColumnType;

                    if (getType.ToString().Contains("Decimal") || getType.ToString().Contains("Double"))
                    {
                        if (column is McGridColumn)
                        {
                            var mcCol = column as McGridColumn;
                            string strKey = $"Software\\McREAD\\{System.Windows.Forms.Application.ProductName}\\{name}\\{column.Name}";
                            IsVariableFormat = null;
                            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "VariableDisplayFormat", ref IsVariableFormat);
                            if (IsVariableFormat != null)
                            {
                                if (!Convert.ToBoolean(IsVariableFormat))
                                    mcCol.IsVariableDisplayFormat = false;
                                else
                                    mcCol.IsVariableDisplayFormat = true;
                            }
                            else
                                mcCol.IsVariableDisplayFormat = false;
                        }
                    }
                }
            }
        }
 
     
        public static void SaveColumnLayout(string name, BaseView grd, string viewName = null, string HomeFolder = "", bool isResetDefaults = false, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")        
        {
            object IsVariableFormat = null;
            if (grd is GridView)
            {
                foreach (GridColumn column in ((GridView)grd).Columns)
                {
                    var getType = column.ColumnType;

                    if (getType.ToString().Contains("Decimal") || getType.ToString().Contains("Double"))
                    {
                        if (column is McGridColumn)
                        {
                            var mcCol = column as McGridColumn;
                            string strKey = $"Software\\McREAD\\{System.Windows.Forms.Application.ProductName}\\{name}\\{column.Name}";
                            IsVariableFormat = null;
    
                            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "VariableDisplayFormat", ref IsVariableFormat);

                            if (mcCol.IsVariableDisplayFormat  ||  IsVariableFormat != null)
                            {
                                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "VariableDisplayFormat", mcCol.IsVariableDisplayFormat, RegistryValueKind.DWord);
                            }
                        }
                    }
                }
            }
        }
    
        
        private static void ChangeGridPartFont(object sender, EventArgs e)
        {
            // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;

            gView.ChangeGridFont(gHitInfo);

        }

        private static void ChangePrintPartFont(object sender, EventArgs e)
        {
            gView.ChangePrintFont(gHitInfo);
        }


        public static void ChangePrintFont(this DevExpress.XtraGrid.Views.Grid.GridView view, GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            if (hitInfo.InColumnPanel)
                fontDlg.Font = view.AppearancePrint.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = view.AppearancePrint.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = view.AppearancePrint.GroupRow.Font;

            //if (hitInfo.InGroupPanel)
            //    fontDlg.Font = this.AppearancePrint.GroupPanel.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            view.GridSetFont(hitInfo, fontDlg.Font, false);
            view.GridSetFontColor(hitInfo, fontDlg.Color, false);

            //this.GridSetPrintFont(fontDlg.Font);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        }

        public static void ChangeGridFont(this DevExpress.XtraGrid.Views.Grid.GridView view, GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.Appearance.Row.Font;

            if (hitInfo.InColumnPanel)
                fontDlg.Font = view.Appearance.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = view.Appearance.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = view.AppearancePrint.GroupRow.Font;

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            ///this.GridSetFont(fontDlg.Font);
            view.GridSetFont(hitInfo, fontDlg.Font);
            view.GridSetFontColor(hitInfo, fontDlg.Color);

            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);
        }

        public static void SetPrintFont(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.AppearancePrint.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            view.GridSetPrintFont(fontDlg.Font);
            view.GridSetPrintFontColor(fontDlg.Color);

        }


        public  static void SetGridFont(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            view.GridSetFont(fontDlg.Font);
        }

        public static void SetHeaderFont(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowColor = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            view.GridHeaderSetFont(fontDlg.Font);
            view.GridHeaderSetFontColor(fontDlg.Color);
        }
        public static void SetPrintHeaderFont(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = view.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            view.GridHeaderSetPrintFont(fontDlg.Font);
            view.GridHeaderSetPrintFontColor(fontDlg.Color);
        }

        public static void SaveAppearance(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public  static void SavePrintAppearance(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(view.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public static void ResetGridView(this DevExpress.XtraGrid.Views.Grid.GridView view)
        {
            
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(view.Name, view, isResetDefaults: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public static void DesignGrid(this DevExpress.XtraGrid.GridControl gridControl )
        {
            MyGridControlDesigner myDesigner = new MyGridControlDesigner(gridControl);
            myDesigner.LevelDesignerVisible = false;
            myDesigner.Selector.AllowDesignerButton = false;
            myDesigner.ShowDesigner(null, null);
        }

        //public static void DesignReport(this DevExpress.XtraGrid.Views.Grid.GridView view)
        //{
        //    Reports.XtraReport1 report = new Reports.XtraReport1(view);
        //    report.Name = view.ReportName;

        //    //if (IsLayoutChanged)
        //    ReportHelper.InitReport(report);
        //    //else
        //    // {
        //    //    if (this.ReportName != null)
        //    //       Enterprise.Controls.Report.Helpers.ReportHelper.RestoreReportLayout(ref report, this.ReportName);
        //    // }
        //    //ReportPrintTool printTool = new ReportPrintTool(report);
        //    // printTool.ShowPreviewDialog();
        //    ReportDesignTool designTool = new ReportDesignTool(report);
        //    designTool.ShowDesignerDialog();
        //    if (this.ReportName != null)
        //        McREAD.Utilities.CFunctions.SaveReportLayout(this.ReportName, report);

        //}

        public static int FindRowHandleByRowObject(this DevExpress.XtraGrid.Views.Grid.GridView view, object row)
        {
            if (row != null)

                for (int i = 0; i < view.DataRowCount; i++)

                    if (row.Equals(view.GetRow(i)))

                        return i;

            return DevExpress.XtraGrid.GridControl.InvalidRowHandle;

        }

        #endregion



        #region "XPDataView"


        public static string GetFields2(ref Enterprise.Controls.InheritedControls.XPDataView xpDataView, string prefix = null, DataTable sourceTableOrView = null)
        {
            string strFields = "";
            string strAbsentColumns = "";

            ArrayList itemsToRemove = new ArrayList();

            if (sourceTableOrView != null)
            {
                foreach (DataViewProperty item in xpDataView.Properties)
                {

                    var selectedRows = from info in sourceTableOrView.AsEnumerable()
                                       where info.Field<string>("COLUMN_NAME") == item.Name
                                       select new
                                       {
                                           TableCatalog = info["TABLE_CATALOG"],
                                           TableSchema = info["TABLE_SCHEMA"],
                                           TableName = info["TABLE_NAME"],
                                           ColumnName = info["COLUMN_NAME"],
                                           DataType = info["DATA_TYPE"]
                                       };

                    if (selectedRows.ToList().Count > 0)
                    { }
                    else
                    {
                        itemsToRemove.Add(item.Name);
                        strAbsentColumns += (itemsToRemove.Count > 0 ? "" : ", ") + item.Name;

                    }

                }

            }

            if (itemsToRemove.Count > 0)
            {
                var props = xpDataView.Properties;

                Enterprise.Controls.InheritedControls.XPDataView newDataView = new Controls.InheritedControls.XPDataView();

                foreach (DataViewProperty property in props)
                {
                    if (!itemsToRemove.Contains(property.Name))
                    {
                        newDataView.Properties.Add(property);
                    }

                }

                xpDataView = newDataView;

            }

            foreach (DataViewProperty item in xpDataView.Properties)
            {

                if (strFields == "")
                {
                    if (prefix != null && !item.Name.ToString().Contains("."))
                        strFields += prefix + item.Name.ToString();
                    else
                        strFields += item.Name.ToString();
                }
                else
                {
                    if (prefix != null && !item.Name.ToString().Contains("."))
                        strFields += ", " + prefix + item.Name.ToString();
                    else
                        strFields += ", " + item.Name.ToString();
                }

            }


            return strFields;

        }




        #endregion "XPDataView




    }
}