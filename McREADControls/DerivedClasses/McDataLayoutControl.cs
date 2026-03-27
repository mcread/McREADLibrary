using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraLayout;
using DevExpress.Xpo;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DevExpress.Utils.Menu;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls.DerivedClasses
{
    public class McDataLayoutControl : DevExpress.XtraDataLayout.DataLayoutControl
    {

        public string ParentFormName
        {
            get;
            set;
        }

        public LayoutControlItem CurrentLayoutControlItem
        {
            get;
            set;
        }

        public McDataLayoutControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // McLayoutControl
            // 
            this.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.OptionsSerialization.RestoreGroupEnabled = true;
            this.OptionsSerialization.RestoreGroupPadding = true;
            this.OptionsSerialization.RestoreGroupSpacing = true;
            this.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.OptionsSerialization.RestoreRootGroupPadding = true;
            this.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.McLayoutControl_PopupMenuShowing);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        private void McLayoutControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Larger", makeCaptionBiggerToolStripMenuItem_Click) { BeginGroup = true });
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmallerToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Control Font", changeControlFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Edit Font", changeEditFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Reset Appearance Layout", ResetAppearance));
            e.Menu.Items.Add(new DXMenuItem("Change Caption Back Color", ChangeCaptionBackColor));
            e.Menu.Items.Add(new DXMenuItem("Change Control Back Color", ChangeControlBackColor));
            e.Menu.Items.Add(new DXMenuItem("SaveLayoutr", SaveLayout));
            if (CurrentLayoutControlItem != null)
            {
                e.Menu.Items.Add(new DXMenuItem("Toggle Item", ToggleItem_Click));
            }

        }

        private void ChangeCaptionBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                // foreach (LayoutControl layoutControl in this.Controls)
                //  {
                //      if (layoutControl != null)
                //      {
                foreach (var item in this.Items)
                {
                    if (item.GetType() == typeof(LayoutControlGroup))
                    {
                        ((LayoutControlGroup)item).SetCaptionBackColor(color);
                    }
                    else
                    {
                        if (item.GetType() == typeof(LayoutControlItem))
                        {
                            LayoutControlItem itx = (LayoutControlItem)item;
                            if (itx != null)
                            {
                                itx.AppearanceItemCaption.BackColor = color;

                              
                            }
                        }
                    }
                }
            }

        }

        private void SaveLayout(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DerivedClasses.McDataLayoutControl layoutControl, string HomeFolder = "")
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + Application.CompanyName + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                                                                                                                                                                                        //layoutControl.SetDefaultLayout();
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            if (layoutControl.IsModified)
                layoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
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

        private void changeEditFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.SetLayoutControlFont();
        }
        public void ResetAppearance(object sender, EventArgs e)
        {
            foreach (LayoutControl layoutControl in this.Controls)
            {
                if (layoutControl != null)
                {
                    if (this.ParentFormName != string.Empty)
                        McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.ParentFormName, layoutControl, IsResetDefaults: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
        }


        public void ChangeControlBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                // foreach (LayoutControl layoutControl in this.Controls)
                //  {
                //      if (layoutControl != null)
                //      {
                foreach (var item in this.Items)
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
                            if (item != null)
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
       
        }


        private void ToggleItem_Click(object sender, EventArgs e)
        {
            LayoutControlItem layoutControlItem = sender as LayoutControlItem;
            if (layoutControlItem != null)
                layoutControlItem.ToggleItem();
        }

    }
}
