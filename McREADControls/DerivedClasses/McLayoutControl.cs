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
using McREAD.Utilities;
using System.ComponentModel;
using System.Windows.Forms.Design;
using System.Drawing;

namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]
    //[Designer(typeof(ControlDesigner))]
    public class McLayoutControl : DevExpress.XtraLayout.LayoutControl
    {

        private Size oldSize;

        public bool IsResizing
        {
            get;
            set;
        }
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

        public string DefaulLayoutXmlFile
        {
            get;
            set;
        }

        public McLayoutControl() : base()
        {
            //  InitializeComponent();
            this.SetLayoutControlDefaultOptions();
            oldSize = this.Size;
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
            this.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.PopupMenuShowing += new DevExpress.XtraLayout.PopupMenuShowingEventHandler(this.McLayoutControl_PopupMenuShowing);
            this.Resize += new System.EventHandler(this.McLayoutControl_Resize);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }


        static DXSubMenuItem subMenuSaveToBranches = new DXSubMenuItem("Save Layout");
        static DXSubMenuItem subMenuRestoreFromBranches = new DXSubMenuItem("Restore Layout");

        public void McLayoutControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McLayoutControl source = (McLayoutControl)sender;
            ParentFormName = source.ParentFormName;

            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Larger", makeCaptionBiggerToolStripMenuItem_Click) { BeginGroup = true });
            e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmallerToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Control Font", changeControlFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Set Edit Font", changeEditFontToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Reset Appearance Layout", ResetAppearance));
            e.Menu.Items.Add(new DXMenuItem("Change Control Back Color", ChangeControlBackColor));
            e.Menu.Items.Add(new DXMenuItem("Change Caption Back Color", ChangeCaptionBackColor));
            e.Menu.Items.Add(new DXMenuItem("Reset Control Back Color", ResetControlBackColor));
            e.Menu.Items.Add(new DXMenuItem("Restore Default Layout", RestoreDefaultLayout));
            e.Menu.Items.Add(new DXMenuItem("Save Layout To Folder", SaveLayoutFromFolder));
            e.Menu.Items.Add(new DXMenuItem("Restore Layout From Folder", RestoreLayoutFromFolder));


            DXMenuItem dxResizing = new DXMenuItem("Toggle Resize Mode", ToggleResize_Click);
            if (IsResizing)
                dxResizing.Appearance.Font = new System.Drawing.Font(dxResizing.Appearance.Font, System.Drawing.FontStyle.Underline);

            e.Menu.Items.Add(dxResizing);
            if (CurrentLayoutControlItem != null)
            {
                e.Menu.Items.Add(new DXMenuItem("Toggle Item", ToggleItem_Click));
            }
            if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
            {
                if (ParentFormName != null)
                {
                    if (subMenuRestoreFromBranches.Items.Count == 0 || subMenuSaveToBranches.Items.Count == 0)
                    {
                        foreach (DevExpress.Xpo.DataViewRecord row in Globals.BranchLookUp)
                        {
                            DXMenuItem dxBranchMenuItem = new DXMenuItem(Convert.ToString(row["BranchCode"]), selectRestoreFromBranch);
                            dxBranchMenuItem.Tag = row;
                            subMenuRestoreFromBranches.Items.Add(dxBranchMenuItem);

                            DXMenuItem dxSaveBranchMenuItem = new DXMenuItem(Convert.ToString(row["BranchCode"]), selectSaveToBranch);
                            dxSaveBranchMenuItem.Tag = row;
                            subMenuSaveToBranches.Items.Add(dxSaveBranchMenuItem);
                        }
                        DXMenuItem dxRestoreFromFolderMenuItem = new DXMenuItem("From Folder", RestoreLayoutFromFolder);
                        //dxRestoreFromFolderMenuItem.Tag = row;
                        subMenuRestoreFromBranches.Items.Add(dxRestoreFromFolderMenuItem);

                        DXMenuItem dxSaveToFolderMenuItem = new DXMenuItem("To Folder", SaveLayoutToFolder);
                        //dxSaveToFolderMenuItem.Tag = row;
                        subMenuSaveToBranches.Items.Add(dxSaveToFolderMenuItem);

                    }
                    e.Menu.Items.Add(subMenuSaveToBranches);
                    e.Menu.Items.Add(subMenuRestoreFromBranches);

                    //e.Menu.Items.Add(new DXMenuItem("Restore Layout [Common]", RestoreLayoutFromCommon));

                    //  e.Menu.Items.Add(new DXMenuItem("Save Layout [Common]", SaveLayoutToCommon));
                }
            }

        }

        private void RestoreDefaultLayout(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ToggleResize_Click(object sender, EventArgs e)
        {
            this.IsResizing = !this.IsResizing;
        }

        private void selectSaveToBranch(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                DataViewRecord col = menuItem.Tag as DataViewRecord;
                if (col != null)
                {
                    SaveLayoutToCommon(this, settingsFolder: Convert.ToString(col["BranchCode"]));
                }
            }
        }

        private void selectRestoreFromBranch(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                DataViewRecord col = menuItem.Tag as DataViewRecord;
                if (col != null)
                {
                    RestoreLayoutFromCommon(this, settingsFolder: Convert.ToString(col["BranchCode"]));
                }
            }
        }

        public void RestoreLayoutFromCommon(Control control, string settingsFolder = null)
        {
            if (ParentFormName != null)
            {
                bool IsRestoreFromCommon = true;

                foreach (var childControl in control.Controls)
                {
                    if (childControl is LayoutControl)
                        if (childControl != null)
                        {
                            var layout = childControl as LayoutControl;
                            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(ParentFormName + this.Name, layout, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                            layout.RestoreLayoutFromXML(ParentFormName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                        }

                }
            }

            oldSize = this.Size;
        }

        private void SaveLayoutToCommon(object sender, EventArgs e)
        {
            SaveLayoutToCommon(sender as Control);
        }

        public void SaveLayoutToCommon(Control control, string settingsFolder = null)
        {
            //FormHelper.SaveChildControlSettings(this);
            // RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            bool IsSaveToCommon = true;
            if (ParentFormName != null)
            {
                foreach (var childControl in control.Controls)
                {
                    if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
                        if (childControl is LayoutControl)
                            if (childControl != null)
                            {
                                var layout = childControl as LayoutControl;
                                layout.SaveLayoutToXML(ParentFormName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                                McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name + layout.Name, layout, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                            }
                }
            }
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }

        private void RestoreCommonLayout(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
            {

            }
            // this.RestoreLayoutFromCommon();
            oldSize = this.Size;
        }

        private void SaveLayoutToFolder(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            string folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);
            this.SaveLayout(name: this.ParentFormName, folderPath: folderPath);

        }

        private void RestoreLayoutFromFolder(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            string folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);
            this.RestoreLayout(name: this.ParentFormName, folderPath: folderPath);

            oldSize = this.Size;
        }

        public void ChangeCaptionBackColor(object sender, EventArgs e)
        {
            DialogResult result = DialogResult.None;

            var color = this.GetColor(out result);

            if (color != null && result == DialogResult.OK)
            {
                //foreach (var layoutControl in this.Items)
                //{
                //    if (layoutControl is LayoutControl)
                //    {
                //        LayoutControl layout = layoutControl as LayoutControl;
                foreach (var item in this.Items)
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
                //  }
                //}
            }

        }

        private void SaveLayoutFromFolder(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            string folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);
            this.SaveLayout(name: this.ParentFormName, folderPath: folderPath);

        }

        public void SaveLayout(string parentName, string settingsFolder = null, bool IsSaveToCommon = false, string RootFolder = "", string FilePath = "")
        {
            this.SaveLayoutToXML(parentName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            // McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void RestoreLayout(string parentName, string settingsFolder = null, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "", bool IsRestoreDefault = false)
        {

            this.RestoreLayoutFromXML(parentName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon, IsRestoreDefault: IsRestoreDefault);
            // McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreToCommon: IsRestoreToCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            oldSize = this.Size;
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
            foreach (var layoutControl in this.Controls)
            {
                if (layoutControl is LayoutControl)
                {
                    if (this.ParentFormName != string.Empty)
                        ((LayoutControl)layoutControl).RestoreAppearanceLayoutFromXML(this.ParentFormName, IsResetDefaults: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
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
                                        //  if (itm.Control is BaseEdit)
                                        itm.Control.BackColor = color;
                                    }
                                }
                            }
                            else
                                itm.Control.BackColor = color;
                        }
                    }
                    //   }
                    //    }
                }
            }
        }

        public void ResetControlBackColor(object sender, EventArgs e)
        {
            // DialogResult result = DialogResult.None;

            var color = System.Drawing.Color.Empty;

            if (color != null)
            {
                // foreach (LayoutControl layoutControl in this.Controls)
                //  {
                //      if (layoutControl != null)
                //      {
                foreach (var item in this.Items)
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
                                        //  if (itm.Control is BaseEdit)
                                        itm.Control.BackColor = color;
                                    }
                                }


                            }
                            else
                                itm.Control.BackColor = color;
                        }
                    }
                    //   }
                    //    }
                }
            }
        }

        private void ToggleItem_Click(object sender, EventArgs e)
        {
            LayoutControlItem layoutControlItem = sender as LayoutControlItem;
            if (layoutControlItem != null)
                layoutControlItem.ToggleItem();
        }

        private void McLayoutControl_Resize(object sender, EventArgs e)
        {
            if (IsResizing)
            {
                // Calculate the rate of change for width and height
                float widthRatio = (float)this.Width / oldSize.Width;
                float heightRatio = (float)this.Height / oldSize.Height;

                // Determine the overall scaling factor, averaging width and height scaling
                float scaleFactor = (widthRatio + heightRatio) / 2;
                // Resize the parent control (e.g., the form) based on the container control size
                Control container = sender as Control;

                // Example: Resize the parent control to match the size of the container control
                if (container != null && container.Parent != null)
                {
                    // Resize the parent control (e.g., a Panel) based on the scale factor
                    container.Parent.ResizeControl(scaleFactor);
                }
            }
        }
      
    }
}
