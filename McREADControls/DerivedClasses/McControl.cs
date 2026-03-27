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
using System.Windows.Forms.Design;
using DevExpress.XtraRichEdit.Import.Html;
using DevExpress.DataAccess.Native.Data;
using Microsoft.Win32;
using System.Web.UI.WebControls.WebParts;
using DevExpress.Utils.Extensions;
using DevExpress.CodeParser;
//using System.Web.UI.Design;
//using ControlDesigner = System.Windows.Forms.Design.ControlDesigner;

namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]
    [Designer(typeof(ControlDesigner))]
    public partial class McControl : DevExpress.XtraEditors.XtraUserControl
    {

        public bool IsInCustomization
        {
            get;
            set;
        }
        #region "Resize"

        private bool bIsResizing;
        private Point oldPoint;
        private Size oldSize;
        

        /*
        protected override void OnMouseDown(MouseEventArgs e)
        {
           
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

          
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

          
        }
        */


     
        protected void McControl_Resize(object sender, EventArgs e)
        {
            if (!bIsResizing)
                return;

            if (oldSize.Width != 0 && oldSize.Height != 0)
            {
                // Calculate the rate of change for width and height
                float widthRatio = (float)this.Width / oldSize.Width;
                float heightRatio = (float)this.Height / oldSize.Height;

                // Determine the overall scaling factor, averaging width and height scaling
                float scaleFactor = (widthRatio + heightRatio) / 2;

                // Recursively resize all controls
                //if (scaleFactor != float.NaN)
                this.Controls.ResizeControls(widthRatio, heightRatio, scaleFactor);


                // Resize the parent control (e.g., the form) based on the container control size
                Control container = sender as Control;

                // Example: Resize the parent control to match the size of the container control
                if (container != null && container.Parent != null)
                {
                    // Resize the parent control (e.g., a Panel) based on the scale factor
                    container.Parent.ResizeControl(scaleFactor);
                }


                // Update the old size to the current size
                oldSize = this.Size;
            }
        }

        private void layoutControl_Resize(object sender, EventArgs e)
        {
            if (!bIsResizing)
                return;

            if (oldSize.Width != 0 && oldSize.Height != 0)
            {
                // Calculate the rate of change for width and height
                float widthRatio = (float)this.Width / oldSize.Width;
                float heightRatio = (float)this.Height / oldSize.Height;

                // Determine the overall scaling factor, averaging width and height scaling
                float scaleFactor = (widthRatio + heightRatio) / 2;

                // Recursively resize all controls
                //if (scaleFactor != float.NaN)
                this.Controls.ResizeControls(widthRatio, heightRatio, scaleFactor);


                // Resize the parent control (e.g., the form) based on the container control size
                Control container = sender as Control;

                // Example: Resize the parent control to match the size of the container control
                if (container != null && container.Parent != null)
                {
                    // Resize the parent control (e.g., a Panel) based on the scale factor
                    container.Parent.ResizeControl(scaleFactor);
                }


                // Update the old size to the current size
                oldSize = this.Size;
            }

        }
        
        #endregion "Resize"


        #region "Properties"
        public string strAND
        {
            get;
            set;
        }
        public string strRange
        {
            get;
            set;
        }
        public string strWhere
        {
            get;
            set;
        }

        public string DateColumn
        {
            get;
            set;
        }

        public string BranchIdColumn
        {
            get;
            set;
        }

        public string SelectedHostBranchIds
        {
            get;
            set;
        }


    

        public DateTime StartDate
        {
            get;
            set;
        }

        public DateTime EndDate
        {
            get;
            set;
        }


        public string ParentFormName
        {
            get;
            set;
        }

        public bool IsSaveToCommon
        {
            get;
            set;
        }

        public bool IsRestoreFromCommon
        {
            get;
            set;
        }


        public string XML_LayoutPath
        {
            get;
            set;

        }


        #endregion "Properties"
        static Control _lastRightClickedControl;
        public McControl()
        {
              InitializeComponent();
            

            this.layoutControl.SetLayoutControlDefaultOptions();
            if (this.ParentForm != null)
                this.ParentFormName = this.ParentForm.Name;
            oldSize = this.Size;



            //drag and drop settings
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.BackColor = Color.LightGray; // for demo

            // simple animation pulse
            animationTimer = new Timer { Interval = 80 };
            animationTimer.Tick += (s, e) =>
            {
                if (dragging)
                {
                    borderOffset = (borderOffset + 1) % 6;
                    this.Invalidate();
                }
            };


            // Handle mouse down on all controls in the layout
            foreach (Control control in layoutControl.Controls)
            {
                control.MouseDown += Control_MouseDown;
            }

            // Also handle when new controls are added
            layoutControl.ControlAdded += LayoutControl1_ControlAdded;
        }


        private void LayoutControl1_ControlAdded(object sender, ControlEventArgs e)
        {
            e.Control.MouseDown += Control_MouseDown;
        }

        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Store which control was right-clicked
                _lastRightClickedControl = sender as Control;

                // Show your context menu
               // yourContextMenu.Show(sender as Control, e.Location);
            }
        }

     

        public void LoadViewData(ref Enterprise.Controls.InheritedControls.XPDataView dataView, string strSQL)
        {
            if (strSQL.Contains(DateColumn == null ? "TransactionDate" : DateColumn))
            {
                buildDateRange();
                //  this.ribbonPageGroupPeriodCovered.Visible = true;
            }
            if (strSQL.Contains(BranchIdColumn == null ? "HostBranchId" : BranchIdColumn))
            {
                buildWhereClause();
                //   this.ribbonPageGroupBranchSelection.Visible = Enterprise.Controls.Globals.LoggedPersonnel.UserAccountIsRoaming;
            }
            // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(dataView) + " FROM StockReceiptDetailView ";
            if (!string.IsNullOrEmpty(strWhere))
                strSQL += " WHERE " + strWhere;

            dataView.LoadData(new Session().ExecuteQuery(strSQL));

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
        protected virtual void  layoutControl_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
           PopupMenuShowing(sender, e);
        }

        static DXSubMenuItem subMenuSaveToBranches = new DXSubMenuItem("Save Layout");
        static DXSubMenuItem subMenuRestoreFromBranches = new DXSubMenuItem("Restore Layout");
        private void PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {

            subMenuSaveToBranches = new DXSubMenuItem("Save Layout");
            subMenuRestoreFromBranches = new DXSubMenuItem("Restore Layout");
            DXMenuItem menuItemFontsLarger;
            //DXMenuItem menuItemFontsSmaller;
            //DXMenuItem menuItemSetControlFont;
            //DXMenuItem menuItemSetCaptionFont;
            //DXMenuItem menuItemResetAppearanceLayout;
            //DXMenuItem menuItemChangeControlBackColor;
            //DXMenuItem menuItemChangeCaptionBackColor;
            //DXMenuItem menuItemResetLayoutBackColor;
            //DXMenuItem menuItemToggleItem;
            //DXMenuItem menuItemToggleResize;

            bool isFound = false;
            foreach (DXMenuItem item in e.Menu.Items)
            {
                if (item.Caption.Contains("Larger"))
                {
                    isFound = true;
                }
            }
 
            if (!isFound)
            {
                menuItemFontsLarger = new DXMenuItem("Set Caption Fonts Larger", makeCaptionBiggerToolStripMenuItem_Click) { BeginGroup = true };
                e.Menu.Items.Add(menuItemFontsLarger);

                e.Menu.Items.Add(new DXMenuItem("Set Caption Fonts Smaller", makeCaptionSmallerToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Set Caption Font", changeCaptionFontToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Set Control Font", changeControlFontToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Reset Appearance Layout", ResetAppearance));
                e.Menu.Items.Add(new DXMenuItem("Reset Layout", ResetLayout));
                //e.Menu.Items.Add(new DXMenuItem("Set Edit Font", changeEditFontToolStripMenuItem_Click));
                if (Globals.LoggedPersonnel != null)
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

                           // e.Menu.Items.Add(new DXMenuItem("Save Layout [Common]", SaveLayoutToCommon));
                        }
                    }


                e.Menu.Items.Add(new DXMenuItem("Change Control Back Color", ChangeControlBackColor));
                e.Menu.Items.Add(new DXMenuItem("Change Caption Back Color", ChangeCaptionBackColor));

                e.Menu.Items.Add(new DXMenuItem("Reset Control Back Color", ResetLayoutBackColor));
                if (CurrentLayoutControlItem != null)
                {
                    e.Menu.Items.Add(new DXMenuItem("Toggle Item", ToggleItem_Click));
                }

                DXMenuItem dxResizing = new DXMenuItem("Toggle Resize Mode", ToggleResize_Click);
                if (bIsResizing)
                    dxResizing.Appearance.Font = new System.Drawing.Font(dxResizing.Appearance.Font, System.Drawing.FontStyle.Underline);

                e.Menu.Items.Add(dxResizing);
            }
            else
            {

            }
        }

        private void ResetLayout(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ToggleResize_Click(object sender, EventArgs e)
        {
            if (this.IsInCustomization)
                this.bIsResizing = !this.bIsResizing;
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

        private void SaveLayoutToCommon(object sender, EventArgs e)
        {
            SaveLayoutToCommon(sender as Control);
        }

        private void RestoreCommonLayout(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
            {

            }
            // this.RestoreLayoutFromCommon();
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

        public virtual void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            //FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            foreach (var childControl in this.Controls)
            {
                if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
                {
                    if (childControl is LayoutControl)
                    {
                        if (childControl != null)
                        {
                            var layout = childControl as LayoutControl;                          
                            layout.SaveLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                            layout.SaveAppearanceLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name + layout.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                            foreach (var item in layoutControl.Items)
                            {
                                if (item.GetType() == typeof(LayoutControlGroup))
                                {
                                    LayoutControlGroup itmm = (LayoutControlGroup)item;

                                    if (itmm.Name != string.Empty)
                                    {
                                        foreach (var itm in itmm.Items)
                                        {
                                            if (itm.GetType() == typeof(LayoutControlItem))
                                            {
                                                LayoutControlItem itx = (LayoutControlItem)itm;
                                                if (itx != null)
                                                {
                                                    if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                                    {
                                                        var layout1 = itx.Control as LayoutControl;
                                                        layout1.SaveLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                                                        layout1.SaveAppearanceLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                                                    }
                                                    else if (itx.Control is McControl)
                                                    {                                                        
                                                        ((McControl)itx.Control).SaveLayout(name: name + this.Name, isSaveToCommon: IsSaveToCommon);

                                                    }

                                                }
                                            }


                                        }
                                    }
                                }

                            }


                        }
                    }
                    //if (childControl is McLayoutControl)
                    //{
                    //    if (childControl != null)
                    //    {
                    //        var layout = childControl as McLayoutControl;
                    //        layout.SaveLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                    //        layout.SaveAppearanceLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                    //        //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name + layout.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                    //    }
                    //}

                    else if (childControl is McControl)
                    {
                        ((McControl)childControl).SaveLayout(name + this.Name, isSaveToCommon: IsSaveToCommon);

                    }
                    //else
                    //    SaveLayout(name, IsSaveToCommon:IsSaveToCommon ;
                }
            }
        }

        public void SaveLayoutToCommon(Control control, string settingsFolder = null)
        {
            //FormHelper.SaveChildControlSettings(this);
            //  RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            bool IsSaveToCommon = true;
            if (ParentFormName != null)
            {
                foreach (var childControl in control.Controls)
                {
                    if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
                    {
                        if (childControl is LayoutControl)
                        {
                            if (childControl != null)
                            {
                                var layout = childControl as LayoutControl;
                                layout.SaveLayoutToXML(ParentFormName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                                McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(ParentFormName + this.Name + layout.Name, layout, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
                            }
                        }

                        else if (childControl is McControl)
                        {
                            ((McControl)childControl).SaveLayout(ParentFormName + this.Name, isSaveToCommon: IsSaveToCommon);

                        }

                        else
                            SaveLayoutToCommon((Control)childControl, settingsFolder: settingsFolder);
                    }
                }

                RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            }
        }
        public void ClearEditItems()
        {
            RegistryTools.ClearChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            //foreach (var layoutControl in this.Controls)
            //        {
            //            if (layoutControl is LayoutControl)
            //                if (layoutControl != null)
            //                {
            //                    var layout = layoutControl as LayoutControl;
            //                                     }
            //        }

        }




        //public void SaveLayout(string name, Control control)
        //{
        //    if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
        //    {
        //        //FormHelper.SaveChildControlSettings(this);
        //        RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

        //        foreach (var child in control.Controls)
        //        {
        //            if (child is LayoutControl)
        //            {
        //                if (child != null)
        //                {
        //                    var layout = child as LayoutControl;
        //                    layout.SaveLayoutToXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //                    McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //                }
        //            }
        //           else if (child is McControl)
        //            {
        //                ((McControl)child).SaveLayout(ParentFormName + this.Name, isSaveToCommon: IsSaveToCommon);

        //            }
        //            else
        //                SaveLayout(name, child as Control);
        //        }
        //    }
        //}

        public virtual void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            //FormHelper.RestoreChildControlSettings(this);
            // RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            ParentFormName = name;

            foreach (var childControl in this.Controls)
            {
                if (childControl is LayoutControl)
                {
                    if (childControl != null)
                    {
                        var layout = childControl as LayoutControl;                      
                        layout.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                        layout.RestoreAppearanceLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                        foreach (var item in layoutControl.Items)
                        {
                            if (item.GetType() == typeof(LayoutControlGroup))
                            {
                                LayoutControlGroup itmm = (LayoutControlGroup)item;

                                if (itmm.Name != string.Empty)
                                {
                                    foreach (var itm in itmm.Items)
                                    {
                                        if (itm.GetType() == typeof(LayoutControlItem))
                                        {
                                            LayoutControlItem itx = (LayoutControlItem)itm;
                                            if (itx != null)
                                            {
                                                if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                                {
                                                    var layout1 = itx.Control as LayoutControl;
                                                    layout1.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                                                    layout1.RestoreAppearanceLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                                                }
                                                else if (itx.Control is McControl)
                                                {
                                                    McControl ctrl = ((McControl)itx.Control);
                                                    ctrl.RestoreLayout(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
                                                    ctrl.RestoreSplitContainerLayoutFromXML(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
                                                }

                                            }
                                        }


                                    }
                                }
                            }

                        }
                    }
                }
                if (childControl is McControl)
                {
                    var userControl = childControl as McControl;
                    userControl.RestoreLayout(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);
                    userControl.RestoreSplitContainerLayoutFromXML(name + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);

                }

            }
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            oldSize = this.Size;
        }

        public void RestoreLayoutFromCommon(Control control, string settingsFolder = null)
        {
            if (ParentFormName != null)
            {
                bool IsRestoreFromCommon = true;

                foreach (var childControl in control.Controls)
                {
                    if (childControl is LayoutControl)
                    {
                        if (childControl != null)
                        {
                            var layout = childControl as LayoutControl;
                            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(ParentFormName + this.Name, layout, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                            layout.RestoreLayoutFromXML(ParentFormName + this.Name, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                        }
                        if (childControl is McControl)
                        {
                            var userControl = childControl as McControl;
                            userControl.RestoreLayout(ParentFormName + this.Name, IsRestoreFromCommon: IsRestoreFromCommon);

                        }
                    }

                }

                RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            }

            oldSize = this.Size;
        }

        //public void RestoreLayout(string name, Control control)
        //{
        //    //FormHelper.RestoreChildControlSettings(this);
        //    // RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

        //    foreach (var layoutControl in control.Controls)
        //    {
        //        if (layoutControl is LayoutControl)
        //            if (layoutControl != null)
        //            {
        //                var layout = layoutControl as LayoutControl;
        //                layout.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //                McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //            }

        //    }
        //}
        //public void RestoreLayoutFromCommon(string name, Control control)
        //{
        //    //FormHelper.RestoreChildControlSettings(this);
        //    // RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

        //    foreach (var layoutControl in control.Controls)
        //    {
        //        if (layoutControl is LayoutControl)
        //            if (layoutControl != null)
        //            {
        //                var layout = layoutControl as LayoutControl;
        //                layout.RestoreLayoutFromXML(name + this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: true);
        //                McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + this.Name, layout, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: true);
        //            }

        //    }
        //}

        public void ResetAppearance(object sender, EventArgs e)
        {
            foreach (var ctrl in this.Controls)
            {
                if (ctrl != null)
                {
                    if (ctrl is LayoutControl)
                        if (this.ParentFormName != null)
                            ((LayoutControl)ctrl).RestoreAppearanceLayoutFromXML(this.ParentFormName + this.Name + ((Control)ctrl).Name, IsResetDefaults: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
        }

        public LayoutControlItem CurrentLayoutControlItem;
        private void layoutControl_MouseDown(object sender, MouseEventArgs e)
        {
           // base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left && IsInCustomization)
            {
               // bIsResizing = true;
                Cursor = Cursors.SizeAll;
                oldPoint = e.Location;
                oldSize = Size;
            }

            /*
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
  
        */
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

        private void McControl_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                this.layoutControl.SetLayoutControlDefaultOptions();
                if (this.ParentForm != null)
                {
                    this.ParentFormName = this.ParentForm.Name;
                    SetParentName(this, this.ParentFormName + this.Name);
                }
            }
        }

        public void SetParentName(Control control, string parentName)
        {
            foreach (var contrl in control.Controls)
            {
                if (contrl is McLayoutControl)
                {
                    McLayoutControl layoutControl = contrl as McLayoutControl;
                    layoutControl.ParentFormName = parentName;
                    SetParentName((Control)contrl, parentName + layoutControl.Name);
                    foreach (var ctrl in layoutControl.Items)
                    {
                        if (ctrl is DevExpress.XtraLayout.LayoutControlItem)
                        {
                            LayoutControlItem itx = (LayoutControlItem)ctrl;
                            if (itx != null)
                            {
                                if (itx.Control is McLayoutControl)
                                {
                                    McLayoutControl thisControl = (McLayoutControl)itx.Control;
                                    thisControl.ParentFormName = parentName;
                                    SetParentName((Control)itx.Control, parentName + thisControl.Name);
                                }



                                if (itx.Control is McControl)
                                {
                                    McControl mcControl = itx.Control as McControl;
                                    mcControl.ParentFormName = parentName;
                                    SetParentName((Control)itx.Control, parentName + mcControl.Name);
                                }
                            }
                        }

                        //if (ctrl is DevExpress.XtraLayout.LayoutControl)
                        //{
                        //    DevExpress.XtraLayout.LayoutControl layoutContrl = ctrl as DevExpress.XtraLayout.LayoutControl;
                        //    foreach (var ctl in layoutContrl.Items)
                        //    {
                        //        if (ctl is DevExpress.XtraLayout.LayoutControlItem)
                        //        {
                        //            DevExpress.XtraLayout.LayoutControlItem item = ctl as DevExpress.XtraLayout.LayoutControlItem;
                        //            item.AppearanceItemCaption.Font = fontDlg.Font;
                        //            item.AppearanceItemCaption.ForeColor = fontDlg.Color;
                        //            item.AppearanceItemCaption.Options.UseForeColor = true;

                        //        }
                        //    }
                        //}
                    }
                }
              
            }
        }

        private DateTime date1;
        private DateTime date2;
        public void buildWhereClause(string whereClause = null)
        {
            strWhere = whereClause;

            if (string.IsNullOrEmpty(strWhere))
            {
                //if (this.iBranchSelection.EditValue != null)
                //    strWhere = " " + (BranchIdColumn == null ? "HostBranchId" : BranchIdColumn) + " IN (" + this.iBranchSelection.EditValue.ToString() + ")";
                //else
                    strWhere = " " + (BranchIdColumn == null ? "HostBranchId" : BranchIdColumn) + "=" + Enterprise.Controls.Globals.DefaultBranch.BranchId.ToString();
            }

            if (!string.IsNullOrEmpty(strAND))
                strWhere += (string.IsNullOrEmpty(strWhere) ? "" : " AND ") + strAND;

            if (!string.IsNullOrEmpty(strRange))
                strWhere += (string.IsNullOrEmpty(strWhere) ? "" : " AND ") + strRange;
        }
        public void buildDateRange()
        {
            string dat1 = "";
            string dat2 = "";
            string AM = " 12:00:00 AM";
            string PM = " 11:59:59 PM";
           // if (biStartingDate.Enabled)
                if (StartDate!=DateTime.MinValue)
                {
                    DateTime date = Convert.ToDateTime(StartDate);
                    var month = date.Month;
                    var year = date.Year;
                    var day = date.Day;
                    dat1 = month.ToString() + "/" + day.ToString() + "/" + year.ToString();

                    //biStartingDate.EditValue = MoreFunctions.ConvertDateTime(dat1);

                }
           // if (biEndingDate.Enabled)
                if (EndDate != DateTime.MinValue)
                {
                    DateTime date = Convert.ToDateTime(EndDate);
                    var month = date.Month;
                    var year = date.Year;
                    var day = date.Day;
                    dat2 = month.ToString() + "/" + day.ToString() + "/" + year.ToString();
                    //biEndingDate.EditValue = MoreFunctions.ConvertDateTime(dat2);
                }

            if (DateColumn == null)
                DateColumn = "TransactionDate";

            if (dat1 != "" && dat2 != "")
            {
                if (date1 <= date2)
                    strRange = " " + DateColumn + " BETWEEN '" + dat1 + AM + "' AND '" + dat2 + PM + "'";
                else
                    strRange = "";
            }
            else if (dat1 != "" && dat2 == "")
                strRange = " " + DateColumn + " >= '" + dat1 + AM + "' ";
            else if (dat1 == "" && dat2 != "")
                strRange = " " + DateColumn + " <= '" + dat2 + PM + "' ";
            else
                strRange = "";

     //       if (biStartingDate.EditValue != null && biEndingDate.EditValue != null)
     //           this.SubHeading3 = McREAD.Utilities.MoreFunctions.DateAsPeriodCovered(Convert.ToDateTime(biStartingDate.EditValue), Convert.ToDateTime(biEndingDate.EditValue));

        }

        private void layoutControl_ShowCustomization(object sender, EventArgs e)
        {
           IsInCustomization = true;
        }

        private void layoutControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (IsInCustomization)
                    bIsResizing = false;
            }
        }

        private void layoutControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (bIsResizing)
            {
                Height = oldSize.Height + (e.Location.Y - oldPoint.Y);
                Width = oldSize.Width + (e.Location.X - oldPoint.X);
            }
        }

        #region "handle Drag and Drop"

        public bool DesignModeActive { get; set; }
        public bool IsSelected { get; set; }

        private Point dragStart;
        private bool dragging = false;
        private bool resizing = false;
        private Rectangle resizeHandle;
        private const int HANDLE_SIZE = 8;

        private Control highlightedContainer = null; // to track drop target
        private Timer animationTimer;
        private int borderOffset = 0;

      
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!DesignModeActive) return;

            this.Focus();
            SelectionManager.Select(this);

            if (resizeHandle.Contains(e.Location))
            {
                resizing = true;
            }
            else
            {
                dragging = true;
                dragStart = e.Location;
                animationTimer.Start();
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!DesignModeActive) return;

            if (resizing)
            {
                this.Width = Math.Max(20, e.X);
                this.Height = Math.Max(20, e.Y);
                this.Invalidate();
            }
            else if (dragging)
            {
                this.Left += e.X - dragStart.X;
                this.Top += e.Y - dragStart.Y;

                // highlight possible container under mouse
                var form = this.FindForm();
                if (form != null)
                {
                    Control dest = form.GetChildAtPoint(form.PointToClient(MousePosition));
                    if (dest != null && dest != this && dest != this.Parent)
                    {
                        if (highlightedContainer != dest)
                        {
                            if (highlightedContainer != null) highlightedContainer.Invalidate();
                            highlightedContainer = dest;
                            highlightedContainer.Invalidate();
                        }
                    }
                }
            }
            else
            {
                this.Cursor = resizeHandle.Contains(e.Location) ? Cursors.SizeNWSE : Cursors.Default;
            }

            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (!DesignModeActive) return;

            dragging = false;
            resizing = false;
            animationTimer.Stop();
            borderOffset = 0;

            if (highlightedContainer != null)
            {
                // swap parent
                this.Parent.Controls.Remove(this);
                highlightedContainer.Controls.Add(this);
                this.Location = highlightedContainer.PointToClient(MousePosition);
                highlightedContainer.Invalidate();
                highlightedContainer = null;
            }

            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (DesignModeActive && IsSelected)
            {
                using (Pen pen = new Pen(Color.Cyan, 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    e.Graphics.DrawRectangle(pen, borderOffset, borderOffset,
                                             this.Width - 1 - (borderOffset * 2),
                                             this.Height - 1 - (borderOffset * 2));
                }

                resizeHandle = new Rectangle(this.Width - HANDLE_SIZE, this.Height - HANDLE_SIZE, HANDLE_SIZE, HANDLE_SIZE);
                e.Graphics.FillRectangle(Brushes.Cyan, resizeHandle);
            }

            if (highlightedContainer != null)
            {
                using (Pen pen = new Pen(Color.OrangeRed, 3))
                {
                    var r = highlightedContainer.ClientRectangle;
                    r.Width -= 1; r.Height -= 1;
                    highlightedContainer.CreateGraphics().DrawRectangle(pen, r);
                }
            }
        }


        #endregion "handle Drag and Drop"



    }

    
    public static class SelectionManager
    {
        public static McControl ActiveControl { get; private set; }

        public static void Select(McControl ctrl)
        {
            if (ActiveControl != null && ActiveControl != ctrl)
            {
                ActiveControl.IsSelected = false;
                ActiveControl.Invalidate();
            }

            ActiveControl = ctrl;
            ctrl.IsSelected = true;
            ctrl.Invalidate();
        }
    }



}
