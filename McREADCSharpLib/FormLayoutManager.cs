using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace McREAD.Utilities
{
    public static class FormLayoutManager
    {
        private const string LayoutFolder = "FormLayouts";       

        public static void SaveLayout(this Form _hostForm, string layoutName)
        {
            var layoutPath = Path.Combine(LayoutFolder, $"{layoutName}.xml");
       
            var doc = new XDocument(new XElement("FormLayout"));

            // Save form window state
            doc.Root.Add(new XElement("WindowState", _hostForm.WindowState.ToString()));

            // Save split container settings
            _hostForm.SaveSplitContainerControls(doc);

            // Save grid controls
            _hostForm.SaveGridControls(doc);

            // Save user controls visibility
            _hostForm.SaveUserControls(doc);

            doc.Save(layoutPath);
        }

        public static void SaveSplitContainerControls(this Form _hostForm,XDocument doc)
        {
            var SplitContainerControls = _hostForm.Controls.Find("", true).OfType<SplitContainerControl>();
            var splitsElement = new XElement("SplitContainerControls");

            foreach (var split in SplitContainerControls)
            {
                splitsElement.Add(new XElement("SplitContainerControl",
                    new XAttribute("Name", split.Name),
                    new XElement("PanelVisibility", split.PanelVisibility.ToString()),
                    new XElement("SplitterPosition", split.SplitterPosition),
                    new XElement("IsHorizontal", split.Horizontal.ToString())));
            }

            doc.Root.Add(splitsElement);
        }

        public static void SaveGridControls(this Form _hostForm, XDocument doc)
        {
            var grids = _hostForm.Controls.Find("", true).OfType<GridControl>();
            var gridsElement = new XElement("GridControls");

            foreach (var grid in grids)
            {
                var view = grid.MainView as BaseView;
                if (view != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        view.SaveLayoutToStream(ms);
                        var gridElement = new XElement("Grid",
                            new XAttribute("Name", grid.Name),
                            new XElement("LayoutData", Convert.ToBase64String(ms.ToArray())),
                            new XElement("Visible", grid.Visible));

                        gridsElement.Add(gridElement);
                    }
                }
            }

            doc.Root.Add(gridsElement);
        }

        public static void SaveUserControls(this Form _hostForm, XDocument doc)
        {
            var userControls = _hostForm.Controls.Find("", true).OfType<UserControl>();
            var ucElement = new XElement("UserControls");

            foreach (var uc in userControls)
            {
                ucElement.Add(new XElement("UserControl",
                    new XAttribute("Name", uc.Name),
                    new XElement("Visible", uc.Visible),
                    new XElement("DockStyle", uc.Dock.ToString())));
            }

            doc.Root.Add(ucElement);
        }

        public static void LoadLayout(this Form _hostForm, string layoutName)
        {
            var layoutPath = Path.Combine(LayoutFolder, $"{layoutName}.xml");
            if (!File.Exists(layoutPath)) return;

            var doc = XDocument.Load(layoutPath);

            // Restore window state
            if (Enum.TryParse(doc.Root.Element("WindowState")?.Value, out FormWindowState state))
            {
                _hostForm.WindowState = state;
            }

            // Restore split containers
            _hostForm.LoadSplitContainerControls(doc);

            // Restore grid controls
            _hostForm.LoadGridControls(doc);

            // Restore user controls
            _hostForm.LoadUserControls(doc);
        }

        public static void LoadSplitContainerControls(this Form _hostForm, XDocument doc)
        {
            var splitsElement = doc.Root.Element("SplitContainerControls");
            if (splitsElement == null) return;

            foreach (var splitElement in splitsElement.Elements("SplitContainerControl"))
            {
                var splitName = splitElement.Attribute("Name")?.Value;
                var split = _hostForm.Controls.Find(splitName, true).FirstOrDefault() as SplitContainerControl;
                if (split == null) continue;

               // split.BeginUpdate();
                try
                {
                    switch (splitElement.Element("PanelVisibility")?.Value)
                    {
                        case "Both":
                            split.PanelVisibility = SplitPanelVisibility.Both;
                            break;
                        case "Panel1":
                            split.PanelVisibility = SplitPanelVisibility.Panel1;
                            break;
                        case "Panel2":
                            split.PanelVisibility = SplitPanelVisibility.Panel2;
                            break;
                    }

               
                    if (int.TryParse(splitElement.Element("SplitterPosition")?.Value, out int distance))
                    {
                        split.SplitterPosition = distance;
                    }

                    split.Horizontal = bool.Parse(splitElement.Element("IsHorizontal")?.Value ?? "false");
                   
                }
                finally
                {
                    //split.EndUpdate();
                }
            }
        }

        public static void LoadGridControls(this Form _hostForm, XDocument doc)
        {
            var gridsElement = doc.Root.Element("GridControls");
            if (gridsElement == null) return;

            foreach (var gridElement in gridsElement.Elements("Grid"))
            {
                var gridName = gridElement.Attribute("Name")?.Value;
                var grid = _hostForm.Controls.Find(gridName, true).FirstOrDefault() as GridControl;
                if (grid == null) continue;

                var view = grid.MainView as BaseView;
                if (view != null)
                {
                    var layoutData = gridElement.Element("LayoutData")?.Value;
                    if (!string.IsNullOrEmpty(layoutData))
                    {
                        using (var ms = new MemoryStream(Convert.FromBase64String(layoutData)))
                        {
                            view.RestoreLayoutFromStream(ms);
                        }
                    }

                    if (bool.TryParse(gridElement.Element("Visible")?.Value, out bool visible))
                    {
                        grid.Visible = visible;
                    }
                }
            }
        }

        public static void LoadUserControls(this Form _hostForm, XDocument doc)
        {
            var ucElement = doc.Root.Element("UserControls");
            if (ucElement == null) return;

            foreach (var uc in ucElement.Elements("UserControl"))
            {
                var ucName = uc.Attribute("Name")?.Value;
                var userControl = _hostForm.Controls.Find(ucName, true).FirstOrDefault() as UserControl;
                if (userControl == null) continue;

                if (bool.TryParse(uc.Element("Visible")?.Value, out bool visible))
                {
                    userControl.Visible = visible;
                }

                if (Enum.TryParse(uc.Element("DockStyle")?.Value, out DockStyle dock))
                {
                    userControl.Dock = dock;
                }
            }
        }

        public static List<string> GetAvailableLayouts(this Form _layoutManager,string layoutFolder)
        {
            return Directory.GetFiles(LayoutFolder, "*.xml")
                           .Select(Path.GetFileNameWithoutExtension)
                           .ToList();
        }

        public static void DeleteLayout(string layoutFolder,string layoutName)
        {
            var layoutPath = Path.Combine(LayoutFolder, $"{layoutName}.xml");
            if (File.Exists(layoutPath))
            {
                File.Delete(layoutPath);
            }
        }

        public static void SaveCurrentLayout(this Form _layoutManager)
        {
            using (var dialog = new InputDialog("Save Layout", "Enter layout name:"))
            {
                if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.InputText))
                {
                    _layoutManager.SaveLayout(dialog.InputText);
                    XtraMessageBox.Show("Layout saved successfully!");
                }
            }
        }

        public static void DeleteLayout(this Form _layoutManager, string layoutFolder)
        {
            var layouts = _layoutManager.GetAvailableLayouts(layoutFolder);
            if (layouts.Count == 0)
            {
                XtraMessageBox.Show("No saved layouts to delete.");
                return;
            }

            using (var dialog = new SelectionDialog("Delete Layout",
                   "Select layout to delete:", layouts))
            {
                if (dialog.ShowDialog() == DialogResult.OK && dialog.SelectedItem != null)
                {
                    _layoutManager.DeleteLayout(dialog.SelectedItem);
                    XtraMessageBox.Show("Layout deleted successfully!");
                }
            }
        }
    }
}
