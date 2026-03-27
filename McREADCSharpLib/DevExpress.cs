using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraReports.UI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace McREAD.Utilities
{
    public class McXtraReport : DevExpress.XtraReports.UI.XtraReport
    {
        private TopMarginBand topMarginBand1;
        private DetailBand detailBand1;
        private BottomMarginBand bottomMarginBand1;

      

        public void BindLoadedReport()
        {
            this.ScriptsSource = string.Empty;

            foreach (XRControl control in this.AllControls<XRControl>())
            {
                // Check if the control is the one you want to bind the BeforePrint event to
                if (control is XRTableCell cell)
                {
                    if (cell.Tag != null)
                        if (cell.Tag is string)
                        {
                            if (Convert.ToString(cell.Tag).Contains("FormatDigit"))
                            {
                                // Unsubscribe from the existing event handler (if any) to avoid duplicates
                                cell.BeforePrint -= xrTableCell_BeforePrint;
                                // Subscribe to the BeforePrint event
                                cell.BeforePrint += xrTableCell_BeforePrint;
                            }
                        }
                }

                if (control is XRLabel label)
                {
                    if (label.Name.Contains("Address"))
                    {
                        // Unsubscribe from the existing event handler (if any) to avoid duplicates
                        label.BeforePrint -= xrLabelAddress_BeforePrint;
                        // Subscribe to the BeforePrint event
                        label.BeforePrint += xrLabelAddress_BeforePrint;
                    }

                }
            }

        }
        public void xrTableCell_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel val = (XRLabel)sender;
            decimal value = Convert.ToDecimal(val.Text);
            var diff = Math.Floor(value);
            var numDigits = value - diff;
            if (numDigits == 0)
            {
                ((XRLabel)sender).Text = string.Format("{0:#,##0}", value);
            }
            else
            {
                var digits = new string('0', McREAD.Utilities.MoreFunctions.GetDecimalPlaces(value.ToString()));
                string customFormat = "{0:#,##0." + digits + "}";
                ((XRLabel)sender).Text = string.Format(customFormat, value);
            }
        }


        private void xrLabelAddress_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel label = (XRLabel)sender;

            string text = label.Text;
            if (string.IsNullOrEmpty(text))
                return;

            float maxWidth = label.WidthF;
            Font originalFont = label.Font;

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                float fontSize = originalFont.Size;

                while (fontSize > 5) // minimum readable size
                {
                    using (Font testFont = new Font(originalFont.FontFamily, fontSize, originalFont.Style))
                    {
                        SizeF textSize = g.MeasureString(text, testFont);

                        if (textSize.Width <= maxWidth)
                        {
                            label.Font = testFont;
                            break;
                        }
                    }
                    fontSize -= 0.5f;
                }
            }


            //label.CanGrow = false;
            //label.WordWrap = true;

            //float originalBottom = label.TopF + label.HeightF;

            //using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            //{
            //    SizeF textSize = g.MeasureString(
            //        label.Text,
            //        label.Font,
            //        (int)label.WidthF
            //    );

            //    float requiredHeight = textSize.Height;

            //    if (requiredHeight > label.HeightF)
            //    {
            //        label.TopF = originalBottom - requiredHeight; // move up
            //        label.HeightF = requiredHeight;
            //    }
            //}
        }

        private void InitializeComponent()
        {
            this.topMarginBand1 = new DevExpress.XtraReports.UI.TopMarginBand();
            this.detailBand1 = new DevExpress.XtraReports.UI.DetailBand();
            this.bottomMarginBand1 = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // topMarginBand1
            // 
            this.topMarginBand1.Name = "topMarginBand1";
            // 
            // detailBand1
            // 
            this.detailBand1.Name = "detailBand1";
            // 
            // bottomMarginBand1
            // 
            this.bottomMarginBand1.Name = "bottomMarginBand1";
            // 
            // McXtraReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.topMarginBand1,
            this.detailBand1,
            this.bottomMarginBand1});
            this.Version = "24.2";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
  
    
    
    
    }


    public static class McRibbonControl
    {
        public static List<RibbonPageGroup> GetAllRibbonPageGroups(this RibbonControl ribbonControl)
        {
            List<RibbonPageGroup> ribbonPageGroups = new List<RibbonPageGroup>();

            // Loop through each RibbonPage in the RibbonControl
            foreach (RibbonPage page in ribbonControl.Pages)
            {
                // Loop through each RibbonPageGroup in the RibbonPage
                foreach (RibbonPageGroup group in page.Groups)
                {
                    ribbonPageGroups.Add(group);
                }
            }

            return ribbonPageGroups;
        }



    }

    public static class XPOExtensions
    {
        // Convert XPCollection<T> to DataTable
        public static DataTable ToDataTable<T>(this XPCollection<T> collection, string tableName = null)
            where T : XPObject
        {
            DataTable dt = new DataTable(tableName ?? typeof(T).Name);

            // Add columns
            foreach (var prop in typeof(T).GetProperties())
            {
                if (prop.Name == "This") continue; // Skip indexer property
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            // Add rows
            foreach (T item in collection)
            {
                DataRow row = dt.NewRow();
                foreach (var prop in typeof(T).GetProperties())
                {
                    if (prop.Name == "This") continue;
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            dt.AcceptChanges();
            return dt;
        }

        // Convert XPDataView to DataTable
        public static DataTable ToDataTable(this XPDataView dataView, string tableName = null)
        {
            DataTable dt = new DataTable(tableName ?? "XPDataView");

            // Add columns
            foreach (DevExpress.Xpo.Metadata.XPMemberInfo member in dataView.Properties)
            {
                dt.Columns.Add(member.Name, member.MemberType);
            }

            // Add rows
            foreach (DataViewRecord record in dataView)
            {
                DataRow row = dt.NewRow();
                foreach (DevExpress.Xpo.Metadata.XPMemberInfo member in dataView.Properties)
                {
                    row[member.Name] = record[member.Name] ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }
            dt.AcceptChanges();
            return dt;
        }

        // Convert XPDataView to DataTable
        public static DataTable ToDataTable<T>(this XPDataView dataView,T dt) where T : DataTable
        {          

            dt.Clear();
            foreach (DataViewRecord record in dataView)
            {
                DataRow row = dt.NewRow();
                foreach (DevExpress.Xpo.DataViewProperty member in dataView.Properties)
                {
                    if (dt.Columns.Contains(member.Name))
                        row[member.Name] = record[member.Name] ?? DBNull.Value;
                    else
                    {
                        dt.Columns.Add(member.Name, member.ValueType);
                        row[member.Name] = record[member.Name] ?? DBNull.Value;
                    }
                }
                dt.Rows.Add(row);
            }
            dt.AcceptChanges();
            return dt;
        }

        public static string ConvertToJson(XPObject xpoObject)
        {
            if (xpoObject == null)
                return "{}";

            var type = xpoObject.GetType();

            // Get only declared public instance properties (not inherited)
            var userDefinedProps = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                                       .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                                       .ToDictionary(
                                           prop => prop.Name,
                                           prop => prop.GetValue(xpoObject)
                                       );

            return System.Text.Json.JsonSerializer.Serialize(userDefinedProps, new JsonSerializerOptions { WriteIndented = true });
        }

        public static string ConvertToJson(XPDataView dataView)
        {
            if (dataView == null || dataView.Count == 0)
                return "[]";

            var resultList = new List<Dictionary<string, object>>();

            for (int i = 0; i < dataView.Count; i++)
            {
                var rowDict = new Dictionary<string, object>();
                foreach (ViewProperty prop in dataView.Properties)
                {
                    rowDict[prop.Name] = dataView[i][prop.Name];
                }
                resultList.Add(rowDict);
            }

            return System.Text.Json.JsonSerializer.Serialize(resultList, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

    }


    public static class XpoMapper<TXpo, TPoco>
    where TXpo : XPBaseObject
    where TPoco : class, new()
    {
        private static readonly Func<TXpo, TPoco> _mapper;

        static XpoMapper()
        {
            _mapper = CreateMapper();
        }

        public static TPoco Map(TXpo source) => _mapper(source);

        private static Func<TXpo, TPoco> CreateMapper()
        {
            var sourceParam = Expression.Parameter(typeof(TXpo), "source");
            var destination = Expression.Variable(typeof(TPoco), "dest");

            var expressions = new List<Expression>
        {
            Expression.Assign(destination, Expression.New(typeof(TPoco)))
        };

            var sourceProps = typeof(TXpo).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var destProps = typeof(TPoco).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .GroupBy(p => p.Name)
            .ToDictionary(
                  g => g.Key,
                 g => g.OrderByDescending(p => p.DeclaringType == typeof(TPoco)) // Prefer properties declared in the most derived type
                 .ThenBy(p => p.DeclaringType, new TypeInheritanceComparer())
              .First(),
              StringComparer.OrdinalIgnoreCase
              );

            foreach (var sourceProp in sourceProps)
            {
                if (ShouldSkipProperty(sourceProp)) continue;

                if (destProps.TryGetValue(sourceProp.Name, out var destProp))
                {
                    var sourceValue = Expression.Property(sourceParam, sourceProp);
                    var assign = Expression.Assign(
                        Expression.Property(destination, destProp),
                        Expression.Convert(sourceValue, destProp.PropertyType)
                    );
                    expressions.Add(assign);
                }
            }

            expressions.Add(destination);

            var body = Expression.Block(new[] { destination }, expressions);
            return Expression.Lambda<Func<TXpo, TPoco>>(body, sourceParam).Compile();
        }

        private static bool ShouldSkipProperty(PropertyInfo property)
        {
            // Skip XPO-specific properties
            if (property.Name == "Session" ||
                property.Name == "ClassInfo" ||
                property.Name == "IsDeleted" ||
                property.Name == "Loading" ||
                property.Name == "Saving")
                return true;

            // Skip properties marked with [NonSerialized] or similar attributes
            if (Attribute.IsDefined(property, typeof(NonSerializedAttribute)))
                return true;

            // Skip collections and navigation properties
            if (property.PropertyType.IsGenericType)
            {
                var genericType = property.PropertyType.GetGenericTypeDefinition();
                if (genericType == typeof(XPCollection<>) ||
                    genericType == typeof(XPBaseCollection))
                    return true;
            }

            return false;
        }


    }
    [AttributeUsage(AttributeTargets.Property)]
    public class MapFromAttribute : Attribute
    {
        public string SourcePropertyName { get; }

        public MapFromAttribute(string sourcePropertyName)
        {
            SourcePropertyName = sourcePropertyName;
        }
    }

    // Helper comparer for type inheritance
    public class TypeInheritanceComparer : IComparer<Type>
    {
        public int Compare(Type x, Type y)
        {
            if (x == y) return 0;
            if (x.IsAssignableFrom(y)) return 1; // y is derived from x
            if (y.IsAssignableFrom(x)) return -1; // x is derived from y
            return 0;
        }
    }

    public class XpoToPocoMapper
    {
        public static TDestination Map<TSource, TDestination>(TSource source)
            where TSource : XPBaseObject
            where TDestination : class, new()
        {
            if (source == null) return null;

            var destination = new TDestination();
            var destType = typeof(TDestination);
            var destProperties = destType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var destProp in destProperties)
            {
                if (!destProp.CanWrite) continue;

                // Check for custom mapping attribute
                var mapFromAttr = destProp.GetCustomAttribute<MapFromAttribute>();
                var sourcePropName = mapFromAttr?.SourcePropertyName ?? destProp.Name;

                var sourceProp = typeof(TSource).GetProperty(sourcePropName);
                if (sourceProp != null && sourceProp.CanRead)
                {
                    var value = sourceProp.GetValue(source);

                    // Handle type conversion if needed
                    if (value != null && destProp.PropertyType != sourceProp.PropertyType)
                    {
                        value = Convert.ChangeType(value, destProp.PropertyType);
                    }

                    destProp.SetValue(destination, value);
                }
            }

            return destination;
        }
    }

    public static class DictionaryExtensions
    {
        public static bool TryGetValueSafe<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            TKey key,
            out TValue value)
        {
            if (dictionary == null)
            {
                value = default;
                return false;
            }

            // Check if key is null - most dictionary implementations don't allow null keys
            if (key == null)
            {
                value = default;
                return false;
            }

            return dictionary.TryGetValue(key, out value);
        }
    }

}
