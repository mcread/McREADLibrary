using DevExpress.CodeParser;
using DevExpress.Pdf;
using DevExpress.Xpo;
using DevExpress.XtraRichEdit.Model;
using McREAD.Utilities;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
//using CrystalDecisions.ReportSource;

namespace McREAD.Utilities
{
    public static partial class MoreFunctions
    {
        public static int[] GetIDsOnly(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new int[0];

            return value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part => part.Trim()) // Add this line to trim spaces
                .Select(part =>
                {
                    // Handle each part that might be in format "123:45.89" or just "123"
                    var idPart = part.Contains(':')
                        ? part.Split(':')[0].Trim()
                        : part;

                    if (int.TryParse(idPart, out int id))
                        return id;

                    // Log or handle parsing failure
                    return 0; // or throw exception based on your needs
                })
                .Where(id => id > 0)
                .ToArray();
        }

        public static string GetNameSpace(object caller = null)
        {
            string ns;
            if (caller != null)
            {
                ns = caller.GetType().Namespace;
            }
            else
            {
                var st = new StackTrace();
                var frame = st.GetFrame(1);
                var method = frame.GetMethod();
                ns = method.DeclaringType.Namespace;
            }

            return ns;
        }
        public static string FontAsString(this Font font)
        {
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
            // Saving Font object as a string
            return converter.ConvertToString(font);

        }
        public static Font ConvertToFont(string fontString)
        {
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(Font));
            // Load an instance of Font from a string
            return (Font)converter.ConvertFromString(fontString);
        }

        public static void AppSetingsSet(string key, string value)
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            var entry = config.AppSettings.Settings[key];
            if (entry == null)
                config.AppSettings.Settings.Add(key, value);
            else
                config.AppSettings.Settings[key].Value = value;

            config.Save(ConfigurationSaveMode.Modified);
            // Force a reload of a changed section.
            ConfigurationManager.RefreshSection("appSettings");
        }

        //convert image to bytearray
        public static byte[] ImageToByteArray(Image img)
        {
            //using (MemoryStream mStream = new MemoryStream())
            //{
            //    img.Save(mStream, img.RawFormat);
            //    return mStream.ToArray();
            //}

            ImageConverter converter = new ImageConverter();
            if (img != null)
                return (byte[])converter.ConvertTo(img, typeof(byte[]));
            return null;
        }

        public static byte[] ImageToByteArray2(Image img, ImageFormat format)
        {
            using (var stream = new MemoryStream())
            {
                img.Save(stream, format);
                return stream.ToArray();
            }
        }
        //convert bytearray to image
        public static Image ByteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn != null)
                using (MemoryStream mStream = new MemoryStream(byteArrayIn))
                {
                    return Image.FromStream(mStream);
                }
            return null;
        }
        public static Image ToImage(this byte[] byteArrayIn)
        {
            if (byteArrayIn != null)
                using (MemoryStream mStream = new MemoryStream(byteArrayIn))
                {
                    return Image.FromStream(mStream);
                }
            return null;
        }
        //another easy way to convert image to bytearray
        public static byte[] ImageToByteConverter(Image inImg)
        {
            ImageConverter imgCon = new ImageConverter();
            return (byte[])imgCon.ConvertTo(inImg, typeof(byte[]));
        }


        public static string Ordinal(this int number)
        {
            const string TH = "th";
            string s = number.ToString();

            // Negative and zero have no ordinal representation
            if (number < 1)
            {
                return s;
            }

            number %= 100;
            if ((number >= 11) && (number <= 13))
            {
                return s + TH;
            }

            switch (number % 10)
            {
                case 1: return s + "st";
                case 2: return s + "nd";
                case 3: return s + "rd";
                default: return s + TH;
            }
        }

        public static string ForceUpperCase(this string input)
        {
            return input?.ToUpperInvariant() ?? string.Empty;
        }

        public static string ToWords(this string numb, string pointString = "point ", string endStr = "")
        {
            var val = string.Empty;
            var wholeNo = numb;
            var points = string.Empty;
            var andStr = string.Empty;
            var pointStr = string.Empty;
            // var endStr = (string.Empty);
            try
            {
                var decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (pointString) + translateWholeNumber(points).Trim();
                    }
                }
                val = string.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);
            }
            catch
            {
                ;
            }
            return val;
        }
        private static string translateWholeNumber(string number)
        {
            var word = string.Empty;
            try
            {
                var beginsZero = false;
                var isDone = false;
                var dblAmt = (Convert.ToDouble(number));

                if (dblAmt > 0)
                {
                    beginsZero = number.StartsWith("0");
                    var numDigits = number.Length;
                    var pos = 0;
                    var place = string.Empty;
                    switch (numDigits)
                    {
                        case 1:
                            word = ones(number);
                            isDone = true;
                            break;
                        case 2:
                            word = tens(number);
                            isDone = true;
                            break;
                        case 3:
                            pos = (numDigits % 3) + 1;
                            place = " Hundred ";
                            break;
                        case 4:
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;
                        case 7:
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;
                        case 10:
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {
                        word = translateWholeNumber(number.Substring(0, pos)) + place + translateWholeNumber(number.Substring(pos));
                        if (beginsZero)
                        {
                            word = " and " + word.Trim();
                        }
                    }
                    if (word.Trim().Equals(place.Trim()))
                    {
                        word = string.Empty;
                    }
                }
            }
            catch
            {
                ;
            }
            return word.Trim();
        }

        private static string tens(string digit)
        {
            var digt = Convert.ToInt32(digit);
            string name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;
                case 11:
                    name = "Eleven";
                    break;
                case 12:
                    name = "Twelve";
                    break;
                case 13:
                    name = "Thirteen";
                    break;
                case 14:
                    name = "Fourteen";
                    break;
                case 15:
                    name = "Fifteen";
                    break;
                case 16:
                    name = "Sixteen";
                    break;
                case 17:
                    name = "Seventeen";
                    break;
                case 18:
                    name = "Eighteen";
                    break;
                case 19:
                    name = "Nineteen";
                    break;
                case 20:
                    name = "Twenty";
                    break;
                case 30:
                    name = "Thirty";
                    break;
                case 40:
                    name = "Fourty";
                    break;
                case 50:
                    name = "Fifty";
                    break;
                case 60:
                    name = "Sixty";
                    break;
                case 70:
                    name = "Seventy";
                    break;
                case 80:
                    name = "Eighty";
                    break;
                case 90:
                    name = "Ninety";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tens(digit.Substring(0, 1) + "0") + " " + ones(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }

        private static string ones(string digit)
        {
            var digt = Convert.ToInt32(digit);
            var name = string.Empty;
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;
                case 2:
                    name = "Two";
                    break;
                case 3:
                    name = "Three";
                    break;
                case 4:
                    name = "Four";
                    break;
                case 5:
                    name = "Five";
                    break;
                case 6:
                    name = "Six";
                    break;
                case 7:
                    name = "Seven";
                    break;
                case 8:
                    name = "Eight";
                    break;
                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        public static string GetDisplayText(decimal value)
        {
            string displayText = "";

            var diff = Math.Floor(value);
            var places = value - diff;
            if (places == 0)
            {
                displayText = string.Format("{0:#,##0}", value);
            }
            else
            {
                int decimal_places = McREAD.Utilities.MoreFunctions.GetDecimalPlaces(places.ToString());
                displayText = string.Format("{0:#,##0." + $"{new string('0', decimal_places)}" + "}", value);
            }
            return displayText;
        }

        public static string GetDisplayFormat(decimal value)
        {
            string displayFormat = "";

            var diff = Math.Floor(value);
            var places = value - diff;
            if (places == 0)
            {
                displayFormat = "{0:#,##0}";
            }
            else
            {
                int decimal_places = McREAD.Utilities.MoreFunctions.GetDecimalPlaces(places.ToString());
                displayFormat = "{0:#,##0." + $"{new string('0', decimal_places)}";
            }
            return displayFormat;
        }

        public static int GetDecimalPlaces(string floatNumber)
        {
            string floatAsString = Convert.ToDouble(floatNumber).ToString();
            
            int decimalPointIndex = floatAsString.IndexOf('.');
            if (decimalPointIndex == -1)
            {
                // No decimal point found, return 0
                return 0;
            }
            else
            {
                // Count characters after the decimal point
                return floatAsString.Length - decimalPointIndex - 1;
            }
        }



        public static string SplitCamelCase(this string input)
        {
            return Regex.Replace(input, "(?<=[a-z])([A-Z])", " $1", RegexOptions.Compiled);
        }

        public static object GetPropertyValue(this object T, string PropName)
        {
            object obj = null; ;
            var t = T.GetType().GetProperty(PropName);
            if (t != null)
                obj = T.GetType().GetProperty(PropName).GetValue(T, null);
            return obj;
        }

        public static string ToYesNoString(this bool value)
        {
            return value ? "Yes" : "No";
        }

        public static bool IsExist(this object T, string fieldName)
        {
            bool retVal = false;

            if (T is DataViewRecord)
            {
                DataViewRecord record = (DataViewRecord)T;
                foreach (DataViewProperty prop in record.View.Properties)
                {
                    if (prop.Name == fieldName)
                    {
                        retVal = true;
                        break;
                    }
                }
            }
            if (T is DataRow)
            {
                DataRow row = (DataRow)T;
                foreach (var prop in row.ItemArray)
                {
                    if (prop.GetPropertyValue(fieldName) != null)
                    {
                        retVal = true;
                        break;
                    }
                }
            }
            if (T is DataRowView)
            {
                DataRowView dataRowView = (DataRowView)T;
                foreach (var prop in dataRowView.Row.ItemArray)
                {
                    if (prop.GetPropertyValue(fieldName) != null)
                    {
                        retVal = true;
                        break;
                    }
                }
            }
         if (T is DataViewPropertiesCollection)
            {
                DataViewPropertiesCollection props = (DataViewPropertiesCollection)T;
                foreach (DataViewProperty prop in props)
                {
                    if (prop.Name.Equals(fieldName))
                    {
                        retVal = true;
                        break;
                    }
                }

            }
            return retVal;

        }

        public static string GetFields(XPDataView xpDataView, string prefix = null)
        {
            string strFields = "";
            foreach (DataViewProperty item in xpDataView.Properties)
            {
                // Determine if the column name needs quoting (contains spaces or special characters)
                string columnName = item.Name.ToString();
                bool needsQuoting = columnName.Contains(" ") || columnName.Contains("-") ||
                                   columnName.Contains("/") || columnName.Contains(".") && !columnName.EndsWith(".");

                // Apply quoting if needed
                string formattedName = needsQuoting && !columnName.Contains(".")  ? $"[{columnName}]" : columnName;

                if (strFields == "")
                {
                    if (prefix != null && !prefix.ToString().Contains("."))
                        strFields += $"{prefix}.{formattedName}";
                    else if (prefix != null && prefix.ToString().Contains("."))
                        strFields += $"{prefix}{formattedName}";
                    else
                        strFields += formattedName;
                }
                else
                {
                    if (prefix != null && !prefix.ToString().Contains("."))
                    {
                        if (formattedName.Contains("."))
                            strFields += $", {formattedName}";
                        else
                            strFields += $", {prefix}.{formattedName}";
                    }
                    else if (prefix != null && prefix.ToString().Contains("."))
                    {
                        if (formattedName.Contains("."))
                            strFields += $", {formattedName}";
                        else
                            strFields += $", {prefix}{formattedName}";
                    }
                    else
                        strFields += $", {formattedName}";
                }
            }
            return strFields;
        }


        public static string GetFields2(ref XPDataView xpDataView, string prefix = null, DataTable sourceTableOrView = null)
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
                        strAbsentColumns+= (itemsToRemove.Count > 0? "":", ") + item.Name;

                    }

                }

            }      

            if (itemsToRemove.Count > 0)
            {
                var props = xpDataView.Properties;
               
               XPDataView newDataView = new XPDataView();

                foreach(DataViewProperty property in props)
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

        public static string RemoveAfter(this string original, string search,
       StringComparison comparison = StringComparison.Ordinal)
        {
            if (string.IsNullOrEmpty(original) || string.IsNullOrEmpty(search))
                return original;

            int index = original.IndexOf(search, comparison);
            if (index == -1)
                return original; // Search string not found, return original

            return original.Substring(0, index + search.Length);
        }

        // Alternative: Remove including the search string
        public static string RemoveFrom(this string original, string search,
            StringComparison comparison = StringComparison.Ordinal)
        {
            if (string.IsNullOrEmpty(original) || string.IsNullOrEmpty(search))
                return original;

            int index = original.IndexOf(search, comparison);
            if (index == -1)
                return original;

            return original.Substring(0, index);
        }

        public static string[] removeDuplicate(this string[] str)
        {
            // Used as index in the modified string
            int index = 0;

            // Traverse through all characters
            for (int i = 0; i < str.Length-1; i++)
            {

                // Check if str[i] is present before it
                int j;
                for (j = 0; j < i; j++)
                {
                    if (str[i] == str[j])
                    {
                        break;
                    }
                }

                // If not present, then add it to
                // result.
                if (j == i)
                {
                    str[index++] = str[i];
                }
            }

            string[] ans = new string[index];
            Array.Copy(str, ans, index);
            return ans;
        }
        public static DevExpress.XtraEditors.Controls.LookUpColumnInfo[] GetLookUpColumnInfo(XPDataView xpDataView, string prefix = null)
        {

            DevExpress.XtraEditors.Controls.LookUpColumnInfo[] lookUpColumnInfo = new DevExpress.XtraEditors.Controls.LookUpColumnInfo[xpDataView.Properties.Count];

            for (int i = 0; i < xpDataView.Properties.Count - 1; i++)
            {
                DataViewProperty item = xpDataView.Properties[i] as DataViewProperty;
                var info = new DevExpress.XtraEditors.Controls.LookUpColumnInfo();
                if (prefix != null)
                    info.FieldName = prefix + item.Name.ToString();
                else
                    info.FieldName = item.Name.ToString();

                info.Caption = item.Name;
                info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                info.FormatType = DevExpress.Utils.FormatType.None;
                info.AllowSort = DevExpress.Utils.DefaultBoolean.Default;

                //if (item.ValueType == typeof(string))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                //    info.FormatType = DevExpress.Utils.FormatType.None;
                //}
                //if (item.ValueType == typeof(int))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                //    info.FormatType = DevExpress.Utils.FormatType.Numeric;
                //    info.FormatString = "{0:n0}";
                //}
                //if (item.ValueType == typeof(decimal))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Far;
                //    info.FormatType = DevExpress.Utils.FormatType.Numeric;
                //    info.FormatString = "{0:n2}";
                //}
                //info.FormatType = DevExpress.Utils.FormatType.
                lookUpColumnInfo[i] = info;
            }

            //foreach (DataViewProperty item in xpDataView.Properties)
            //{
            //    if (strFields == "")
            //    {
            //        if (prefix != null)
            //            strFields += prefix + item.Name.ToString();
            //        else
            //            strFields += item.Name.ToString();
            //    }
            //    else
            //    {
            //        if (prefix != null)
            //            strFields += ", " + prefix + item.Name.ToString();
            //        else
            //            strFields += ", " + item.Name.ToString();
            //    }
            //}

            return lookUpColumnInfo;

        }


        public static DevExpress.XtraGrid.Columns.GridColumn[] GetGridColumns(XPDataView xpDataView, string prefix = null)
        {

            DevExpress.XtraGrid.Columns.GridColumn[] lookUpColumnInfo = new DevExpress.XtraGrid.Columns.GridColumn[xpDataView.Properties.Count];

            for (int i = 0; i < xpDataView.Properties.Count - 1; i++)
            {
                DataViewProperty item = xpDataView.Properties[i] as DataViewProperty;
                var info = new DevExpress.XtraGrid.Columns.GridColumn();
                if (prefix != null)
                    info.FieldName = prefix + item.Name.ToString();
                else
                    info.FieldName = item.Name.ToString();

                info.Caption = item.Name;
                info.Visible = true;
                // info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                //  info.FormatType = DevExpress.Utils.FormatType.None;
                //  info.AllowSort = DevExpress.Utils.DefaultBoolean.Default;

                //if (item.ValueType == typeof(string))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                //    info.FormatType = DevExpress.Utils.FormatType.None;
                //}
                //if (item.ValueType == typeof(int))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Default;
                //    info.FormatType = DevExpress.Utils.FormatType.Numeric;
                //    info.FormatString = "{0:n0}";
                //}
                //if (item.ValueType == typeof(decimal))
                //{
                //    info.Alignment = DevExpress.Utils.HorzAlignment.Far;
                //    info.FormatType = DevExpress.Utils.FormatType.Numeric;
                //    info.FormatString = "{0:n2}";
                //}
                //info.FormatType = DevExpress.Utils.FormatType.
                lookUpColumnInfo[i] = info;
            }

            //foreach (DataViewProperty item in xpDataView.Properties)
            //{
            //    if (strFields == "")
            //    {
            //        if (prefix != null)
            //            strFields += prefix + item.Name.ToString();
            //        else
            //            strFields += item.Name.ToString();
            //    }
            //    else
            //    {
            //        if (prefix != null)
            //            strFields += ", " + prefix + item.Name.ToString();
            //        else
            //            strFields += ", " + item.Name.ToString();
            //    }
            //}

            return lookUpColumnInfo;

        }


        public static double ComputeInterestCompounded(double principalAmount, decimal InterestRate, double numberOfPayments, ref double amortizationAmount)
        {
            // InterestRate =(decimal) 5.5;
            float value = 0;
            decimal annualRate = (decimal)(InterestRate / 12) / 100;
            decimal rateRatio = (decimal)1 + annualRate;
            float exp = (float)numberOfPayments;
            decimal monthlyrate = (decimal)Math.Pow(Convert.ToDouble(rateRatio), Convert.ToDouble(exp));
            decimal r = monthlyrate * annualRate;
            decimal r1 = monthlyrate - 1;
            decimal r2 = Math.Round(r / r1, 10);
            decimal a = (decimal)principalAmount * r2;
            //double value2 = 
            // value = (float)principalAmount * monthlyrate;
            //decimal pi = (decimal)principalAmount * monthlyrate;
            //float denom = (float)Math.Pow(1 + monthlyrate, -numberOfPayments);
            value = (float)a * (float)numberOfPayments;
            amortizationAmount = Math.Round((double)a, 2);
            return Math.Round(value, 2);
        }
        public static void SaveRibbonLayoutToXML(this DevExpress.XtraBars.Ribbon.RibbonControl rbn, string frm, string HomeFolder = "")
        {
            string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + System.Windows.Forms.Application.CompanyName + "\\" + System.Windows.Forms.Application.ProductName + "\\xml\\ribbon\\";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + System.Windows.Forms.Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + System.Windows.Forms.Application.ProductName + "\\xml\\ribbon\\";
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            rbn.SaveLayoutToXml(targetDir + frm.ToString() + rbn.Name.ToString() + ".xml");
        }

        public static void SaveReportLayout(this DevExpress.XtraReports.UI.XtraReport rpt, string frm, string HomeFolder = "")
        {
            string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + System.Windows.Forms.Application.CompanyName + "\\" + System.Windows.Forms.Application.ProductName + "\\reports\\";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + System.Windows.Forms.Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + System.Windows.Forms.Application.ProductName + "\\reports\\";

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            rpt.SaveLayout(targetDir + frm.ToString() + rpt.Name.ToString() + ".repx");
        }

        public static void RestoreReportLayout(this DevExpress.XtraReports.UI.XtraReport rpt, string key, string HomeFolder = "")
        {

            key += rpt.Name;

            //string filepath1 = Environment.CurrentDirectory + "\\reports\\" + rpt.Name.ToString() + ".repx";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\reports\\" + rpt.Name.ToString() + ".repx";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\reports\\" + rpt.Name.ToString() + ".repx";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\reports\\" + rpt.Name.ToString() + ".repx";
            if (File.Exists(filepath2))
                rpt.LoadLayout(filepath2);
            else
                if (File.Exists(filepath1))
                rpt.LoadLayout(filepath1);
        }


        public static void RestoreLayoutFromXML(this DevExpress.XtraBars.Ribbon.RibbonControl rbn, string frm, string HomeFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";
            if (File.Exists(filepath2))
                rbn.RestoreLayoutFromXml(filepath2);
            else
                if (File.Exists(filepath1))
                rbn.RestoreLayoutFromXml(filepath1);
        }

        public static SaveFileDialog SaveFile(string dlgTitle, string dlgFileName, string dlgFilter, string dlgDefaultExtention = "*")
        {
            SaveFileDialog SaveFileDialog1 = new SaveFileDialog();

            SaveFileDialog1.Title = dlgTitle;

            SaveFileDialog1.Filter = dlgFilter;
            SaveFileDialog1.InitialDirectory = Environment.SpecialFolder.Personal.ToString();
            SaveFileDialog1.DefaultExt = dlgDefaultExtention;

            SaveFileDialog1.FilterIndex = 1;

            SaveFileDialog1.FileName = dlgFileName;

            SaveFileDialog1.ShowDialog();

            return SaveFileDialog1;

        }

        //public static void SendRowToPrinter(this DataGridView dg, string zPrinterName = null, int StartLineNumber = 0, int StartRow = 0, int nStartColumn = 0, int nEndColumn = 0)
        //{
        //    string str = "";
        //    int i = 0;
        //    DataGridViewRow dr;
        //    string strPrintfile = ""; // = Functions.SaveFile("Save File As", "PRNSPL", "Text Files|*.TXT", "TXT").FileName

        //    System.Text.ASCIIEncoding ASCIIEncoding = new ASCIIEncoding();
        //    FileStream fs = new FileStream(strPrintfile, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);

        //    nStartColumn = Math.Max(nStartColumn, 0);
        //    if (nEndColumn != 0)
        //        nEndColumn = Math.Max(nEndColumn, 0);
        //    for (int i = 0; i < StartLineNumber; i++)
        //    {
        //        str += "\r\n";

        //    }


        //    // DataGridViewColumn col;
        //    foreach (DataGridViewColumn col in dg.Columns)
        //    {
        //        if (nEndColumn == 0)
        //            nEndColumn = dg.Columns.Count - 1;
        //        if (i > nStartColumn)
        //            str += " ";
        //        if (col.HeaderText != null)
        //            str += Convert.ToString(col.HeaderText);
        //    }

        //    str += "\r\n";

        //    foreach (DataGridViewRow dr in dg.Rows)
        //    {
        //        if (dr != null)
        //        {

        //            if (nEndColumn == 0)
        //                nEndColumn = dr.Cells.Count - 1;
        //            if (dg.Rows.IndexOf(dr) >= StartRow)
        //            {
        //                for (int i = nStartColumn; i < nEndColumn; i++)
        //                {
        //                    if (i > nStartColumn)
        //                        str += " ";
        //                    if (dr.Cells[i].Value != null)
        //                        str += Convert.ToString(dr.Cells[i].Value.ToString());

        //                }
        //                str += "\r\n";

        //            }
        //        }
        //    }


        //    //MessageBox.Show(str)
        //    fs.Write(ASCIIEncoding.GetBytes(str), 0, ASCIIEncoding.GetByteCount(str));
        //    fs.Close();

        //    // RAWPrintString(str, zPrinterName);

        //    fs = null;
        //    str = null;
        //    i = 0;
        //    // dr = null;
        //    nStartColumn = 0;
        //    nEndColumn = 0;


        //}

        #region Suspend
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);
        private const int WM_SETREDRAW = 11;
        public static IDisposable BeginSuspendlock(this Control ctrl)
        {
            return new suspender(ctrl);
        }
        private class suspender : IDisposable
        {
            private Control _ctrl;
            public suspender(Control ctrl)
            {
                this._ctrl = ctrl;
                SendMessage(this._ctrl.Handle, WM_SETREDRAW, false, 0);
            }
            public void Dispose()
            {
                SendMessage(this._ctrl.Handle, WM_SETREDRAW, true, 0);
                this._ctrl.Refresh();
            }
        }
        #endregion

        public static string GetDefaultPrinter()
        {
            PrinterSettings settings = new PrinterSettings();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                settings.PrinterName = printer;
                if (settings.IsDefaultPrinter)
                    return printer;
            }
            return string.Empty;
        }

        public static void CombineMultipleFilesIntoSingleFile(string inputDirectoryPath, string inputFileNamePattern, string outputFilePath)
        {
            string[] inputFilePaths = Directory.GetFiles(inputDirectoryPath, inputFileNamePattern);
            Console.WriteLine("Number of files: {0}.", inputFilePaths.Length);
            using (var outputStream = File.Create(outputFilePath))
            {
                foreach (var inputFilePath in inputFilePaths)
                {
                    using (var inputStream = File.OpenRead(inputFilePath))
                    {
                        // Buffer size can be passed as the second argument.
                        inputStream.CopyTo(outputStream);
                    }
                    Console.WriteLine("The file {0} has been processed.", inputFilePath);
                }
            }
        }

        public static void Add2FileStream(string outputFilePath, ref Stream fileStream, ref System.Diagnostics.EventLog eventLog)
        {

            try
            {
                PdfDocumentProcessor documentProcessor = new PdfDocumentProcessor();

                if (!File.Exists(outputFilePath))
                {
                    documentProcessor.CreateEmptyDocument(outputFilePath);
                    // documentProcessor.CloseDocument();
                }
                else
                {
                    documentProcessor.LoadDocument(outputFilePath);
                }
                documentProcessor.AppendDocument(fileStream);

                documentProcessor.CloseDocument();
                //  documentProcessor.SaveDocument()
            }
            catch (Exception err)
            {
                eventLog.WriteEntry(err.Message);
                if (err.InnerException != null)
                    eventLog.WriteEntry(err.InnerException.Message);
            }
        }


        public static PdfDocumentProcessor Add2FileStream(string outputFilePath, string fileURL, ref System.Diagnostics.EventLog eventLog)
        {
            PdfDocumentProcessor documentProcessor = new PdfDocumentProcessor();

            try
            {
                if (!File.Exists(outputFilePath))
                {
                    documentProcessor.CreateEmptyDocument(outputFilePath);
                    // documentProcessor.CloseDocument();
                }
                else
                {
                    documentProcessor.LoadDocument(outputFilePath);
                }
                documentProcessor.AppendDocument(fileURL);

                documentProcessor.CloseDocument();
                //  documentProcessor.SaveDocument()
                return documentProcessor;
            }
            catch (Exception err)
            {
                eventLog.WriteEntry(err.Message);
                if (err.InnerException != null)
                    eventLog.WriteEntry(err.InnerException.Message);
                return null;
            }
        }

        public static string RemoveWhitespace(this string str)
        {
            return string.Join("", str.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries));
        }

        //public static string ToYesNoString(this bool value)
        //{
        //    return value ? "Yes" : "No";
        //}

        #region "DateTime Extended Functions"
        /// <summary>
        /// Uses: Merges date part and time part into a new DateTime instance
        /// </summary>
        /// <param name="datePart"></param>
        /// <param name="timePart"></param>
        /// <returns></returns>
        public static DateTime MergeDateTime(DateTime datePart, DateTime timePart)
        {          
            int year = datePart.Year;
            int month = datePart.Month;
            int day = datePart.Day;
            int hour = timePart.Hour;
            int minutes = timePart.Minute;
            int seconds = timePart.Second;

            return new DateTime(year, month, day, hour, minutes, seconds);
        }


        public static string DateAsOrdinal(this DateTime date)
        {
            int day = date.Day;
            string monthName = date.ToString("MMMM");
            return day.Ordinal() + " of " + monthName + " " + date.Year.ToString();
        }
        public static string DateAsMonthYearPart(this DateTime date)
        {
            string monthName = date.ToString("MMMM");
            return monthName + " " + date.Year.ToString();
        }

        public static string DateAsPeriodCovered(DateTime date1, DateTime date2, string periodCoveredText = "Period Covered: ", bool IsLongDateFormat = false)
        {
            string retval = "";

            if (date1.Year == date2.Year)
            {
                if (date1.Month == date2.Month)
                {
                    if (date1.Day == 1 && date2.Day == DateTime.DaysInMonth(date2.Year, date2.Month))
                    {
                        retval = periodCoveredText + date1.DateAsMonthYearPart();
                    }
                    else
                        retval = periodCoveredText + (IsLongDateFormat ? date1.ToLongDateString() : date1.ToShortDateString()) + " - " + (IsLongDateFormat ? date2.ToLongDateString() : date2.ToShortDateString());
                }
                else
                    retval = periodCoveredText + (IsLongDateFormat ? date1.ToLongDateString() : date1.ToShortDateString()) + " - " + (IsLongDateFormat ? date2.ToLongDateString() : date2.ToShortDateString());

            }
            else
                retval = periodCoveredText + (IsLongDateFormat ? date1.ToLongDateString() : date1.ToShortDateString()) + " - " + (IsLongDateFormat ? date2.ToLongDateString() : date2.ToShortDateString());

            return retval;

        }

        public static Int64 ConvertToInt64(this TimeSpan timeSpan)
        {
            Int64 tooBigBits = timeSpan.Ticks;
            // Int64 truncated = tooBigBits >> 24;
            return tooBigBits;
        }

        public static TimeSpan ToTimeSpan(this Int64 ticks)
        {
            Int64 truncated = ticks;
            Int64 adjusted = truncated << 24;
            TimeSpan actual = TimeSpan.FromTicks(truncated);
            return actual;
        }


        public static DateTime ConvertDateTime(string Date, string culture = "")
        {
            DateTime date = new DateTime();
            try
            {
                string CurrentPattern = Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern;
                string[] Split = new string[] { "-", "/", @"\", "." };
                string[] Patternvalue = CurrentPattern.Split(Split, StringSplitOptions.None);
                string[] DateSplit = Date.Split(Split, StringSplitOptions.None);
                string NewDate = "";
                if (Patternvalue[0].ToLower().Contains("d") == true && Patternvalue[1].ToLower().Contains("m") == true && Patternvalue[2].ToLower().Contains("y") == true)
                {
                    NewDate = DateSplit[1] + "/" + DateSplit[0] + "/" + DateSplit[2];
                }
                else if (Patternvalue[0].ToLower().Contains("m") == true && Patternvalue[1].ToLower().Contains("d") == true && Patternvalue[2].ToLower().Contains("y") == true)
                {
                    NewDate = DateSplit[0] + "/" + DateSplit[1] + "/" + DateSplit[2];
                }
                else if (Patternvalue[0].ToLower().Contains("y") == true && Patternvalue[1].ToLower().Contains("m") == true && Patternvalue[2].ToLower().Contains("d") == true)
                {
                    NewDate = DateSplit[2] + "/" + DateSplit[0] + "/" + DateSplit[1];
                }
                else if (Patternvalue[0].ToLower().Contains("y") == true && Patternvalue[1].ToLower().Contains("d") == true && Patternvalue[2].ToLower().Contains("m") == true)
                {
                    NewDate = DateSplit[2] + "/" + DateSplit[1] + "/" + DateSplit[0];
                }
                date = DateTime.Parse(NewDate, Thread.CurrentThread.CurrentCulture);
            }
            catch (Exception ex)
            {

            }
            finally
            {

            }

            return date;

        }
        #endregion

        //public static string GetStringPart(this string sourceText)
        //{
        //    string retVal = string.Empty;
        //    if (sourceText != string.Empty)
        //    {
        //        char[] source = sourceText.ToCharArray();
        //        int pos = 0;
        //        for (int i = source.Length - 1; i >= 0; i--)
        //        {
        //            char chr = source[i];
        //            if (!Char.IsNumber(chr))
        //            {
        //                pos = i;
        //            }
        //        }
        //        if (pos > 0)
        //            retVal = sourceText.Substring(0, pos);
        //    }

        //    return retVal;
        //}

        //public static long GetNumberPart(this string sourceText)
        //{
        //    try
        //    {
        //        string retVal = string.Empty;
        //        if (sourceText != string.Empty)
        //        {
        //            char[] source = sourceText.ToCharArray();
        //            int pos = 0;
        //            for (int i = source.Length - 1; i >= 0; i--)
        //            {
        //                char chr = source[i];
        //                if (!Char.IsNumber(chr))
        //                {
        //                    pos = i;
        //                    break;
        //                }
        //            }
        //            retVal = sourceText.Substring(pos+1);
        //            return Convert.ToInt64(retVal);
        //        }
        //    }
        //    catch (Exception err)
        //    {
        //        MessageBox.Show(err.Message);
        //    }
        //    return 0;
        //}

        public static bool IsInDesignMode()
        {
            bool isInDesignMode = System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime && System.Diagnostics.Debugger.IsAttached == false;

            if (!isInDesignMode)
            {
                using (var process = System.Diagnostics.Process.GetCurrentProcess())
                {
                    return process.ProcessName.ToLowerInvariant().Contains("devenv");
                }
            }

            return isInDesignMode;

        }


        #region "Icon Functions"


        public static bool SaveIconWithNameToXml(Icon icon, string iconName, string xmlPath)
        {
            // Load the XML document
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            // Find the icon node with the matching name
            System.Xml.XmlNode iconNode = xmlDoc.SelectSingleNode($"/Icons/Icon[@Name='{iconName}']");
            if (iconNode == null)
            {
                // throw new InvalidOperationException($"Icon with name '{iconName}' not found.");
            }
            else
            {
                throw new InvalidOperationException($"Icon with name '{iconName}' already exists.");
                return false;
            }


            // Convert the icon to a byte array
            byte[] iconBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                icon.Save(ms);
                iconBytes = ms.ToArray();
            }

            // Convert the byte array to a Base64 string
            string base64Icon = Convert.ToBase64String(iconBytes);

            // Create an XML document
            xmlDoc = new XmlDocument();
            System.Xml.XmlElement rootElement = xmlDoc.CreateElement("Icons");
            xmlDoc.AppendChild(rootElement);

            // Create an Icon element with name and data
            System.Xml.XmlElement iconElement = xmlDoc.CreateElement("Icon");
            iconElement.SetAttribute("Name", iconName);
            iconElement.InnerText = base64Icon;
            rootElement.AppendChild(iconElement);

            // Save the XML to the specified path
            xmlDoc.Save(xmlPath);
            return true;
        }

        public static Icon LoadIconByNameFromXml(string xmlPath, string iconName)
        {
            // Load the XML document
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            // Find the icon node with the matching name
            System.Xml.XmlNode iconNode = xmlDoc.SelectSingleNode($"/Icons/Icon[@Name='{iconName}']");
            if (iconNode == null)
            {
                return null;
               //throw new InvalidOperationException($"Icon with name '{iconName}' not found.");
            }

            // Get the Base64 string from the node
            string base64Icon = iconNode.InnerText;

            // Convert the Base64 string back to a byte array
            byte[] iconBytes = Convert.FromBase64String(base64Icon);

            // Convert the byte array back to an Icon object
            using (MemoryStream ms = new MemoryStream(iconBytes))
            {
                return new Icon(ms);
            }
        }


        #endregion "Icon"

    }

    public   enum DaysOfWeek
    {
        Sunday = 1, Monday = 2, Tuesday = 3, Wednesday = 4, Thursday = 5, Friday = 6, Saturday = 7
    }

    class BooleanFormatter : IFormatProvider, ICustomFormatter
    {
        string trueString, falseString;
        public BooleanFormatter(string trueString, string falseString)
        {
            this.trueString = trueString;
            this.falseString = falseString;
        }
        public object GetFormat(System.Type type)
        {
            return this;
        }
        public string Format(string formatString, object arg, IFormatProvider formatProvider)
        {
            bool formatValue = Convert.ToBoolean(arg);
            if (formatValue)
                return trueString;
            else
                return falseString;
        }
    }
}
