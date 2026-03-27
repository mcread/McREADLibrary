using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;


namespace McREAD.Utilities
{

 

        /// <summary>
    /// Helper class to save and restore the layout of SplitContainerControl instances within a parent control.
    /// </summary>
    public static class SplitContainerLayoutHelper
    {
        public static void SaveSplitContainersLayout(Control parentControl, string filePath)
        {
            XmlDocument doc = new XmlDocument();
            XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
            doc.AppendChild(xmlDeclaration);

            XmlElement root = doc.CreateElement("SplitContainerLayout");
            doc.AppendChild(root);

            // Find and save all SplitContainerControls in the parent
            SaveSplitContainersRecursive(parentControl, root, doc);

            doc.Save(filePath);
        }

        private static void SaveSplitContainersRecursive(Control parent, XmlElement parentElement, XmlDocument doc)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is SplitContainerControl splitContainer)
                {
                    SaveSplitContainerProperties(splitContainer, parentElement, doc);
                }

                // Recursively check child controls
                if (control.HasChildren)
                {
                    SaveSplitContainersRecursive(control, parentElement, doc);
                }
            }
        }

        private static void SaveSplitContainerProperties(SplitContainerControl splitContainer, XmlElement parentElement, XmlDocument doc)
        {
            XmlElement containerElement = doc.CreateElement("SplitContainer");
            containerElement.SetAttribute("Name", splitContainer.Name);

            // Basic properties
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "PanelVisibility", splitContainer.PanelVisibility.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "SplitterPosition", splitContainer.SplitterPosition.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Horizontal", splitContainer.Horizontal.ToString().ToLower());
            //XmlDocumentHelper.AddXmlElement(doc, containerElement, "FixedPanel", splitContainer.FixedPanel.ToString());
            //XmlDocumentHelper.AddXmlElement(doc, containerElement, "Collapsed", splitContainer.Collapsed.ToString().ToLower());
            //XmlDocumentHelper.AddXmlElement(doc, containerElement, "CollapsedPanel", splitContainer.CollapsedPanel.ToString());

            // Size and Location properties
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Size", $"{splitContainer.Size.Width},{splitContainer.Size.Height}");
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Location", $"{splitContainer.Location.X},{splitContainer.Location.Y}");
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Width", splitContainer.Width.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Height", splitContainer.Height.ToString());

            // Additional useful properties
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "MinimumSize", $"{splitContainer.MinimumSize.Width},{splitContainer.MinimumSize.Height}");
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "MaximumSize", $"{splitContainer.MaximumSize.Width},{splitContainer.MaximumSize.Height}");
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Dock", splitContainer.Dock.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Anchor", splitContainer.Anchor.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Visible", splitContainer.Visible.ToString().ToLower());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Enabled", splitContainer.Enabled.ToString().ToLower());

            // Panel specific properties
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Panel1MinSize", splitContainer.Panel1.MinSize.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "Panel2MinSize", splitContainer.Panel2.MinSize.ToString());
            XmlDocumentHelper.AddXmlElement(doc, containerElement, "SplitterBounds", splitContainer.SplitterBounds.ToString());



            parentElement.AppendChild(containerElement);
        }


        public static void LoadSplitContainersLayout(ref Control parentControl, string filePath)
        {
            if (!File.Exists(filePath)) return;

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNodeList containerNodes = doc.SelectNodes("/SplitContainerLayout/SplitContainer");
            foreach (XmlNode containerNode in containerNodes)
            {
                string containerName = containerNode.Attributes["Name"].Value;
                SplitContainerControl splitContainer = FindSplitContainer(parentControl, containerName);

                if (splitContainer != null)
                {
                    splitContainer.LoadSplitContainerProperties( containerNode);
                }
            }
        }

        private static SplitContainerControl FindSplitContainer(Control parent, string name)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is SplitContainerControl splitContainer && splitContainer.Name == name)
                {
                    return splitContainer;
                }

                if (control.HasChildren)
                {
                    var found = FindSplitContainer(control, name);
                    if (found != null) return found;
                }
            }
            return null;
        }

        private static void LoadSplitContainerProperties(this SplitContainerControl splitContainer, XmlNode containerNode)
        {
            try
            {
                // Basic properties
                XmlDocumentHelper.LoadEnumProperty<SplitPanelVisibility>(containerNode, "PanelVisibility", value => splitContainer.PanelVisibility = value);
                XmlDocumentHelper.LoadIntProperty(containerNode, "SplitterPosition", value => splitContainer.SplitterPosition = value);
                XmlDocumentHelper.LoadBoolProperty(containerNode, "Horizontal", value => splitContainer.Horizontal = value);
                //XmlDocumentHelper.LoadEnumProperty(containerNode, "FixedPanel", value => splitContainer.FixedPanel = value);
                //XmlDocumentHelper.LoadBoolProperty(containerNode, "Collapsed", value => splitContainer.Collapsed = value);
                //XmlDocumentHelper LoadEnumProperty(containerNode, "CollapsedPanel", value => splitContainer.CollapsedPanel = value);

                // Size and Location properties
                XmlDocumentHelper.LoadSizeProperty(containerNode, "Size", size => splitContainer.Size = size);
                XmlDocumentHelper.LoadPointProperty(containerNode, "Location", point => splitContainer.Location = point);
                XmlDocumentHelper.LoadIntProperty(containerNode, "Width", value => splitContainer.Width = value);
                XmlDocumentHelper.LoadIntProperty(containerNode, "Height", value => splitContainer.Height = value);

                // Additional properties
                XmlDocumentHelper.LoadSizeProperty(containerNode, "MinimumSize", size => splitContainer.MinimumSize = size);
                XmlDocumentHelper.LoadSizeProperty(containerNode, "MaximumSize", size => splitContainer.MaximumSize = size);
                XmlDocumentHelper.LoadEnumProperty<DockStyle>(containerNode, "Dock", value => splitContainer.Dock = value);
                XmlDocumentHelper.LoadEnumProperty<AnchorStyles>(containerNode, "Anchor", value => splitContainer.Anchor = value);
                XmlDocumentHelper.LoadBoolProperty(containerNode, "Visible", value => splitContainer.Visible = value);
                XmlDocumentHelper.LoadBoolProperty(containerNode, "Enabled", value => splitContainer.Enabled = value);

                // Panel properties
                XmlDocumentHelper.LoadIntProperty(containerNode, "Panel1MinSize", value => splitContainer.Panel1.MinSize = value);
                XmlDocumentHelper.LoadIntProperty(containerNode, "Panel2MinSize", value => splitContainer.Panel2.MinSize = value);
                splitContainer.Refresh();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading properties for {splitContainer.Name}: {ex.Message}");
            }
        }


        //public static bool TrySetSplitterPosition(SplitContainerControl splitContainer, int position)
        //{
        //    if (splitContainer == null) return false;

        //    int minPosition = splitContainer.Panel1.MinSize;
        //   // int maxPosition = splitContainer.Height - splitContainer.Panel2.MinSize - splitContainer.SplitterSize;

        //    if (position < minPosition || position > maxPosition)
        //    {
        //        Console.WriteLine($"Position {position} is out of bounds. Min: {minPosition}, Max: {maxPosition}");
        //        return false;
        //    }

        //    splitContainer.SplitterPosition = position;
        //    return true;
        //}

        //public static int GetMaxSplitterPosition(SplitContainerControl splitContainer)
        //{
        //    return splitContainer.Height - splitContainer.Panel2.MinSize - splitContainer.SplitterSize;
        //}

        public static int GetMinSplitterPosition(SplitContainerControl splitContainer)
        {
            return splitContainer.Panel1.MinSize;
        }

    }


}