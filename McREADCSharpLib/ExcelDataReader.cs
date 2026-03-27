using Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;
//using Microsoft.Office.Interop.Excel;

namespace McREAD.Utilities
{
    public class ExcelData
    {
        string _path;

        public ExcelData(string path)
        {
            _path = path;
        }

        public Workbook workBook
        {
            get; set;
        }

        public void LoadWorkBook()
        {
            this.workBook = new Workbook();
            // Load a workbook from the file.
            this.workBook.LoadDocument(_path);

            // Workbook workBook = new Workbook();
        }


        public IExcelDataReader getExcelReader()
        {
            // ExcelDataReader works with the binary Excel file, so it needs a FileStream
            // to get started. This is how we avoid dependencies on ACE or Interop:
            FileStream stream = File.Open(_path, FileMode.Open, FileAccess.Read);

            // We return the interface, so that 
            IExcelDataReader reader = null;
            try
            {
                if (_path.EndsWith(".xls"))
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                }
                if (_path.EndsWith(".csv"))
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                }
                if (_path.EndsWith(".xlsx"))
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }
                return reader;
            }
            catch (Exception)
            {
                throw;
            }
        }



        public IEnumerable<string> getWorksheetNames()
        {
            var reader = this.getExcelReader();
            var workbook = reader.AsDataSet();
            var sheets = from DataTable sheet in workbook.Tables select sheet.TableName;
            return sheets;
        }

        public IEnumerable<DataRow> getData(out DataRow FieldNames, string sheet = "Sheet1", bool firstRowIsColumnNames = true)
        {
            var reader = this.getExcelReader();
            DataTable workSheet = null;
            // DataTable fields = null;
            reader.IsFirstRowAsColumnNames = firstRowIsColumnNames;
            if (firstRowIsColumnNames)
            {
                reader.IsFirstRowAsColumnNames = !firstRowIsColumnNames;
                FieldNames = reader.AsDataSet().Tables[0].Rows[0];
                reader.IsFirstRowAsColumnNames = firstRowIsColumnNames;
            }
            else
                FieldNames = null;
            //     if (sheet.Trim().ToLower() == "")
            workSheet = reader.AsDataSet().Tables[0];
            //    else
            //        workSheet = reader.AsDataSet().Tables[sheet];
            var rows = from DataRow a in workSheet.Rows select a;

            return rows;
        }


        //public CellRange GetData(out Row FieldNames, string sheet = "Sheet1", bool firstRowIsColumnNames = true,out int RowCount)
        //{
        //    this.LoadWorkBook();

        //    // Access a collection of worksheets.
        //    WorksheetCollection worksheets = workBook.Worksheets;

        //    // Access a worksheet by its index.
        //    DevExpress.Spreadsheet.Worksheet worksheet1 = workBook.Worksheets[sheet];

        //    // Access a collection of rows.
        //   // RowCollection spreadSheetRows = workBook.Worksheets[sheet].Rows;
        //    CellRange usedRange = worksheet1.GetUsedRange();
        //    // spreadSheetRows[0].Delete( DeleteMode.EntireRow);
        //    // spreadSheetRows = usedRange as RowCollection;
        //    RowCount = usedRange.RowCount;

        //    FieldNames = worksheet1.Rows[0];

        //    return usedRange;
        //}

        public Worksheet GetData(out Row FieldNames, string sheet = "Sheet1")
        {
            this.LoadWorkBook();

            // Access a collection of worksheets.
            WorksheetCollection worksheets = workBook.Worksheets;

            // Access a worksheet by its index.
            DevExpress.Spreadsheet.Worksheet worksheet1 = workBook.Worksheets[0];

            // Access a collection of rows.
            // RowCollection spreadSheetRows = workBook.Worksheets[sheet].Rows;
            CellRange usedRange = worksheet1.GetUsedRange();
            // spreadSheetRows[0].Delete( DeleteMode.EntireRow);
            // spreadSheetRows = usedRange as RowCollection;
            // RowCount = usedRange.RowCount;

            FieldNames = worksheet1.Rows[0];

            return worksheet1;
        }


    }

    public static class ExcelFunctions
    {
        public static string GetDataType(string formatCode)
        {
            if (formatCode.Contains("h:mm") || formatCode.Contains("mm:ss"))
            {
                return "Time";
            }
            else if (formatCode.Contains("[$-409]") || formatCode.Contains("[$-F800]") || formatCode.Contains("m/d"))
            {
                return "Date";
            }
            else if (formatCode.Contains("#,##0.0"))
            {
                return "Currency";
            }
            else if (formatCode.Last() == '%')
            {
                return "Percentage";
            }
            else if (formatCode.IndexOf("0") == 0)
            {
                return "Numeric";
            }
            else
            {
                return "String";
            }
        }




    }

    // A custom converter that converts DateTime values to "Month-Year" text strings.
   public class DateTimeToStringConverter : ICellValueToColumnTypeConverter
    {
        public bool SkipErrorValues { get; set; }
        public CellValue EmptyCellValue { get; set; }

        public ConversionResult Convert(Cell readOnlyCell, CellValue cellValue, Type dataColumnType, out object result)
        {
            result = DBNull.Value;
            ConversionResult converted = ConversionResult.Success;
            if (cellValue.IsEmpty)
            {
                result = EmptyCellValue;
                return converted;
            }
            if (cellValue.IsError)
            {
                // You can return an error, subsequently the exporter throws an exception if the CellValueConversionError event is unhandled.
                //return SkipErrorValues ? ConversionResult.Success : ConversionResult.Error;
                result = "N/A";
                return ConversionResult.Success;
            }
            result = String.Format("{0:MMMM-yyyy}", cellValue.DateTimeValue);
            return converted;
        }
    }
    //void exporter_CellValueConversionError(object sender, CellValueConversionErrorEventArgs e)
    //{
    //    MessageBox.Show("Error in cell " + e.Cell.GetReferenceA1());
    //    e.DataTableValue = null;
    //    e.Action = DataTableExporterAction.Continue;
    //}
}

