using DevExpress.Utils.Menu;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraVerticalGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Enterprise.Controls.DerivedClasses
{
    [ToolboxItem(true)]
    [Designer(typeof(ControlDesigner))]
    public class McVGridControl : DevExpress.XtraVerticalGrid.VGridControl
    {
        public McVGridControl() : base()
        { 
        
        }

        public string ParentFormName
        {
            get;
            set;
        }


        public string XML_LayoutPath
        {
            get;
            set;

        }
      
        VGridHitInfo gHitInfo;

        public void SaveLayout(bool IsSaveToCommon = false, string name = null, string folderPath = "")
        {
            this.SaveLayoutToXML(name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
           
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon, FolderPath: folderPath);
            //McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        public void SaveLayout(string parentName, string settingsFolder = null, bool IsSaveToCommon = false, string RootFolder = "", string FilePath = "")
        {
           // this.SaveLayoutToXML(parentname, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
         //   McREAD.Utilities.CFunctions.SaveLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
          //  McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
          //  McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public string SaveLayoutToXML(string name, string HomeFolder = "", bool IsSaveToCommon = false, string FolderPath = "")
        {

            DevExpress.Utils.OptionsLayoutBase options = new DevExpress.Utils.OptionsLayoutBase();

            //options.StoreAppearance = true;
            //options.StoreVisualOptions = true;
            //options.StoreAllOptions = true;
            //options.StoreFormatRules = true;
            //options.Columns.StoreAllOptions = true;
            //options.Columns.StoreAppearance = true;
            //options.Columns.StoreLayout = true;

            string savePath = "";

            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\vgrid\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\vgrid\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\vgrid\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\vgrid\\";
            }
            if (FolderPath != string.Empty)
                targetDir = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\vgrid\\";

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            savePath = targetDir + name.ToString() + this.Name.ToString() + ".xml";
            this.SaveLayoutToXml(savePath, options);

            return savePath;
        }


        public bool RestoreLayoutFromXML(string name, string viewName = null, string HomeFolder = "", bool isResetDefaults = false, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {
            try
            {
                DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
                options.StoreAppearance = true;
                options.StoreVisualOptions = true;
                options.StoreAllOptions = true;
                options.StoreFormatRules = true;
                options.Columns.StoreAllOptions = false;
                options.Columns.StoreAppearance = true;
                options.Columns.StoreLayout = true;

                bool retValue = true;
                string filepath1 = "";
                string filepath2 = "";
                string fileName1 = name.Contains(this.Name) ? name : name + this.Name;
                string fileName2 = name.ToString() + this.Name.ToString();
                //  ParentFormName = name;
                if (viewName == null)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                    if (RootFolder != string.Empty && FilePath == string.Empty)
                    {
                        //filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                        filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                    }
                    if (RootFolder == string.Empty && FilePath != string.Empty)
                        filepath2 = FilePath;
                }
                else
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    if (RootFolder != string.Empty && FilePath == string.Empty)
                    {
                        // filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml"; ;
                        filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml"; ;
                    }
                    if (RootFolder == string.Empty && FilePath != string.Empty)
                        filepath2 = FilePath;
                }

                string newFile1 = filepath1.Replace(fileName2, fileName1);
                string newFile2 = filepath2.Replace(fileName2, fileName1);

                bool isF1 = File.Exists(filepath1);
                bool isF2 = File.Exists(filepath2);

                bool isF01 = File.Exists(newFile1);
                bool isF02 = File.Exists(newFile2);

                if ((isF2 || isF02) && !IsRestoreFromCommon)
                {
                    try
                    {
                        this.XML_LayoutPath = isF02 ? newFile2 : filepath2;

                        if (isResetDefaults)
                        {
                            File.Delete(this.XML_LayoutPath);
                            this.Appearance.Reset();
                        }
                        else
                            this.RestoreLayoutFromXml(this.XML_LayoutPath, options);

                        if (isF2)
                        {
                            FileInfo f1 = new FileInfo(filepath2);
                            filepath2 = filepath2.Replace(fileName2, fileName1);
                            FileInfo f2 = new FileInfo(filepath2);
                            if (!f2.Exists)
                            {
                                f1.CopyTo(filepath2);
                                f1.Delete();
                            }
                        }
                    }
                    catch (Exception err)
                    {

                    }

                }
                else
                {
                    if ((isF1 || isF01))
                    {
                        this.XML_LayoutPath = isF01 ? newFile1 : filepath1;

                        if (isResetDefaults)
                        {
                            File.Delete(this.XML_LayoutPath);
                            this.Appearance.Reset();
                        }
                        else
                            this.RestoreLayoutFromXml(this.XML_LayoutPath, options);

                        if (isF1)
                        {
                            FileInfo f1 = new FileInfo(filepath1);
                            filepath1 = filepath1.Replace(fileName2, fileName1);

                            f1.CopyTo(filepath1);
                            f1.Delete();

                        }

                    }
                    else
                        retValue = false;
                }

                object Printable = null;

                //foreach (GridColumn column in this.Columns)
                //{
                //    string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + fileName1 + "\\" + column.Name;
                //    Printable = null;
                //    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
                //    if (Printable != null)
                //    {
                //        if (!Convert.ToBoolean(Printable))
                //            column.OptionsColumn.Printable = DefaultBoolean.False;
                //        else
                //            column.OptionsColumn.Printable = DefaultBoolean.Default;
                //    }
                //    else
                //        column.OptionsColumn.Printable = DefaultBoolean.Default;
                //}
                return retValue;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
            return false;
        }
    }



}
