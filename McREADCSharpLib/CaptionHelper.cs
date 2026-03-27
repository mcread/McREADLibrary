using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
// DevExpress
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraTab;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Columns;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.VisualBasic; // For InputBox
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Control = System.Windows.Forms.Control;

namespace McREAD.Utilities
{
    public static class CaptionManager
    {
       
        public static string CommonFile
        { get; set; }

        public static string UserFile
        { get; set; }


        private static Dictionary<string, string> _store;

        /// <summary>
        /// Load captions from both common and user-specific locations.
        /// </summary>
        public static void LoadStore()
        {
            _store = new Dictionary<string, string>();
            LoadFromFile(CommonFile);   // load defaults first
            LoadFromFile(UserFile);     // override with user changes
        }

        /// <summary>
        /// Reset captions to common defaults only.
        /// </summary>
        public static void ResetToDefaults()
        {
            _store = new Dictionary<string, string>();
            LoadFromFile(CommonFile);   // load only common
            SaveStore(CommonFile);      // overwrite user file with defaults
        }

        /// <summary>
        /// Save captions to the current user's file only.
        /// </summary>
        private static void SaveStore(string jsonFilePath)
        {
            string dir = Path.GetDirectoryName(jsonFilePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(jsonFilePath, JsonConvert.SerializeObject(_store, Formatting.Indented));
        }

        private static void LoadFromFile(string file)
        {
            if (File.Exists(file))
            {
                var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
                if (dict != null)
                {
                    foreach (var kvp in dict)
                        _store[kvp.Key] = kvp.Value; // last wins
                }
            }
        }
        private static string Key(string ns, string form, string control, string prop = "Text")
            => $"{ns}.{form}.{control}.{prop}";

        private static string Get(string ns, string form, string control, string original, string prop = "Text")
        {
            string key = Key(ns, form, control, prop);
            return _store.TryGetValue(key, out var val) ? val : original;
        }

        private static void Save(string ns, string form, string control, string newVal, string prop = "Text", bool isCommon=true)
        {
            string key = Key(ns, form, control, prop);
            _store[key] = newVal;
            SaveStore(isCommon? CommonFile : UserFile );
        }

        private static string GetControlCaption(Control ctrl)
        {             
            var prop = ctrl.GetType().GetProperty("Text")
                    ?? ctrl.GetType().GetProperty("Caption")
                    ?? ctrl.GetType().GetProperty("Header")
                    ?? ctrl.GetType().GetProperty("Content");

            if (prop != null && prop.CanRead)
            {
                var value = prop.GetValue(ctrl);
                return value?.ToString() ?? string.Empty;
            }

            return string.Empty;
        }

        private static void SetControlCaption(Control ctrl, string value)
        {
            var prop = ctrl.GetType().GetProperty("Text")
                    ?? ctrl.GetType().GetProperty("Caption")
                    ?? ctrl.GetType().GetProperty("Header")
                    ?? ctrl.GetType().GetProperty("Content");

            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(ctrl, value);
            }
        }


        // --------------------------------------------------------
        // Public entry point
        // --------------------------------------------------------
        public static void ApplyAndEnableEditing(Control parent, string ns, string formName, ToolTip tooltip = null)
        {
            foreach (Control c in parent.Controls)
            {
                // Standard WinForms
                if (c is Label || c is Button || c is CheckBox || c is RadioButton || c is GroupBox)
                {
                    c.Text = GetControlCaption(c);
                    Get(ns, formName, c.Name, c.Text, "Text");
                    AttachTextEditor(c, ns, formName);
                }

                if (tooltip != null)
                {
                    string tip = tooltip.GetToolTip(c);
                    string newTip = Get(ns, formName, c.Name, tip, "ToolTip");
                    if (!string.IsNullOrEmpty(newTip) && newTip != tip)
                        tooltip.SetToolTip(c, newTip);

                    AttachToolTipEditor(c, tooltip, ns, formName);
                }

                // Recursive walk
                ApplyAndEnableEditing(c, ns, formName, tooltip);

                // WinForms containers
                if (c is TabControl tab)
                {
                    foreach (TabPage page in tab.TabPages)
                    {
                        page.Text = Get(ns, formName, page.Name, page.Text, "Text");
                        AttachTabEditor(page, ns, formName);
                    }
                }
                else if (c is DataGridView dgv)
                {
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        col.HeaderText = Get(ns, formName, col.Name, col.HeaderText, "Header");
                        AttachGridColumnEditor(col, ns, formName);
                    }
                }

                // DevExpress containers
                else if (c is XtraTabControl xtab)
                {
                    foreach (XtraTabPage page in xtab.TabPages)
                    {
                        page.Text = Get(ns, formName, page.Name, page.Text, "Text");
                        AttachXtraTabEditor(page, ns, formName);
                    }
                }
                //else if (c is GridControl grid && grid.MainView is GridView gv)
                //{
                //    foreach (DevExpress.XtraGrid.Columns.GridColumn col in gv.Columns)
                //    {
                //        col.Caption = Get(ns, formName, col.Name, col.Caption, "Caption");
                //        AttachGridViewColumnEditor(col, ns, formName);
                //    }
                //}
                else if (c is RibbonControl ribbon)
                {
                    ApplyDevExpressRibbon(ribbon, ns, formName);
                }
                //else if (c is BarManager barManager)
                //{
                //    ApplyDevExpressBarManager(barManager, ns, formName);
                //}
                else if (c is TreeList tree)
                {
                    ApplyDevExpressTreeList(tree, ns, formName);
                }
                else if (c is LayoutControl layout)
                {
                    ApplyDevExpressLayout(layout, ns, formName);
                }

                // DevExpress Editors
                else if (c is BaseEdit editor)
                {
                    // Apply Text if available
                    editor.Text = Get(ns, formName, editor.Name, editor.Text, "Text");
                    AttachTextEditor(editor, ns, formName);

                    if (tooltip != null)
                    {
                        string tip = tooltip.GetToolTip(editor);
                        string newTip = Get(ns, formName, editor.Name, tip, "ToolTip");
                        if (!string.IsNullOrEmpty(newTip) && newTip != tip)
                            tooltip.SetToolTip(editor, newTip);

                        AttachToolTipEditor(editor, tooltip, ns, formName);
                    }

                    // Special cases
                    if (editor is CheckEdit check)
                    {
                        check.Properties.Caption = Get(ns, formName, check.Name, check.Properties.Caption, "Caption");
                    }
                    else if (editor is RadioGroup radio)
                    {
                        foreach (RadioGroupItem item in radio.Properties.Items)
                        {
                            item.Description = Get(ns, formName, $"{radio.Name}.{item.Value}", item.Description, "Item");
                        }
                    }
                    else if (editor is ComboBoxEdit combo)
                    {
                        for (int i = 0; i < combo.Properties.Items.Count; i++)
                        {
                            var val = combo.Properties.Items[i].ToString();
                            combo.Properties.Items[i] = Get(ns, formName, $"{combo.Name}.Item{i}", val, "Item");
                        }
                    }
                }
                else if (c is LabelControl label)
                {
                    label.Text = Get(ns, formName, label.Name, label.Text, "Text");
                    AttachTextEditor(label, ns, formName);
                }
            }
        }

        // --------------------------------------------------------
        // Standard WinForms helpers
        // --------------------------------------------------------
        private static void AttachTextEditor(Control c, string ns, string formName)
        {
            var menu = new ContextMenuStrip();
            var item = new ToolStripMenuItem("Edit Caption");

            item.Click += (s, e) =>
            {
                string input = Interaction.InputBox($"Enter new caption for '{c.Name}':", "Edit Caption", c.Text);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    c.Text = input;
                    Save(ns, formName, c.Name, input, "Text");
                }
            };

            menu.Items.Add(item);
            c.ContextMenuStrip = menu;
        }

        private static void AttachToolTipEditor(Control c, ToolTip tooltip, string ns, string formName)
        {
            if (c.ContextMenuStrip == null)
                c.ContextMenuStrip = new ContextMenuStrip();

            var item = new ToolStripMenuItem("Edit Tooltip");

            item.Click += (s, e) =>
            {
                string current = tooltip.GetToolTip(c);
                string input = Interaction.InputBox($"Enter new tooltip for '{c.Name}':", "Edit Tooltip", current);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    tooltip.SetToolTip(c, input);
                    Save(ns, formName, c.Name, input, "ToolTip");
                }
            };

            c.ContextMenuStrip.Items.Add(item);
        }

        private static void AttachTabEditor(TabPage page, string ns, string formName)
        {
            var menu = new ContextMenuStrip();
            var item = new ToolStripMenuItem("Edit Tab Caption");

            item.Click += (s, e) =>
            {
                string input = Interaction.InputBox($"Enter new caption for tab '{page.Name}':", "Edit Tab", page.Text);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    page.Text = input;
                    Save(ns, formName, page.Name, input, "Text");
                }
            };

            menu.Items.Add(item);
            page.ContextMenuStrip = menu;
        }

        private static void AttachGridColumnEditor(DataGridViewColumn col, string ns, string formName)
        {
            var menu = new ContextMenuStrip();
            var item = new ToolStripMenuItem("Edit Column Header");

            item.Click += (s, e) =>
            {
                string input = Interaction.InputBox($"Enter new header for column '{col.Name}':", "Edit Column", col.HeaderText);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    col.HeaderText = input;
                    Save(ns, formName, col.Name, input, "Header");
                }
            };

            menu.Items.Add(item);
            col.DataGridView.ContextMenuStrip = menu; // attach to grid
        }

        // --------------------------------------------------------
        // DevExpress helpers
        // --------------------------------------------------------
        private static void AttachXtraTabEditor(XtraTabPage page, string ns, string formName)
        {
            var menu = new ContextMenuStrip();
            var item = new ToolStripMenuItem("Edit Tab Caption");
            item.Click += (s, e) =>
            {
                string input = Interaction.InputBox($"Enter new caption for tab '{page.Name}':", "Edit Tab", page.Text);
                if (!string.IsNullOrWhiteSpace(input))
                {
                    page.Text = input;
                    Save(ns, formName, page.Name, input, "Text");
                }
            };
            menu.Items.Add(item);
            page.ContextMenuStrip = menu;
        }

        //private static void AttachGridViewColumnEditor(DevExpress.XtraGrid.Columns.GridColumn col, string ns, string formName)
        //{
        //    col.View.PopupMenuShowing += (s, e) =>
        //    {
        //        if (e.HitInfo.InColumn && e.HitInfo.Column == col)
        //        {
        //            var menu = new ContextMenuStrip();
        //            var item = new ToolStripMenuItem("Edit Caption");
        //            item.Click += (s2, e2) =>
        //            {
        //                string input = Interaction.InputBox($"Enter new caption for '{col.Name}':", "Edit Caption", col.Caption);
        //                if (!string.IsNullOrWhiteSpace(input))
        //                {
        //                    col.Caption = input;
        //                    Save(ns, formName, col.Name, input, "Caption");
        //                }
        //            };
        //            menu.Items.Add(item);
        //            menu.Show(Cursor.Position);
        //        }
        //    };
        //}

        private static void ApplyDevExpressRibbon(RibbonControl ribbon, string ns, string formName)
        {
            foreach (RibbonPage page in ribbon.Pages)
            {
                page.Text = Get(ns, formName, page.Name, page.Text, "Text");
                foreach (RibbonPageGroup group in page.Groups)
                {
                    group.Text = Get(ns, formName, group.Name, group.Text, "Text");
                    foreach (BarItemLink link in group.ItemLinks)
                        ApplyDevExpressBarItem(link.Item, ns, formName);
                }
            }
        }

        private static void ApplyDevExpressBarManager(BarManager barManager, string ns, string formName)
        {
            foreach (BarItem item in barManager.Items)
                ApplyDevExpressBarItem(item, ns, formName);
        }

        private static void ApplyDevExpressBarItem(BarItem item, string ns, string formName)
        {
            item.Caption = Get(ns, formName, item.Name, item.Caption, "Caption");
            item.Hint = Get(ns, formName, item.Name, item.Hint, "Hint");
        }

        private static void ApplyDevExpressTreeList(TreeList tree, string ns, string formName)
        {
            foreach (TreeListColumn col in tree.Columns)
                col.Caption = Get(ns, formName, col.Name, col.Caption, "Caption");
        }

        private static void ApplyDevExpressLayout(LayoutControl layout, string ns, string formName)
        {
            foreach (BaseLayoutItem item in layout.Items)
            {
                if (item is LayoutControlItem lci)
                    lci.Text = Get(ns, formName, lci.Name, lci.Text, "Text");
            }
        }
    }
}