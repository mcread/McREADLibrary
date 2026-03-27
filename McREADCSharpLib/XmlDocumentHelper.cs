using DevExpress.Charts.Native;
using DevExpress.Drawing.Printing;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraTreeList.Painter;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace McREAD.Utilities
{
    public static class XmlDocumentHelper
    {
      
        public static void AddXmlElement(XmlDocument doc, XmlElement parent, string name, string value)
        {
            XmlElement element = doc.CreateElement(name);
            element.InnerText = value;
            parent.AppendChild(element);
        }

        // Helper methods for loading different property types
        public static void LoadSizeProperty(XmlNode parentNode, string elementName, Action<Size> setAction)
        {
            XmlNode node = parentNode.SelectSingleNode(elementName);
            if (node != null)
            {
                string[] dimensions = node.InnerText.Split(',');
                if (dimensions.Length == 2 &&
                    int.TryParse(dimensions[0], out int width) &&
                    int.TryParse(dimensions[1], out int height))
                {
                    setAction(new Size(width, height));
                }
            }
        }

        public static void LoadPointProperty(XmlNode parentNode, string elementName, Action<Point> setAction)
        {
            XmlNode node = parentNode.SelectSingleNode(elementName);
            if (node != null)
            {
                string[] coordinates = node.InnerText.Split(',');
                if (coordinates.Length == 2 &&
                    int.TryParse(coordinates[0], out int x) &&
                    int.TryParse(coordinates[1], out int y))
                {
                    setAction(new Point(x, y));
                }
            }
        }

        public static void LoadIntProperty(XmlNode parentNode, string elementName, Action<int> setAction)
        {
            XmlNode node = parentNode.SelectSingleNode(elementName);
            if (node != null && int.TryParse(node.InnerText, out int value))
            {
                setAction(value);
            }
        }

        public static void LoadBoolProperty(XmlNode parentNode, string elementName, Action<bool> setAction)
        {
            XmlNode node = parentNode.SelectSingleNode(elementName);
            if (node != null && bool.TryParse(node.InnerText, out bool value))
            {
                setAction(value);
            }
        }

        public static void LoadEnumProperty<T>(XmlNode parentNode, string elementName, Action<T> setAction) where T : struct
        {
            XmlNode node = parentNode.SelectSingleNode(elementName);
            if (node != null && Enum.TryParse<T>(node.InnerText, out T value))
            {
                setAction(value);
            }
        }
    }


    [Serializable]
    public class GridPrintSettings
    {
        public Margins Margins { get; set; }
        public DXPaperKind PaperKind { get; set; }
        public bool Landscape { get; set; }
        public string PageHeader { get; set; }
        public string PageFooter { get; set; }
        // Add other settings you want to persist

        public GridPrintSettings()
        {
            // Default values
            Margins = new Margins(50, 50, 50, 50); // 1/2 inch margins
            PaperKind = DXPaperKind.Letter;
            Landscape = false;
        }
    }



}
