using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraLayout;
using DevExpress.Xpo;
using System.IO;
using System.Xml;
using DevExpress.Utils.Menu;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;


namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]
    public partial class McDataControl : DevExpress.XtraEditors.XtraUserControl
    {

        public string ParentFormName
        {
            get;
            set;
        }

        public McDataControl()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
        }

        public void makeCaptionSmallerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetFontSmaller();
        }

        public void makeCaptionBiggerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetFontBigger();
        }

        public void changeCaptionFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetLayoutItemFont();
        }
        public void changeControlFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }
        private void layoutControl_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            PopupMenuShowing(sender, e);
        }

        public void PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Larger", makeCaptionBiggerToolStripMenuItem_Click) { BeginGroup = true });
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmallerToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Control Font", changeControlFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Edit Font", changeEditFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Reset Appearance Layout", ResetAppearance));
            e.Menu.Items.Add(new DXMenuItem("Change Control Back Color", ChangeControlBackColor));
            e.Menu.Items.Add(new DXMenuItem("Change Caption Back Color", ChangeCaptionBackColor));

            e.Menu.Items.Add(new DXMenuItem("Reset Control Back Color", ResetLayoutBackColor));
           if (CurrentLayoutControlItem != null)
            {
                e.Menu.Items.Add(new DXMenuItem("Toggle Item", ToggleItem_Click));
            }


        }

        private void ChangeLayoutItemBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                SetBackColor(this, color);
            }

        }

        public void SetBackColor(Control control, Color color)
        {
            foreach (var layoutControl in control.Controls)
            {
                if (layoutControl is LayoutControl)
                {
                    SetBackColor(layoutControl as LayoutControl, color);
                }
            }


        }


        public void SetBackColor(LayoutControl layoutControl, Color color)
        {
            foreach (var item in this.layoutControl.Items)
            {
                if (item is LayoutControl)
                {
                    SetBackColor(item as LayoutControl, color);
        
                }
                if (item is LayoutControlGroup)
                {
                    LayoutControlGroup itmm = (LayoutControlGroup)item;

                    foreach (var itm in itmm.Items)
                    {
                        if (itm is LayoutControlItem)
                        {
                            LayoutControlItem itx = itm as LayoutControlItem;
                            itx.AppearanceItemCaption.BackColor = color; 

                        }
                     
                    }
                }
            }

        }
        private void ToggleItem_Click(object sender, EventArgs e)
        {
            LayoutControlItem layoutControlItem = sender as LayoutControlItem;
            if (layoutControlItem != null)
                layoutControlItem.ToggleItem();
        }

        private void ResetLayoutBackColor(object sender, EventArgs e)
        {
            this.ResetLayoutItemBackColor();
        }

        private void changeEditFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetControlFont();
        }

        public void SaveLayout(string name)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            foreach (var layoutControl in this.Controls)
            {
                if (layoutControl is LayoutControl)
                    if (layoutControl != null)
                    {
                        var layout = layoutControl as LayoutControl;
                        layout.SaveLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name + layout.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }
            }
        }
    

        public void SaveLayout(string name, Control control)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            foreach (var layoutControl in control.Controls)
            {
                if (layoutControl is LayoutControl)
                    if (layoutControl != null)
                    {
                        var layout = layoutControl as LayoutControl;
                        layout.SaveLayoutToXML(name+this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name+this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }
            }
        }
        public void RestoreLayout(string name)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            foreach (var layoutControl in this.Controls)
            {
                if (layoutControl is LayoutControl)
                    if (layoutControl != null)
                    {
                        var layout = layoutControl as LayoutControl;
                        layout.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

            }
        }

 
        
        public void RestoreLayout(string name, Control control)
        {
            //FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            foreach (var layoutControl in control.Controls)
            {
                if (layoutControl is LayoutControl)
                    if (layoutControl != null)
                    {
                        var layout = layoutControl as LayoutControl;
                        layout.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

            }
        }

        public void ResetAppearance(object sender, EventArgs e)
        {
            foreach (LayoutControl layoutControl in this.Controls)
            {
                if (layoutControl != null)
                {
                    if (this.ParentFormName != null)
                        McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.ParentFormName + this.Name + layoutControl.Name, layoutControl, IsResetDefaults: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
        }

        public LayoutControlItem CurrentLayoutControlItem;
        private void layoutControl_MouseDown(object sender, MouseEventArgs e)
        {
            var layoutCtrl = sender as LayoutControl;
            if (layoutCtrl != null)
            {
                var hitInfo = layoutCtrl.CalcHitInfo(e.Location);
                LayoutControlItem CurrentLayoutControlItem = hitInfo.Item as LayoutControlItem;
                if (Globals.LoggedPersonnel != null)
                    if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
                        if (e.Button == MouseButtons.Right)
                        {
                            // ShowContextMenu(layoutCtrl, hitInfo);
                        }
            }
        }

        public void ChangeControlBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                foreach (var layoutControl in this.Controls)
                {
                    if (layoutControl is LayoutControl)
                    {
                        LayoutControl layout = layoutControl as LayoutControl;
                        foreach (var item in layout.Items)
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
                                                ((LayoutControl)itm.Control).SetControlBackColor(color);

                                            }
                                            else
                                            {

                                                if (itm.Control is BaseEdit)
                                                    itm.Control.BackColor = color;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
       
        }

 public void ChangeCaptionBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                foreach (var layoutControl in this.Controls)
                {
                    if (layoutControl is LayoutControl)
                    {
                        LayoutControl layout = layoutControl as LayoutControl;
                        foreach (var item in layout.Items)
                        {
                            if (item.GetType() == typeof(LayoutControlGroup))
                            {
                                LayoutControlGroup itmm = (LayoutControlGroup)item;
                                itmm.AppearanceGroup.BackColor = color;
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
                                                //if (itm.Control is BaseEdit)
                                                  //  itm.Control.BackColor = color;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
       
        }


        public void ChangeControlFont(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                foreach (LayoutControl layoutControl in this.Controls)
                {
                    if (layoutControl != null)
                    {
                        foreach (var item in this.layoutControl.Items)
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
                                            itm.Control.BackColor = color;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void EnableEdit(bool isEnable)
        {
            if (isEnable)
                this.layoutControl.OptionsView.IsReadOnly = DevExpress.Utils.DefaultBoolean.False;
            else
                this.layoutControl.OptionsView.IsReadOnly = DevExpress.Utils.DefaultBoolean.True;

        }
    }
}
