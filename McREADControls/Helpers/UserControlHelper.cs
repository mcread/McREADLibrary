using DevExpress.XtraLayout;
using System;
using System.Drawing;
using DevExpress.Utils.Menu;
using System.Windows.Forms;
using McREAD.Utilities;
using DevExpress.XtraEditors;
using System.IO;
using DevExpress.Utils;
using DevExpress.CodeParser;
using Enterprise.Controls.DerivedClasses;
using DevExpress.XtraDataLayout;

namespace Enterprise.Controls.Helpers
{
    public static class UserControlHelper
    {

        public static void RestoreLayoutFromXML(this UserControl ctrl, string frm, LayoutControl layoutControl, string HomeFolder = "")
        {
            //if (layoutControl is McLayoutControl)
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
            if (File.Exists(filepath2))
                layoutControl.RestoreLayoutFromXml(filepath2);
            else
                if (File.Exists(filepath1))
                layoutControl.RestoreLayoutFromXml(filepath1);
        }

        public static Color GetColor(this DevExpress.XtraEditors.XtraUserControl userControl, out DialogResult dialogResult)
        {
            dialogResult = DialogResult.None;
            ColorDialog colorDlg = new ColorDialog();
            dialogResult = colorDlg.ShowDialog();
            return colorDlg.Color;
            //if( colorDlg.ShowDialog()== DialogResult.OK)
            // {
            //     return colorDlg.Color;

            // }

        }
        public static Color GetColor(this DevExpress.XtraLayout.LayoutControl userControl, out DialogResult dialogResult)
        {
            dialogResult = DialogResult.None;
            ColorDialog colorDlg = new ColorDialog();
            dialogResult = colorDlg.ShowDialog();
            return colorDlg.Color;
            //if( colorDlg.ShowDialog()== DialogResult.OK)
            // {
            //     return colorDlg.Color;

            // }

        }

        public static void SetLayoutItemFont(this DevExpress.XtraEditors.XtraUserControl userControl)
        {
            FontDialog fontDlg = new FontDialog();
            //fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;

            fontDlg.ShowDialog();
            
            foreach (var control in userControl.Controls)
            {
                if (control is DevExpress.XtraLayout.LayoutControl)
                {
                    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            LayoutControlItem itx = (LayoutControlItem)ctrl;
                            if (itx != null)
                            {
                                if (itx.Control is LayoutControl)
                                    ((LayoutControl)itx.Control).SetLayoutItemFont(fontDlg.Font, fontDlg.Color);
                            }
                            else
                            {
                                DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                                item.AppearanceItemCaption.Font = fontDlg.Font;
                                item.AppearanceItemCaption.ForeColor = fontDlg.Color;
                                item.AppearanceItemCaption.Options.UseForeColor = true;
                            }
                        }

                        if (ctrl is DevExpress.XtraLayout.LayoutControl)
                        {
                            DevExpress.XtraLayout.LayoutControl layoutContrl = ctrl as DevExpress.XtraLayout.LayoutControl;
                            foreach (var ctl in layoutContrl.Items)
                            {
                                if (ctl is DevExpress.XtraLayout.LayoutControlItem)
                                {
                                    DevExpress.XtraLayout.LayoutControlItem item = ctl as DevExpress.XtraLayout.LayoutControlItem;
                                    item.AppearanceItemCaption.Font = fontDlg.Font;
                                    item.AppearanceItemCaption.ForeColor = fontDlg.Color;
                                    item.AppearanceItemCaption.Options.UseForeColor = true;

                                }
                            }
                        }
                    }
                }
            }
        }
        public static void SetLayoutItemFont(this DevExpress.XtraLayout.LayoutControl userControl, Font font = null, object fColor=null)
        {
            if (font == null)
            {
                FontDialog fontDlg = new FontDialog();
                //fontDlg.Font = this.Appearance.Row.Font;
                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.FontMustExist = true;
                fontDlg.AllowSimulations = true;
                fontDlg.ShowColor = true;
                fontDlg.ShowDialog();
                foreach (var control in userControl.Items)
                {
                    if (control is DevExpress.XtraLayout.LayoutControlGroup)
                    {
                        ((DevExpress.XtraLayout.LayoutControlGroup)control).SetCaptionFont(fontDlg.Font, fontDlg.Color);
                    }
                    if (control is DevExpress.XtraLayout.LayoutControl)
                    {
                        DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                        foreach (var ctrl in layoutControl.Items)
                        {
                            if (ctrl is DevExpress.XtraLayout.LayoutControlGroup)
                            {
                                ((DevExpress.XtraLayout.LayoutControlGroup)ctrl).SetCaptionFont(fontDlg.Font,fontDlg.Color);
                            }
                            if (ctrl is DevExpress.XtraLayout.LayoutControl)
                            {
                                DevExpress.XtraLayout.LayoutControl layoutContrl = ctrl as DevExpress.XtraLayout.LayoutControl;
                                foreach (var ctl in layoutContrl.Items)
                                {
                                    if (ctl is DevExpress.XtraLayout.LayoutControlItem)
                                    {
                                        DevExpress.XtraLayout.LayoutControlItem item = ctl as DevExpress.XtraLayout.LayoutControlItem;
                                        item.AppearanceItemCaption.Font = fontDlg.Font;
                                        item.AppearanceItemCaption.ForeColor = fontDlg.Color;
                                        item.AppearanceItemCaption.Options.UseForeColor = true;


                                    }
                                }
                            }
                        }
                    }
                }
          
            }
            else
            {
                foreach (var control in userControl.Items)
                {
                    if (control is DevExpress.XtraLayout.LayoutControlGroup)
                    {
                        ((DevExpress.XtraLayout.LayoutControlGroup)control).SetCaptionFont(font, (Color)fColor);
                    }
                    if (control is DevExpress.XtraLayout.LayoutControl)
                    {
                        DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                        foreach (var ctrl in layoutControl.Items)
                        {
                            if (ctrl is DevExpress.XtraLayout.LayoutControlGroup)
                            {
                                ((DevExpress.XtraLayout.LayoutControlGroup)ctrl).SetCaptionFont(font,(Color)fColor);
                            }
                            if (ctrl is DevExpress.XtraLayout.LayoutControl)
                            {
                                DevExpress.XtraLayout.LayoutControl layoutContrl = ctrl as DevExpress.XtraLayout.LayoutControl;
                                foreach (var ctl in layoutContrl.Items)
                                {
                                    if (ctl is DevExpress.XtraLayout.LayoutControlItem)
                                    {
                                        DevExpress.XtraLayout.LayoutControlItem item = ctl as DevExpress.XtraLayout.LayoutControlItem;
                                        item.AppearanceItemCaption.Font = font;
                                        item.AppearanceItemCaption.ForeColor = (Color) fColor;
                                        item.AppearanceItemCaption.Options.UseForeColor = true;

                                    }
                                }
                            }
                        }
                    }
                }

            }
        }
        public static void SetLayoutControlFont(this DevExpress.XtraEditors.XtraUserControl userControl, Font font = null, object fColor=null)
        {
            if (font == null)
            {
                FontDialog fontDlg = new FontDialog();
                //fontDlg.Font = this.Appearance.Row.Font;
                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.FontMustExist = true;
                fontDlg.AllowSimulations = true;
                fontDlg.ShowColor = true;
                fontDlg.ShowDialog();

                foreach (var layoutControl in userControl.Controls)
                {
                    if (layoutControl is LayoutControl)
                        ((LayoutControl)layoutControl).SetControlFont(fontDlg.Font, fontDlg.Color);
                    if (layoutControl is DataLayoutControl)
                        ((DataLayoutControl)layoutControl).SetControlFont(fontDlg.Font, fontDlg.Color);
                }
            }
            else
            {
                foreach (var layoutControl in userControl.Controls)
                {
                    if (layoutControl is LayoutControl)
                        ((LayoutControl)layoutControl).SetControlFont(font, (Color)fColor);
                    if (layoutControl is DataLayoutControl)
                        ((DataLayoutControl)layoutControl).SetControlFont(font, (Color)fColor);
                }
            }

        }

        public static void SetLayoutControlFont(this DevExpress.XtraLayout.LayoutControl userControl, Font font = null, object fColor=null)
        {
            if (font == null)
            {
                FontDialog fontDlg = new FontDialog();
                //fontDlg.Font = this.Appearance.Row.Font;
                fontDlg.ShowApply = true;
                fontDlg.ShowEffects = true;
                fontDlg.FontMustExist = true;
                fontDlg.AllowSimulations = true;
                fontDlg.ShowColor = true;

                if (fontDlg.ShowDialog() == DialogResult.OK)
                {
                    foreach (var layoutControl in userControl.Items)
                    {
                        if (layoutControl is LayoutControl)
                            ((LayoutControl)layoutControl).SetControlFont(fontDlg.Font, fontDlg.Color);
                        if (layoutControl is LayoutControlGroup)
                            ((LayoutControlGroup)layoutControl).SetControlFont(fontDlg.Font, fontDlg.Color);

                    }
                }
            }
            else
            {
                foreach (var layoutControl in userControl.Items)
                {
                    if (layoutControl is LayoutControl)
                        ((LayoutControl)layoutControl).SetControlFont(font,(Color) fColor);
                    if (layoutControl is LayoutControlGroup)
                        ((LayoutControlGroup)layoutControl).SetControlFont(font, (Color) fColor);

                }
            }
        }


        public static void ResetLayoutItemBackColor(this DevExpress.XtraEditors.XtraUserControl userControl)
        {
            foreach (var control in userControl.Controls)
            {
                if (control is DevExpress.XtraLayout.LayoutControl)
                {
                    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                            {
                                item.AppearanceItemCaption.Reset();
                                item.AppearanceItemCaption.BackColor = default(Color);
                                if (item.Control != null)
                                {
                                    if (item.Control is DevExpress.XtraLayout.LayoutControl)
                                    {
                                        ((LayoutControl)item.Control).ResetLayoutItemBackColor();

                                    }
                                    else
                                    {
                                        if (item.Control.BackColor != null)
                                            item.Control.BackColor = default(Color);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void SetControlBackColor(this DevExpress.XtraLayout.LayoutControl layoutControl, Color color)
        {
            foreach (var item in layoutControl.Items)
            {
                if (item.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)item).SetControlBackColor(color);
                }
                else
                {
                    if (item.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)item;
                        if (itx != null)
                        {
                            if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                            {
                                ((LayoutControl)itx.Control).SetControlBackColor(color);
                            }
                            else
                            {
                                if (itx.Control is BaseEdit)
                                    itx.Control.BackColor = color;
                            }
                        }
                    }
                }
            }
        }

        public static void SetControlBackColor(this DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup, Color color)
        {
            foreach (var itm in layoutControlGroup.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetControlBackColor(color);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                        {
                            if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                            {
                                ((LayoutControl)itx.Control).SetControlBackColor(color);

                            }
                            else
                            {

                                if (itx.Control is BaseEdit)
                                    itx.Control.BackColor = color;
                            }
                        }
                    }
                }
            }

        }


        public static void SetCaptionBackColor(this DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup, Color color)
        {
            foreach (var itm in layoutControlGroup.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetCaptionBackColor(color);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                        {
                            itx.AppearanceItemCaption.BackColor = color;
                        }
                    }
                }
            }

        }

        public static void SetCaptionFont(this DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup, Font font, Color fColor)
        {
            foreach (var itm in layoutControlGroup.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetCaptionFont(font, fColor);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                        {
                            if (itx.Control is LayoutControl)
                                ((LayoutControl)itx.Control).SetCaptionFont(font, fColor);
                            else
                            {
                                itx.AppearanceItemCaption.Font = font;
                                itx.AppearanceItemCaption.ForeColor = fColor;
                                itx.AppearanceItemCaption.Options.UseForeColor = true;

                            }
                        }
                    }
                }
            }

        }
 
        public static void SetCaptionFont(this DevExpress.XtraLayout.LayoutControl layoutControl, Font font, Color fColor)
        {
            foreach (var itm in layoutControl.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetCaptionFont(font, fColor);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                        {
                            if (itx.Control is LayoutControl)
                                ((LayoutControl)itx.Control).SetCaptionFont(font, fColor);
                            else
                            {
                                itx.AppearanceItemCaption.Font = font;
                                itx.AppearanceItemCaption.ForeColor = fColor;
                                itx.AppearanceItemCaption.Options.UseForeColor = true;

                            }
                        }
                    }
                }
            }

        }

       public static void SetControlFont(this DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup, Font font, Color fColor)
        {
            foreach (var itm in layoutControlGroup.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetControlFont(font, fColor);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                          //  if (itx.Control is BaseEdit)
                          //  {
                                itx.Control.Font = font;
                                itx.Control.ForeColor = fColor;
                          //  }
                    }
                }
            }

        }

        public static void SetControlFont(this DevExpress.XtraLayout.LayoutControl layoutControl, Font font, Color fColor)
        {
            foreach (var itm in layoutControl.Items)
            {
                if (itm.GetType() == typeof(LayoutControlGroup))
                {
                    ((LayoutControlGroup)itm).SetControlFont(font, fColor);
                }
                else
                {
                    if (itm.GetType() == typeof(LayoutControlItem))
                    {
                        LayoutControlItem itx = (LayoutControlItem)itm;
                        if (itx != null)
                        {
                            if (itx.Control is LayoutControl)
                                ((LayoutControl)itx.Control).SetLayoutControlFont(font, fColor);

                          //  if (itx.Control is BaseEdit)
                          //  {
                                itx.Control.Font = font;
                                itx.Control.ForeColor = fColor;
                         //   }
                        }
                    }
                }
            }

        }
        public static void SetCaptionBackColor(this DevExpress.XtraLayout.LayoutControl layoutControl, Color color)
        {
            foreach (var item in layoutControl.Items)
            {
                if (item.GetType() == typeof(LayoutControlGroup))
                {
                    LayoutControlGroup itmm = (LayoutControlGroup)item;

                    foreach (LayoutControlItem itm in itmm.Items)
                    {
                        if (itm.GetType() == typeof(LayoutControlItem))
                        {
                            LayoutControlItem itx = (LayoutControlItem)itm;
                            if (itm != null)
                            {
                                if (itm.Control is DevExpress.XtraLayout.LayoutControl)
                                {
                                    ((LayoutControl)itm.Control).SetCaptionBackColor(color);

                                }
                                else
                                {
                                    itm.AppearanceItemCaption.BackColor = color;
                                    // if (itm.Control is BaseEdit)
                                    //   itm.Control.BackColor = color;
                                }
                            }
                        }
                    }
                }
            }
        }




        public static void ResetLayoutItemBackColor(this DevExpress.XtraLayout.LayoutControl layoutControl)
        {
            foreach (var ctrl in layoutControl.Items)
            {
                if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                {
                    DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                    {
                        item.AppearanceItemCaption.Reset();
                        item.AppearanceItemCaption.BackColor = Color.Empty;
                        if (item.Control != null)
                        {
                            if (item.Control is LayoutControl)
                                ((LayoutControl)item.Control).ResetLayoutItemBackColor();
                            else
                            {
                                if (item.Control.BackColor != null)
                                    item.Control.BackColor = Color.Empty;
                            }
                        }
                        else
                        {
                            if (item.Control.BackColor != null)
                                item.Control.BackColor = Color.Empty;

                            if (item.Control is CheckBox)
                                ((CheckBox)item.Control).BackColor = Color.Empty;
                        }
                    }
                }
            }


        }
        public static void SetFontSmaller(this DevExpress.XtraEditors.XtraUserControl userControl)
        {
            foreach (var control in userControl.Controls)
            {
                if (control is DevExpress.XtraLayout.LayoutControl)
                {
                    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                            if (item.Control is DevExpress.XtraLayout.LayoutControl)
                            {
                                (item.Control as LayoutControl).SetFontSmaller();
                            }
                            else
                            {
                                Font font = item.AppearanceItemCaption.Font;
                                CFunctions.GetFontSmaller(item, ref font);
                                item.AppearanceItemCaption.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                            }
                        }
                    }
                }
            }
        }

        public static void SetFontSmaller(this DevExpress.XtraLayout.LayoutControl userControl)
        {
            foreach (var control in userControl.Items)
            {
                if (control is LayoutControlGroup)
                    ((LayoutControlGroup)control).SetFontSmaller();
                //if (control is DevExpress.XtraLayout.LayoutControl)
                //{
                //    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                //    foreach (var ctrl in layoutControl.Items)
                //    {
                //        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                //        {
                //            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                //            Font font = item.AppearanceItemCaption.Font;
                //            CFunctions.GetFontSmaller(item, ref font);
                //            item.AppearanceItemCaption.Font = new Font(font.Name, font.Size, font.Style, font.Unit);

                //        }
                //    }
                //}
            }
        }

        public static void SetFontSmaller(this DevExpress.XtraLayout.LayoutControlGroup userControl)
        {
            foreach (var control in userControl.Items)
            {
                if (control is DevExpress.XtraLayout.LayoutControlGroup)
                    ((LayoutControlGroup)control).SetFontSmaller();
                else
               if (control is LayoutItem)
                {

                    DevExpress.XtraLayout.LayoutControlItem item = control as DevExpress.XtraLayout.LayoutControlItem;
                    Font font = item.AppearanceItemCaption.Font;
                    CFunctions.GetFontSmaller(item, ref font);
                    item.AppearanceItemCaption.Font = font;


                }
            }
        }
    
  public static void SetFontBigger(this DevExpress.XtraLayout.LayoutControlGroup userControl)
        {
            foreach (var control in userControl.Items)
            {
                if (control is DevExpress.XtraLayout.LayoutControlGroup)
                    ((LayoutControlGroup)control).SetFontBigger();
                else
               if (control is LayoutItem)
                {
                    DevExpress.XtraLayout.LayoutControlItem item = control as DevExpress.XtraLayout.LayoutControlItem;
                    Font font = item.AppearanceItemCaption.Font;
                    CFunctions.GetFontLarger(item, ref font);
                    item.AppearanceItemCaption.Font = font;
                }
            }
        }        


        public static void SetFontBigger(this DevExpress.XtraEditors.XtraUserControl userControl)
        {
            foreach (var control in userControl.Controls)
            {
                if (control is DevExpress.XtraLayout.LayoutControl)
                {
                    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                            if (item.Control is DevExpress.XtraLayout.LayoutControl)
                            {
                                (item.Control as LayoutControl).SetFontBigger();
                            }
                            else
                            {
                                Font font = item.AppearanceItemCaption.Font;
                                CFunctions.GetFontLarger(item, ref font);
                                item.AppearanceItemCaption.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                            }
                        }
                    }
                }
            }
        }


        public static void SetFontBigger(this DevExpress.XtraLayout.LayoutControl userControl)
        {
            foreach (var control in userControl.Items)
            {
                if (control is LayoutControlGroup)
                    ((LayoutControlGroup)control).SetFontBigger();
            }
        }

        public static void SetControlFont(this DevExpress.XtraEditors.XtraUserControl userControl)
        {
            FontDialog fontDlg = new FontDialog();
            //fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            foreach (var control in userControl.Controls)
            {
                if (control is DevExpress.XtraLayout.LayoutControl)
                {
                    DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
                            if (item.Control is BaseEdit)
                            {
                                BaseEdit baseEdit = (BaseEdit)item.Control;
                                if (baseEdit != null)
                                {
                                    baseEdit.Properties.Appearance.Font = new Font(fontDlg.Font.Name, fontDlg.Font.Size, fontDlg.Font.Style);
                                }
                            }

                        }
                    }
                }
            }
        }

        public static void ToggleItem(this LayoutControlItem layoutControlItem)
        {
            layoutControlItem.Enabled = !layoutControlItem.Enabled;
        }
        //public static void ChangeAppearance(this DevExpress.XtraEditors.XtraUserControl userControl)
        //{
        //    Enterprise.Controls.Helpers.xdlgAppearanceDialog xdlg = new xdlgAppearanceDialog();
        //    bool IsExit = false;
        //    foreach (var control in userControl.Controls)
        //    {
        //        if (control is DevExpress.XtraLayout.LayoutControl)
        //        {
        //            DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
        //            foreach (var ctrl in layoutControl.Items)
        //            {
        //                if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
        //                {
        //                    DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
        //                    xdlg.SetSelectedObject = item;
        //                    IsExit = true;
        //                    break;
        //                }
        //            }
        //        }
        //        if (IsExit)
        //            break;
        //    }
        //    xdlg.ShowDialog();
        //    if (xdlg.DialogResult == DialogResult.OK)
        //    {
        //        foreach (var control in userControl.Controls)
        //        {
        //            if (control is DevExpress.XtraLayout.LayoutControl)
        //            {
        //                DevExpress.XtraLayout.LayoutControl layoutControl = control as DevExpress.XtraLayout.LayoutControl;
        //                foreach (var ctrl in layoutControl.Items)
        //                {
        //                    if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
        //                    {

        //                        DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
        //                        item.Assign(xdlg.DefinedAppearance);
        //                        if (ctrl is BaseStyleControl)
        //                        {
        //                            BaseStyleControl ctl = ctrl as BaseStyleControl;
        //                            ctl.Appearance.Assign(xdlg.DefinedAppearance);
        //                        }

        //                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
        //                        {
        //                            DevExpress.XtraLayout.LayoutControlItem item = ctrl as DevExpress.XtraLayout.LayoutControlItem;
        //                            xdlg.SetSelectedObject = item;
        //                            IsExit = true;
        //                            break;
        //                        }

        //                        // Font font = item.AppearanceItemCaption.Font;
        //                        // CFunctions.GetFontLarger(item, ref font);
        //                        // item.AppearanceItemCaption.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}



    }
}
