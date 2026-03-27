using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using DevExpress.XtraLayout;
using System.Windows.Forms;
using Microsoft.Win32;
using dx1=DevExpress.XtraEditors;
using dx2=DevExpress.XtraEditors.Controls;
using System.Xml.Serialization;
using System.IO;
using System.Drawing;
using DevExpress.XtraEditors;
using DevExpress.DataProcessing;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using DocumentFormat.OpenXml.Bibliography;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid;

namespace McREAD.Utilities
{
 
    public static class  RegistryTools
    {
        public static void DeleteRegistry(RegistryKey ParentKey, string SubKey, string ValueName)
        {
            RegistryKey Key;

            try
            {
                //Open the registry key.
                Key = ParentKey.OpenSubKey(SubKey, true);
                Key.DeleteValue(ValueName);//, false);

            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurs in ReadRegistry" + e.Message);
            }

        }

        public static void ReadRegistry(RegistryKey ParentKey, string SubKey, string ValueName, ref object Value)
        {
            RegistryKey Key;

            try
            {
                //Open the registry key.
                Key = ParentKey.OpenSubKey(SubKey, true);
                if (Key == null)
                    //'if the key doesn't exist
                    throw new Exception("The registry key doesn't exist");
                else
                {
                    // 'Get the value.
                    Value = Key.GetValue(ValueName);
                    Console.WriteLine("Value:{0} for {1} is successfully retrieved.", Value, ValueName);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurs in ReadRegistry" + e.Message);
            }

        }

        public static object ReadRegistry2(RegistryKey ParentKey, string SubKey, string ValueName)
        {
            RegistryKey Key;

            Object Value = null;

            try
            {
                //Open the registry key.
                Key = ParentKey.OpenSubKey(SubKey, true);
                if (Key == null)
                    //'if the key doesn't exist
                    throw new Exception("The registry key doesn't exist");
                else
                {
                    // 'Get the value.
                    Value = Key.GetValue(ValueName);
                    Console.WriteLine("Value:{0} for {1} is successfully retrieved.", Value, ValueName);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurs in ReadRegistry" + e.Message);
            }

            return Value;

        }



        public static void WriteRegistry(RegistryKey ParentKey, string SubKey, string ValueName, object Value, RegistryValueKind ValueKind)
        {
            RegistryKey Key;

            try
            {
                //Open the registry key.
                Key = ParentKey.OpenSubKey(SubKey, true);
                // Key = ParentKey.OpenSubKey(SubKey, True)
                if (Key == null)
                    //'if the key doesn't exist.
                    Key = ParentKey.CreateSubKey(SubKey);

                //Set the value.
                Key.SetValue(ValueName, Value, ValueKind);
                Key.SetValue(ValueName, Value);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurs in ReadRegistry" + e.Message);
            }

        }
   public static void WriteRegistry(RegistryKey ParentKey, string SubKey, string ValueName, object Value)
        {
            RegistryKey Key;

            try
            {
                //Open the registry key.
                Key = ParentKey.OpenSubKey(SubKey, true);
                // Key = ParentKey.OpenSubKey(SubKey, True)
                if (Key == null)
                    //'if the key doesn't exist.
                    Key = ParentKey.CreateSubKey(SubKey);

                //Set the value.
                //Key.SetValue(ValueName, Value, ValueKind);
                Key.SetValue(ValueName, Value);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurs in ReadRegistry" + e.Message);
            }

        }
       // Save a value.
        public static void SaveSetting(string app_name,
            string name, object value)
        {
            RegistryKey reg_key =
                Registry.CurrentUser.OpenSubKey("Software", true);
            RegistryKey sub_key = reg_key.CreateSubKey(app_name);
            sub_key.SetValue(name, value);
        }

        // Get a value.
        public static object GetSetting(string app_name, string name, object default_value)
        {
            RegistryKey reg_key = Registry.CurrentUser.OpenSubKey("Software", true);
            RegistryKey sub_key = reg_key.CreateSubKey(app_name);
            var value = sub_key.GetValue(name, default_value);
            return value;
        }

        // Load all of the saved settings.
        public static void LoadAllSettings(string appName, Form frm, string formName = null)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frm.Name;
            if (formName != null)
                strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + formName;
            
            
            object top = null;
            object left = null;
            object right = null;
            object bottom = null;
            object formHeight = null;
            object formWidth = null;
            object formWindowState = null;


            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormTop", ref top);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormLeft", ref left);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormBottom", ref bottom);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormRight", ref right);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormWidth", ref formWidth);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormHeight", ref formHeight);
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "FormWindowState", ref formWindowState);

            //formWidth = GetSetting(appName, "FormWidth", formWidth);
            //formHeight = GetSetting(appName, "FormHeight", formHeight);

            if (formWindowState != null)
            {
                // Load form settings.


                if (formWindowState.ToString().Contains("Normal"))
                {
                    frm.StartPosition = FormStartPosition.Manual;
                    frm.Location = new Point((int)top, (int)left);
                    if (top != null && left != null && formWidth != null & formHeight != null)
                    {
                        //  frm.Location = new Point((int)top, (int)left);
                        //  frm.Size = new Size((int)formWidth, (int)formHeight);
                        frm.SetBounds((int)top, (int)left, (int)formWidth, (int)formHeight);
                        // frm.WindowState =(FormWindowState) formWindowState;
                    }
                }
                else
                {
                    frm.WindowState = FormWindowState.Maximized;
                }

            }
            // Load the controls' values.           
            LoadChildSettings(strKey, frm);
        }

        // Load all child control settings.
        public static void LoadChildSettings(string parentKey , Control parent)
        {
            string regKey = parentKey;

            foreach (Control child in parent.Controls)
            {
                string childKey = "";
                if (child.Name != string.Empty)
                    regKey = parentKey + "\\" + child.Name;

                if (child is GridControl)
                {
                    GridControl gridControl = child as GridControl;
                    LoadGridControlItems(regKey, gridControl);
                }

                if (child is LayoutControl)
                {
                    LayoutControl layoutControl = child as LayoutControl;
                    childKey = parentKey + "\\" + child.Name;

                    LoadLayoutControlItems(childKey, layoutControl);

                }

                if (child is SplitContainerControl)
                {
                    childKey = parentKey + "\\" + child.Name;

                    dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                    if (ctrl.Name != string.Empty)
                    {
                        var pos = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey, "SplitterPosition");
                        if (pos != null)
                            ctrl.SplitterPosition = Convert.ToInt32(pos);
                        var horiz = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey, "Horizontal");
                        if (horiz != null)
                            ctrl.Horizontal = Convert.ToBoolean(horiz);
                        var panelVisibility = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey, "PanelVisibility");
                        if (panelVisibility != null)
                        {
                            if (!string.IsNullOrEmpty(panelVisibility.ToString()))
                            {
                                if (panelVisibility.ToString().Trim().ToLower() == "both")
                                    ctrl.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                                else if (panelVisibility.ToString().Trim().ToLower() == "panel1")
                                    ctrl.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                                else if (panelVisibility.ToString().Trim().ToLower() == "panel2")
                                    ctrl.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                            }

                        }
                    }

                }
                if (child is CheckEdit)
                {
                    CheckEdit chk = child as CheckEdit;
                    string strKey = regKey;
                    if (chk.Name != string.Empty)
                    {
                        strKey = parentKey + "\\" + chk.Name;
                        if (chk != null)
                        {
                           var checkedState = RegistryTools.ReadRegistry2(Registry.CurrentUser, strKey, "Checked");
                            if (checkedState!=null)
                                chk.Checked = Convert.ToBoolean(checkedState);  
                        }
                    }
                }

                //if (child is SplitContainerControl)
                //{
                //    childKey = parentKey + "\\" + child.Name;

                //    dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                //    if (ctrl.Name != string.Empty)
                //    {
                //        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                //    }
                //}

                if (child is UserControl )
                { }
                else
                    LoadChildSettings(regKey, child);
            }
        }

        public static void LoadChildSettings2(string app_name, Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "LayoutControl":
                        LayoutControl layoutControl = child as LayoutControl;
                        foreach (var item in layoutControl.Items)
                        {
                            if (item.GetType() == typeof(LayoutControlGroup))
                            {
                                LayoutControlGroup itmm = (LayoutControlGroup)item;

                                foreach (var itm in itmm.Items)
                                {
                                    if (itm.GetType() == typeof(LayoutControlItem))
                                    {
                                        LayoutControlItem itx = (LayoutControlItem)itm;
                                        if (itm != null)
                                        {
                                            if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                            {
                                                //((LayoutControl)itm.Control).BackColor);
                                                int bColor = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + item.ToString() + itm.ToString() + itx.Name + ".BackColor", ((LayoutControl)itx.Control).BackColor.ToArgb());
                                                ((LayoutControl)itx.Control).BackColor = Color.FromArgb((int)bColor);
                                            }
                                            else
                                            {
                                                if (itx.Control is BaseEdit)
                                                    itx.Control.BackColor = Color.FromArgb((int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + item.ToString() + itm.ToString() + itx.ControlName + ".BackColor", itx.Control.BackColor.ToArgb()));
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        break;

                    case "TextBox":
                    case "ListBox":
                    //case "ComboBox":
                    //    child.Text = GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, child.Text).ToString();
                    //    break;
                    //case "CheckBox":
                    //    CheckBox chk = child as CheckBox;
                    //    chk.Checked = bool.Parse(GetSetting(app_name,
                    //        child.GetType().Namespace + "." + parent.Name + "." + child.Name, chk.Checked.ToString()).ToString());
                    //    break;
                    case "CheckEdit":
                        CheckEdit chk = child as CheckEdit;
                        if (chk != null)

                            chk.Checked = bool.Parse(GetSetting(app_name,
                                child.GetType().Namespace + "." + parent.Name + "." + child.Name, chk.Checked.ToString()).ToString());

                        break;
                    //case "RadioButton":
                    //    RadioButton rad = child as RadioButton;
                    //    rad.Checked = bool.Parse(GetSetting(app_name,
                    //        child.GetType().Namespace + "." + parent.Name + "." + child.Name, rad.Checked.ToString()).ToString());
                    //    break;
                    //case "VScrollBar":
                    //    VScrollBar vscr = child as VScrollBar;
                    //    vscr.Value = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, vscr.Value);
                    //    break;
                    //case "HScrollBar":
                    //    HScrollBar hscr = child as HScrollBar;
                    //    hscr.Value = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, hscr.Value);
                    //    break;
                    //case "NumericUpDown":
                    //    NumericUpDown nud = child as NumericUpDown;
                    //    nud.Value = decimal.Parse(GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, nud.Value).ToString());
                    //    break;
                    case "SplitContainerControl":
                        dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                        ctrl.SplitterPosition = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".SplitterPosition", ctrl.SplitterPosition);
                        foreach (var ctl in ctrl.Panel1.Controls)
                        {
                            if (ctl is dx1.SplitContainerControl)
                            {
                                dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                                //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctrl.SplitterPosition);
                                ctl1.SplitterPosition = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);

                            }
                        }
                        foreach (var ctl in ctrl.Panel2.Controls)
                        {
                            if (ctl is dx1.SplitContainerControl)
                            {
                                dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                                //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctrl.SplitterPosition);
                                //ctl1.Size =  new Size(ctrl.Panel2.Width, ctrl.Panel2.Height);

                                var value = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);
                                ctl1.SplitterPosition = value;
                            }
                        }
                        //ctrl.SplitterPosition = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, ctrl.SplitterPosition);



                        var ctrlWidth = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Width", ctrl.Size.Width);
                        var ctrlHeight = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Height", ctrl.Size.Height);

                        ctrl.Size = new Size(ctrlWidth, ctrlHeight);

                        var panel1Width = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Width", ctrl.Panel1.Size.Width);
                        var panel1Height = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Height", ctrl.Panel1.Size.Height);
                        var panel2Width = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Width", ctrl.Panel2.Size.Width);
                        var panel2Height = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Height", ctrl.Panel2.Size.Height);

                        ctrl.Panel1.Size = new Size(panel1Width, panel1Height);
                        ctrl.Panel2.Size = new Size(panel2Width, panel2Height);



                        ctrl.SplitterPosition = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + "." + ctrl.SplitterPosition.ToString(), ctrl.SplitterPosition);
                        break;
                        // Add other control types here.
                }

                // Recursively restore the child's children.
                LoadChildSettings(app_name, child);
            }
        }

        public static void ExportRegistry(string AppName)
        {
            RegistryKey key = Registry.CurrentUser.OpenSubKey("Software\\"+AppName, true);
          //  key..Save("MyApp.reg");
        }

        // Save all of the form's settings.
        public static void SaveAllSettings(string app_name, Form frm, string formName = null)
        {
          
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + frm.Name;
            if (formName!=null)
              strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + formName;

            // Save form settings.
            RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormWindowState", frm.WindowState);
            //SaveSetting(app_name, "FormWindowState", (int)frm.WindowState);
            if (frm.WindowState == FormWindowState.Normal)
            {
                // Save current bounds.
                Rectangle bounds = frm.WindowState != FormWindowState.Normal
             ? frm.RestoreBounds
             : frm.Bounds;

                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormTop", frm.Left);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormLeft", frm.Top);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormBottom", frm.Bottom);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormRight", frm.Right);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormWidth", frm.Size.Width);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormHeight", frm.Size.Height);

                // SaveSetting(app_name, "FormLeft", frm.Left);
                // SaveSetting(app_name, "FormTop", frm.Top);
                // SaveSetting(app_name, "FormWidth", frm.Width);
                // SaveSetting(app_name, "FormHeight", frm.Height);

            }
            else
            {

                // Save bounds when we're restored.
                //SaveSetting(app_name, "FormLeft", frm.RestoreBounds.Left);
                //SaveSetting(app_name, "FormTop", frm.RestoreBounds.Top);
                //SaveSetting(app_name, "FormWidth", frm.RestoreBounds.Width);
                //SaveSetting(app_name, "FormHeight", frm.RestoreBounds.Height);

                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormTop", frm.RestoreBounds.Top);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormLeft", frm.RestoreBounds.Left);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormWidth", frm.RestoreBounds.Width);
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "FormHeight", frm.RestoreBounds.Height);

            }

            // Save the controls' values.
            SaveChildSettings(strKey, frm);
        }

         // Save all child control settings.
        public static void SaveChildSettings(string parentKey, Control parent)
        {
            //if (parent.Name != string.Empty)
            string regKey = parentKey;
            foreach (Control child in parent.Controls)
            {
                string childKey = "";
                if (child.Name != string.Empty)
                    regKey = parentKey + "\\" + child.Name;

                if (child is GridControl)
                {
                    GridControl gridControl = child as GridControl;
                    SaveGridControlItems(regKey, gridControl);
                }

                if (child is LayoutControl)
                {
                    LayoutControl layoutControl = child as LayoutControl;
                    childKey = parentKey + "\\" + child.Name;

                    SaveLayoutControlItems(childKey, layoutControl);

                }
                if (child is SplitContainerControl)
                {
                    childKey = parentKey + "\\" + child.Name;

                     dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                    if (ctrl.Name != string.Empty)
                    {
                        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "Horizontal", ctrl.Horizontal);
                        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "PanelVisibility", ctrl.PanelVisibility);
                    }
                }

                if (child is CheckEdit)
                {                     
                    CheckEdit chk = child as CheckEdit;
                    string strKey = regKey;
                    if (chk.Name != string.Empty)
                    {
                        strKey = parentKey + "\\" + chk.Name;
                        if (chk != null)
                        {
                            RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "Checked", chk.Checked);
                        }
                    }
                }


                #region "old code"
                // Save the child's value.
                //switch (child.GetType().Name)
                //{
                //    case "LayoutControl":
                //        LayoutControl layoutControl = child as LayoutControl;
                //        childKey = parentKey + "\\" + child.Name;

                //        SaveLayoutControlItems(childKey, layoutControl);

                //        //foreach (var item in layoutControl.Items)
                //        //{
                //        //    if (item.GetType() == typeof(LayoutControlGroup))
                //        //    {
                //        //        LayoutControlGroup itmm = (LayoutControlGroup)item;
                //        //        string childKey2 = string.Empty;
                //        //        if (itmm.Name != string.Empty)
                //        //            childKey2 = childKey + "\\" + itmm.Name;

                //        //        foreach (var itm in itmm.Items)
                //        //        {
                //        //            if (itm.GetType() == typeof(LayoutControlItem))
                //        //            {
                //        //                LayoutControlItem itx = (LayoutControlItem)itm;
                //        //                if (itx != null)
                //        //                {
                //        //                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                //        //                    {
                //        //                        if (itx.Name != string.Empty)
                //        //                            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "BackColor", ((LayoutControl)itx.Control).BackColor.ToArgb());
                //        //                    }
                //        //                    else
                //        //                    {
                //        //                        if (itx.Control is BaseEdit)
                //        //                        {
                //        //                            if (itx.Control.Name != string.Empty)
                //        //                            {
                //        //                                RegistryTools.WriteRegistry(Registry.CurrentUser, childKey + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                //        //                            }
                //        //                        }
                //        //                        if (itx.Control is UserControl)
                //        //                        {
                //        //                            SaveChildSettings(childKey + "\\" + itx.Control.Name, itx.Control);
                //        //                        }
                //        //                    }
                //        //                }
                //        //            }
                //        //        }
                //        //    }
                //        //}
                //        break;

                //    case "TextBox":
                //    case "ListBox":
                //    //case "ComboBox":
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, child.Text);
                //    //    break;
                //    //case "CheckBox":
                //    //    CheckBox chk = child as CheckBox;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name,
                //    //        chk.Checked.ToString());
                //    //    break;
                  

                //SaveSetting(regKey, child.GetType().Namespace + "." + parent.Name + "." + child.Name, "Checked", chk.Checked);
                //      chk.Checked.ToString());
              //  break;
                //    //case "RadioButton":
                //    //    RadioButton rad = child as RadioButton;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name,
                //    //        rad.Checked.ToString());
                //    //    break;
                //    //case "VScrollBar":
                //    //    VScrollBar vscr = child as VScrollBar;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, vscr.Value);
                //    //    break;
                //    //case "HScrollBar":
                //    //    HScrollBar hscr = child as HScrollBar;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, hscr.Value);
                //    //    break;
                //    //case "NumericUpDown":
                //    //    NumericUpDown nud = child as NumericUpDown;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, nud.Value);
                //    //    break;
                //    case "SplitContainerControl":
                //        dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                //        if (ctrl.Name != string.Empty)
                //        {
                //            RegistryTools.WriteRegistry(Registry.CurrentUser, parentKey + "\\" + ctrl.Name, "SplitterPosition", ctrl.SplitterPosition);
                //        }
                //        // SaveSetting(regKey, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".SplitterPosition", ctrl.SplitterPosition);
                //        //foreach (var ctl in ctrl.Panel1.Controls)
                //        //{
                //        //    if (ctl is dx1.SplitContainerControl)
                //        //    {
                //        //        dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                //        //        SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);

                //        //    }
                //        //}
                //        //foreach (var ctl in ctrl.Panel2.Controls)
                //        //{
                //        //    if (ctl is dx1.SplitContainerControl)
                //        //    {
                //        //        dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                //        //        SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);

                //        //    }
                //        //}                       //var name1 = child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Width";
                //        ////SaveSetting(app_name, name1, ctrl.Size.Width);

                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Height", ctrl.Size.Height);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Width", ctrl.Panel1.Size.Width);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Height", ctrl.Panel1.Size.Height);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Width", ctrl.Panel2.Size.Width);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Height", ctrl.Panel2.Size.Height);
                //        break;

                //        // Add other control types here.
                //}

                // Recursively save the child's children.
                #endregion "old Code"

                if (child is UserControl)
                { }
                else
                    SaveChildSettings(regKey, child);
            }
        }

  // Save all child control settings.
        public static void ClearChildSettings(string parentKey, Control parent)
        {
            //if (parent.Name != string.Empty)
            string regKey = parentKey;
            foreach (Control child in parent.Controls)
            {
                string childKey = "";
                if (child.Name != string.Empty)
                    regKey = parentKey + "\\" + child.Name;

                //if (child is GridControl)
                //{
                //    GridControl gridControl = child as GridControl;
                //    SaveGridControlItems(regKey, gridControl);
                //}

                if (child is LayoutControl)
                {
                    LayoutControl layoutControl = child as LayoutControl;
                    childKey = parentKey + "\\" + child.Name;

                    ClearLayoutControlItems(childKey, layoutControl);

                }
                //if (child is SplitContainerControl)
                //{
                //    childKey = parentKey + "\\" + child.Name;

                //    dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                //    if (ctrl.Name != string.Empty)
                //    {
                //        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                //        RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "Horizontal", ctrl.Horizontal);
               
                //    }
                //}

                //
                #region "old code"
                // Save the child's value.
                //switch (child.GetType().Name)
                //{
                //    case "LayoutControl":
                //        LayoutControl layoutControl = child as LayoutControl;
                //        childKey = parentKey + "\\" + child.Name;

                //        SaveLayoutControlItems(childKey, layoutControl);

                //        //foreach (var item in layoutControl.Items)
                //        //{
                //        //    if (item.GetType() == typeof(LayoutControlGroup))
                //        //    {
                //        //        LayoutControlGroup itmm = (LayoutControlGroup)item;
                //        //        string childKey2 = string.Empty;
                //        //        if (itmm.Name != string.Empty)
                //        //            childKey2 = childKey + "\\" + itmm.Name;

                //        //        foreach (var itm in itmm.Items)
                //        //        {
                //        //            if (itm.GetType() == typeof(LayoutControlItem))
                //        //            {
                //        //                LayoutControlItem itx = (LayoutControlItem)itm;
                //        //                if (itx != null)
                //        //                {
                //        //                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                //        //                    {
                //        //                        if (itx.Name != string.Empty)
                //        //                            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "BackColor", ((LayoutControl)itx.Control).BackColor.ToArgb());
                //        //                    }
                //        //                    else
                //        //                    {
                //        //                        if (itx.Control is BaseEdit)
                //        //                        {
                //        //                            if (itx.Control.Name != string.Empty)
                //        //                            {
                //        //                                RegistryTools.WriteRegistry(Registry.CurrentUser, childKey + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                //        //                            }
                //        //                        }
                //        //                        if (itx.Control is UserControl)
                //        //                        {
                //        //                            SaveChildSettings(childKey + "\\" + itx.Control.Name, itx.Control);
                //        //                        }
                //        //                    }
                //        //                }
                //        //            }
                //        //        }
                //        //    }
                //        //}
                //        break;

                //    case "TextBox":
                //    case "ListBox":
                //    //case "ComboBox":
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, child.Text);
                //    //    break;
                //    //case "CheckBox":
                //    //    CheckBox chk = child as CheckBox;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name,
                //    //        chk.Checked.ToString());
                //    //    break;
                //    case "CheckEdit":
                //        CheckEdit chk = child as CheckEdit;
                //        string strKey = regKey;
                //        if (chk.Name != string.Empty)
                //        {
                //            strKey = parentKey + "\\" + chk.Name;
                //            if (chk != null)
                //            {
                //                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "Checked", chk.Checked);
                //            }
                //        }

                //        //SaveSetting(regKey, child.GetType().Namespace + "." + parent.Name + "." + child.Name, "Checked", chk.Checked);
                //        //      chk.Checked.ToString());
                //        break;
                //    //case "RadioButton":
                //    //    RadioButton rad = child as RadioButton;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name,
                //    //        rad.Checked.ToString());
                //    //    break;
                //    //case "VScrollBar":
                //    //    VScrollBar vscr = child as VScrollBar;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, vscr.Value);
                //    //    break;
                //    //case "HScrollBar":
                //    //    HScrollBar hscr = child as HScrollBar;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, hscr.Value);
                //    //    break;
                //    //case "NumericUpDown":
                //    //    NumericUpDown nud = child as NumericUpDown;
                //    //    SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name, nud.Value);
                //    //    break;
                //    case "SplitContainerControl":
                //        dx1.SplitContainerControl ctrl = child as dx1.SplitContainerControl;
                //        if (ctrl.Name != string.Empty)
                //        {
                //            RegistryTools.WriteRegistry(Registry.CurrentUser, parentKey + "\\" + ctrl.Name, "SplitterPosition", ctrl.SplitterPosition);
                //        }
                //        // SaveSetting(regKey, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".SplitterPosition", ctrl.SplitterPosition);
                //        //foreach (var ctl in ctrl.Panel1.Controls)
                //        //{
                //        //    if (ctl is dx1.SplitContainerControl)
                //        //    {
                //        //        dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                //        //        SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);

                //        //    }
                //        //}
                //        //foreach (var ctl in ctrl.Panel2.Controls)
                //        //{
                //        //    if (ctl is dx1.SplitContainerControl)
                //        //    {
                //        //        dx1.SplitContainerControl ctl1 = ctl as dx1.SplitContainerControl;

                //        //        SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ctl1.Name + ".SplitterPosition", ctl1.SplitterPosition);

                //        //    }
                //        //}                       //var name1 = child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Width";
                //        ////SaveSetting(app_name, name1, ctrl.Size.Width);

                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Size.Height", ctrl.Size.Height);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Width", ctrl.Panel1.Size.Width);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel1.Size.Height", ctrl.Panel1.Size.Height);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Width", ctrl.Panel2.Size.Width);
                //        //SaveSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + ".Panel2.Size.Height", ctrl.Panel2.Size.Height);
                //        break;

                //        // Add other control types here.
                //}

                // Recursively save the child's children.
                #endregion "old Code"

                if (child is UserControl)
                { }
                else
                    SaveChildSettings(regKey, child);
            }
        }

        public static void SaveGridControlItems(string parentKey, GridControl gridControl)
        {
            string childKey = "";
            foreach (var item in gridControl.Views)
            {
                if (item is GridView)
                {
                    GridView itmm = (GridView)item;
                    string childKey2 = string.Empty;
                    if (itmm.Name != string.Empty)
                    {
                        childKey = parentKey + "\\" + itmm.Name;
                        //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey , "BackColor", itmm..BackColor.ToArgb());

                        foreach (var itm in itmm.Columns)
                        {
                            if (itm is GridColumn)
                            {
                                GridColumn itx = (GridColumn)itm;
                                if (itx != null)
                                {
                                    childKey2 = childKey + "\\" + itx.Name;
                                    if (itx.Tag != null)
                                        if (itx.Tag is Boolean)
                                        {
                                            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "Caption", itx.GetCaption());
                                            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "Tag", itx.Tag);
                                        }
                                    //if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                    //{
                                    //    SaveLayoutControlItems(childKey2 + "\\" + itx.Control.Name, itx.Control as LayoutControl);
                                    //}
                                    //else
                                    //{
                                    //    if (itx.Control is BaseEdit)
                                    //    {
                                    //        if (itx.Control.Name != string.Empty)
                                    //        {
                                    //            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                                    //        }
                                    //    }
                                    //    if (itx.Control is UserControl)
                                    //    {
                                    //        SaveChildSettings(childKey2 + "\\" + itx.Control.Name, itx.Control);
                                    //    }
                                    //}

                                }
                            }
                            if (itm is SplitContainerControl)
                            {
                                dx1.SplitContainerControl ctrl = itm as dx1.SplitContainerControl;
                                childKey = parentKey + "\\" + ctrl.Name;

                                if (ctrl.Name != string.Empty)
                                {
                                    RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                                }
                            }

                        }
                    }
                }
            }


        }
     public static void LoadGridControlItems(string parentKey, GridControl gridControl)
        {
            string childKey = "";
            foreach (var item in gridControl.Views)
            {
                if (item is GridView)
                {
                    GridView itmm = (GridView)item;
                    string childKey2 = string.Empty;
                    if (itmm.Name != string.Empty)
                    {
                        childKey = parentKey + "\\" + itmm.Name;
                        //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey , "BackColor", itmm..BackColor.ToArgb());

                        foreach (var itm in itmm.Columns)
                        {
                            if (itm is GridColumn)
                            {
                                GridColumn itx = (GridColumn)itm;
                                if (itx != null)
                                {
                                    childKey2 = childKey + "\\" + itx.Name;
                                    //if (itx.Tag != null)
                                    //    if (itx.Tag is Boolean)
                                    //    {
                                            var value = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "Caption");
                                            if (value != null)
                                                itx.Caption = Convert.ToString(value);
                                            var value2 = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey2 + "\\" + itx.Name, "Caption");
                                            if (value2 != null)
                                                itx.Tag = value2;
                                           
                                       // }
                                    //if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                    //{
                                    //    SaveLayoutControlItems(childKey2 + "\\" + itx.Control.Name, itx.Control as LayoutControl);
                                    //}
                                    //else
                                    //{
                                    //    if (itx.Control is BaseEdit)
                                    //    {
                                    //        if (itx.Control.Name != string.Empty)
                                    //        {
                                    //            RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                                    //        }
                                    //    }
                                    //    if (itx.Control is UserControl)
                                    //    {
                                    //        SaveChildSettings(childKey2 + "\\" + itx.Control.Name, itx.Control);
                                    //    }
                                    //}

                                }
                            }
                            if (itm is SplitContainerControl)
                            {
                                dx1.SplitContainerControl ctrl = itm as dx1.SplitContainerControl;
                                childKey = parentKey + "\\" + ctrl.Name;

                                if (ctrl.Name != string.Empty)
                                {
                                    RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                                }
                            }

                        }
                    }
                }
            }


        }

        public static void SaveLayoutControlItems(string parentKey, LayoutControl layoutControl)
        {
            string childKey = "";
            foreach (var item in layoutControl.Items)
            {
                if (item.GetType() == typeof(LayoutControlGroup))
                {
                    LayoutControlGroup itmm = (LayoutControlGroup)item;
                    string childKey2 = string.Empty;
                    if (itmm.Name != string.Empty)
                    {
                        childKey = parentKey + "\\" + itmm.Name;
                       //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey , "BackColor", itmm..BackColor.ToArgb());

                        foreach (var itm in itmm.Items)
                        {
                            if (itm.GetType() == typeof(LayoutControlItem))
                            {
                                LayoutControlItem itx = (LayoutControlItem)itm;
                                if (itx != null)
                                {
                                    childKey2 = childKey +"\\" + itx.Name;

                                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                    {
                                        SaveLayoutControlItems(childKey2 + "\\" + itx.Control.Name, itx.Control as LayoutControl);
                                    }
                                    else
                                    {
                                        if (itx.Control is BaseEdit)
                                        {
                                            if (itx.Control.Name != string.Empty)
                                            {
                                                RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                                            }
                                        }
                                        if (itx.Control is UserControl)
                                        {
                                            SaveChildSettings(childKey2 + "\\" + itx.Control.Name, itx.Control);
                                        }
                                    }
                                }
                            }
                            if (itm is SplitContainerControl)
                            {
                                 dx1.SplitContainerControl ctrl = itm as dx1.SplitContainerControl;
                               childKey = parentKey + "\\" + ctrl.Name;

                                if (ctrl.Name != string.Empty)
                                {
                                    RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                                }
                            }

                        }
                    }
                }
            }


        }
        

        public static void ClearLayoutControlItems(string parentKey, LayoutControl layoutControl)
        {
            string childKey = "";
            foreach (var item in layoutControl.Items)
            {
                if (item.GetType() == typeof(LayoutControlGroup))
                {
                    LayoutControlGroup itmm = (LayoutControlGroup)item;
                    string childKey2 = string.Empty;
                    if (itmm.Name != string.Empty)
                    {
                        childKey = parentKey + "\\" + itmm.Name;
                       //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey , "BackColor", itmm..BackColor.ToArgb());

                        foreach (var itm in itmm.Items)
                        {
                            if (itm.GetType() == typeof(LayoutControlItem))
                            {
                                LayoutControlItem itx = (LayoutControlItem)itm;
                                if (itx != null)
                                {
                                    childKey2 = childKey + "\\" + itx.Name;

                                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                    {
                                        ClearLayoutControlItems(childKey2 + "\\" + itx.Control.Name, itx.Control as LayoutControl);
                                    }
                                    else
                                    {
                                        if (itx.Control is BaseEdit)
                                            if (itx.Visible)
                                            {
                                                if (itx.Control is DateEdit)
                                                {
                                                    ((DateEdit)itx.Control).EditValue = DateTime.Now;
                                                }
                                                else
                                                {
                                                    if (itx.Control.Name != string.Empty)
                                                    {
                                                        var ctl = (BaseEdit)itx.Control;
                                                        if (ctl != null)
                                                            ctl.EditValue = null;

                                                       // ((BaseEdit)itx.Control).EditValue = null; //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey2 + "\\" + itx.Control.Name, "BackColor", itx.Control.BackColor.ToArgb());
                                                    }
                                                }
                                            }

                                        if (itx.Control is UserControl)
                                        {
                                            ClearChildSettings(childKey2 + "\\" + itx.Control.Name, itx.Control);
                                        }
                                    }
                                }
                            }
                            if (itm is SplitContainerControl)
                            {
                                 dx1.SplitContainerControl ctrl = itm as dx1.SplitContainerControl;
                               childKey = parentKey + "\\" + ctrl.Name;

                                if (ctrl.Name != string.Empty)
                                {
                                   // RegistryTools.WriteRegistry(Registry.CurrentUser, childKey, "SplitterPosition", ctrl.SplitterPosition);
                                }
                            }

                        }
                    }
                }
            }


        }
        

        public static void LoadLayoutControlItems(string parentKey, LayoutControl layoutControl)
        {
            string childKey = "";
            foreach (var item in layoutControl.Items)
            {
                if (item.GetType() == typeof(LayoutControlGroup))
                {
                    LayoutControlGroup itmm = (LayoutControlGroup)item;
                    string childKey2 = string.Empty;
                    if (itmm.Name != string.Empty)
                    {
                        childKey = parentKey + "\\" + itmm.Name;
                       //RegistryTools.WriteRegistry(Registry.CurrentUser, childKey , "BackColor", itmm..BackColor.ToArgb());

                        foreach (var itm in itmm.Items)
                        {
                            if (itm.GetType() == typeof(LayoutControlItem))
                            {
                                LayoutControlItem itx = (LayoutControlItem)itm;
                                if (itx != null)
                                {
                                    childKey2 = childKey +"\\" + itx.Name;

                                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                    {
                                        LoadLayoutControlItems(childKey2 + "\\" + itx.Control.Name, itx.Control as LayoutControl);
                                    }
                                    else
                                    {
                                        if (itx.Control is BaseEdit)
                                        {
                                            if (itx.Visible)
                                                if (itx.Control.Name != string.Empty)
                                                {
                                                    var bColor = RegistryTools.ReadRegistry2(Registry.CurrentUser, childKey2 + "\\" + itx.Control.Name, "BackColor");
                                                    if (bColor != null)
                                                        itx.Control.BackColor = Color.FromArgb(Convert.ToInt32(bColor));
                                                }
                                        }
                                        if (itx.Control is UserControl)
                                        {
                                            LoadChildSettings(childKey2 + "\\" + itx.Control.Name, itx.Control);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }


        }
    
        public static bool SerializeObject(this dx1.XtraForm obj)
        {
            if (true)
            {
                StreamWriter myWriter = null;
                XmlSerializer mySerializer = null;
                try
                {
                    // Create an XmlSerializer for the 
                    // ApplicationSettings type.
                    mySerializer = new XmlSerializer(
                      typeof(dx1.XtraForm));
                    myWriter =
                      new StreamWriter(Application.LocalUserAppDataPath
                      + @"\"+obj.Name.ToString()+".xml", false);
                    // Serialize this instance of the ApplicationSettings 
                    // class to the config file.
                    mySerializer.Serialize(myWriter, obj);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    // If the FileStream is open, close it.
                    if (myWriter != null)
                    {
                        myWriter.Close();
                    }
                }
            }
            return true;
        }
        public static string GetAppSetting(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }

        public static void SetAppSetting(string key, string value)
        {
            Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            if (ConfigurationManager.AppSettings[key] == "")
            {
                configuration.AppSettings.Settings.Add(key, value);
            }
            else
                configuration.AppSettings.Settings[key].Value = value;

            configuration.Save(ConfigurationSaveMode.Full, true);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }


}
