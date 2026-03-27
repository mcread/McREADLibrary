using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraPrinting;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using DevExpress.XtraGrid.Columns;
using System.Windows.Forms;
using Enterprise.Controls.Forms.Helpers;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Enterprise.Controls.Helpers;

using Enterprise.Controls.Interfaces;
using System.IO;
using McREAD.Utilities;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.Xpo;
using Stream = System.IO.Stream;
using DevExpress.Data;
using DevExpress.Data.Utils;
using System.Collections;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.X509.Qualified;
using DevExpress.Utils.Gesture;
using Microsoft.Win32;
using Microsoft.Office.Interop.Excel;
using System.Reflection;
using Application = System.Windows.Forms.Application;
using DevExpress.CodeParser;
using DevExpress.Utils.Drawing;


namespace Enterprise.Controls.DerivedClasses
{

    public class McGridView : DevExpress.XtraGrid.Views.Grid.GridView, IGridView
    {

        public Session session
        {
            get;
            set;
        }

        string reportName;

        public string ParentFormName
        {
            get;
            set;
        }

        private Stream stream
        {
            get;
            set;
        }

        public string ReportName
        {
            get { return reportName; }
            set
            {
                reportName = value;
            }
        }

        public bool IsLayoutChanged
        {
            get;
            set;
        }

        public string ViewTitle
        { get; set; }

        public string ViewSubTitle
        {
            get; set;
        }

        public bool IsLandscape
        {
            get;
            set;
        }

        public string SourceViewName
        {
            get;
            set;
        }

        public string XMLGridLayoutPath
        {
            get;
            set;

        }

        public McGridView() : this(null)
        {
            this.InitializeComponent();           

        }
        public McGridView(DevExpress.XtraGrid.GridControl grid) : base(grid)
        {
            // put your initialization code here
            this.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            //myGridView1.ColumnPanelRowHeight = 40;
            this.OptionsView.ColumnAutoWidth = false;

        }
        protected override string ViewName { get { return "McGridView"; } }


        //public override void PopulateColumns()
        //{
        //    if (base.GridControl != null && !base.GridControl.IsLoaded && IsDesignMode)
        //    {
        //        return;
        //    }

        //    BeginUpdate();
        //    try
        //    {
        //        Columns.Clear();
        //        if (base.DataController.IsReady)
        //        {
        //            try
        //            {
        //                lockUnboundColumnChanged++;

        //                var type = DataSource.GetType().GetProperty("Item").PropertyType;
        //                var en = DataSource as IList;
        //                var props = en.GetType().GetProperties();
        //                foreach (var prop in props)
        //                {
        //                    var col = new McGridColumn();
        //                    col.Name = prop.Name;
        //                    col.FieldName = prop.Name;


        //                    Columns.Add(col);
        //                }
        //                //for (int i = 0; i < base.DataController.Columns.Count; i++)
        //                //{
        //                //    int columnIndex = i;
        //                //    GridColumn gridColumn = PopulateColumn(base.DataController.Columns[i], i, ref columnIndex);
        //                //    if (gridColumn != null)
        //                //    {
        //                //        OnColumnPopulate(gridColumn, columnIndex);
        //                //    }
        //                //}
        //            }
        //            finally
        //            {
        //                lockUnboundColumnChanged--;
        //            }

        //            RefreshVisibleColumnsList();
        //            if (FocusedColumn == null && VisibleColumns.Count > 0)
        //            {
        //                FocusedColumn = GetNearestCanFocusedColumn(GetVisibleColumn(0), 0);
        //            }
        //        }

        //        OnPopulateColumns();
        //    }
        //    finally
        //    {
        //        EndUpdate();
        //    }
        //}

        //protected virtual GridColumn PopulateColumn(DataColumnInfo columnInfo, int columnHandle, ref int columnIndex)
        //{
        //    if (!columnInfo.Visible)
        //    {
        //        return null;
        //    }

        //    AnnotationAttributes.ColumnOptions columnOptions = AnnotationAttributes.GetColumnOptions(columnInfo.PropertyDescriptor, columnIndex, columnInfo.ReadOnly);
        //    if (!columnOptions.AutoGenerateField)
        //    {
        //        return null;
        //    }

        //    GridColumn gridColumn = Columns.AddField(columnInfo.Name);
        //    gridColumn.SetColumnAnnotationAttributes(columnOptions.Attributes);
        //    columnIndex = columnOptions.ColumnIndex;
        //    if (columnOptions.ReadOnly)
        //    {
        //        gridColumn.OptionsColumn.ReadOnly = true;
        //    }

        //    if (!columnOptions.AllowEdit)
        //    {
        //        gridColumn.OptionsColumn.AllowEdit = false;
        //    }

        //    if (!columnOptions.AllowFilter)
        //    {
        //        gridColumn.OptionsFilter.AllowFilter = false;
        //    }

        //    gridColumn.ColumnHandle = columnHandle;
        //    return gridColumn;
        //}

        //protected internal virtual void SetColumnAnnotationAttributes(AnnotationAttributes annotationAttributes)
        //{
        //    columnAnnotationAttributes = annotationAttributes;
        //}

        //private AnnotationAttributes columnAnnotationAttributes;

        //public void PopulateColumns(XPDataView xpDataView)
        //{
        //    this.Columns.Clear();

        //    foreach (DataViewProperty prop in xpDataView.Properties)
        //    {
        //        McGridColumn mcGridColumn = new McGridColumn();
        //        mcGridColumn.AccessRoleIds = null;
        //        //mcGridColumn.Caption = "UoM Unit Price (w/o VAT)";
        //        mcGridColumn.FieldName = prop.Name;
        //        mcGridColumn.Name = "col" + prop.Name;
        //        mcGridColumn.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
        //        mcGridColumn.ColumnWidthRate = new decimal(new int[] { 0, 0, 0, 0 });

        //        if (prop.ValueType == typeof(decimal))
        //        {
        //            mcGridColumn.DisplayFormat.FormatString = "{0:n2}";
        //            mcGridColumn.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
        //            mcGridColumn.Width = 50;
        //        }

        //        if (prop.ValueType == typeof(string))
        //        {
        //            mcGridColumn.Width = 100;

        //        }

        //        if (prop.ValueType != typeof(bool))
        //        {
        //            mcGridColumn.ColumnEdit = CreateRepositoryItemCheckEdit();
        //        }


        //        this.Columns.Add(mcGridColumn);

        //    }


        //}

        int repoCheckEditCounter = 0;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit CreateRepositoryItemCheckEdit()
        {
            repoCheckEditCounter++;
            var chkEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            chkEdit.Name = "repositoryCheckEdit" + repoCheckEditCounter.ToString();
            chkEdit.AutoHeight = false;

            return chkEdit;
        }

        protected override DevExpress.XtraGrid.Columns.GridColumnCollection CreateColumnCollection()
        {

            return new McGridColumnCollection(this);

        }


        public int GridViewVisibleWidth
        {
            get;
            set;
        }
        public int GetGridViewVisibleWidth() // Enterprise.Controls.InheritedControls.GridView grid)
        {
            //IEnumerable<Enterprise.Controls.InheritedControls.GridColumn> columns = grid.Columns;// erprise.Controls.InheritedControls.GridView>().SelectMany(view => view.Columns.OfType<Enterprise.Controls.InheritedControls.GridColumn>());
            int gridWidth = 0;
            foreach (McGridColumn gridColumn in this.Columns)
            {
                if (gridColumn.Visible)
                    gridWidth += gridColumn.Width;
            }

            foreach (McGridColumn gridColumn in this.Columns)
            {
                var rate = (decimal)gridColumn.Width / (decimal)gridWidth;
                if (gridColumn.Visible)
                    gridColumn.ColumnWidthRate = rate;
            }
            this.GridViewVisibleWidth = gridWidth;
            return gridWidth;
        }


        #region IGridView

        public bool IsReportLandscape()
        {
            return this.IsLandscape;
        }

        public void FontGrow()
        {
            this.GridFontGrowOrShrink();
        }
        public void FontShrink()
        {
            this.GridFontGrowOrShrink(false);
        }

        public void SetGridHeaderFont()
        {
            this.SetHeaderFont();
        }

        public void SetColumnPrintHeaderFont()
        {
            this.SetPrintHeaderFont();
        }

        public void SetGridFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetFont(fontDlg.Font);
        }

        public void SetHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowColor = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetFont(fontDlg.Font);
            this.GridHeaderSetFontColor(fontDlg.Color);
        }
        public void SetPrintHeaderFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.GridHeaderSetPrintFont(fontDlg.Font);
            this.GridHeaderSetPrintFontColor(fontDlg.Color);
        }
        public void SetPrintFont()
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.AppearancePrint.Row.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            this.GridSetPrintFont(fontDlg.Font);
            this.GridSetPrintFontColor(fontDlg.Color);

        }
        public void FontGrow(GridHitInfo hitInfo)
        {
            this.GridFontGrowOrShrink(hitInfo);
        }
        public void FontShrink(GridHitInfo hitInfo)
        {
            this.GridFontGrowOrShrink(hitInfo, false);
        }

        public void ChangeGridFont(GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = this.Appearance.Row.Font;

            if (hitInfo.InColumnPanel)
                fontDlg.Font = this.Appearance.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = this.Appearance.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = this.AppearancePrint.GroupRow.Font;

            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.ShowColor = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowDialog();
            ///this.GridSetFont(fontDlg.Font);
            this.GridSetFont(hitInfo, fontDlg.Font);
            this.GridSetFontColor(hitInfo, fontDlg.Color);

            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);
        }


        public void ChangePrintFont(GridHitInfo hitInfo)
        {
            FontDialog fontDlg = new FontDialog();
            if (hitInfo.InColumnPanel)
                fontDlg.Font = this.AppearancePrint.HeaderPanel.Font;
            if (hitInfo.InRow || hitInfo.InRowCell)
            {
                fontDlg.Font = this.AppearancePrint.Row.Font;
            }
            if (hitInfo.InGroupRow)
                fontDlg.Font = this.AppearancePrint.GroupRow.Font;

            //if (hitInfo.InGroupPanel)
            //    fontDlg.Font = this.AppearancePrint.GroupPanel.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            fontDlg.ShowColor = true;
            fontDlg.ShowDialog();
            this.GridSetFont(hitInfo, fontDlg.Font, false);
            this.GridSetFontColor(hitInfo, fontDlg.Color, false);

            //this.GridSetPrintFont(fontDlg.Font);
            //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        }
        private void resetGridView(object sender, EventArgs e)
        {
            this.ResetGridView();
        }

        public void SaveOriginalLayout()
        {
            if (stream == null)
            {
                stream = new System.IO.MemoryStream();
                this.SaveLayoutToStream(stream);
                stream.Seek(0, System.IO.SeekOrigin.Begin);
            }
        }

        public string SaveLayout(bool IsSaveToCommon = false, string name = null, string viewName = null, string folderPath = "")
        {
            string retValue = "";
            retValue = McREAD.Utilities.CFunctions.SaveLayoutToXML(name != null ? name : this.Name, this, viewName: viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon, FolderPath: folderPath);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McGridView grd = this;
            grd.SaveOtherAttributes(name != null ? name : this.Name, "IsVariableDisplayFormat");
            return retValue;
        }
        public void SaveLayout(string parentName, string settingsFolder = null, bool IsSaveToCommon = false, string RootFolder = "", string FilePath = "")
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name:parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name:parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name:parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McGridView grd = this;
            grd.SaveOtherAttributes(name: parentName + this.Name, "IsVariableDisplayFormat");
        }


        //public void RestoreLayout(bool IsRestoreFromCommon = false, string name = null, string viewName = null)
        //{
        //    if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
        //    {
        //        ParentFormName = name;

        //        // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name!=null? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //        this.RestoreLayoutFromXML(name != null ? name : this.Name, viewName: viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //        McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //        McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name != null ? name : this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //    }
        //}

        public bool RestoreLayout(string parentName, string viewName= null, string settingsFolder = null, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {

            bool retValue = false;
            if (!Enterprise.Controls.Globals.IsDoNotLoadLayout)
            {
                ParentFormName = parentName;
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentName + this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                retValue =  this.RestoreLayoutFromXML(name:parentName + this.Name, viewName: viewName, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon, RootFolder: RootFolder);
                McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(name:parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name:parentName + this.Name, this, HomeFolder: settingsFolder != null ? settingsFolder : Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                McGridView grd = this;
                grd.LoadOtherAttributes(parentName + this.Name, "IsVariableDisplayFormat");
            }

            return retValue;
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
                options.Columns.StoreAllOptions = true;
                options.Columns.StoreAppearance = true;
                options.Columns.StoreLayout = true;
                if (HomeFolder == null)
                    HomeFolder = "";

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
                    options.LayoutVersion = viewName;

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
                        this.XMLGridLayoutPath = isF02 ? newFile2 : filepath2;

                        if (isResetDefaults)
                        {
                            File.Delete(this.XMLGridLayoutPath);
                            this.Appearance.Reset();
                        }
                        else
                            this.RestoreLayoutFromXml(this.XMLGridLayoutPath, options);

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
                        Globals.LogError(err);
                        MessageBox.Show(err.Message);
                    }

                }
                else
                {
                    if ((isF1 || isF01))
                    {
                        this.XMLGridLayoutPath = isF01 ? newFile1 : filepath1;

                        if (isResetDefaults)
                        {
                            File.Delete(this.XMLGridLayoutPath);
                            this.Appearance.Reset();
                        }
                        else
                            this.RestoreLayoutFromXml(this.XMLGridLayoutPath, options);

                        if (isF1)
                        {
                            FileInfo f1 = new FileInfo(filepath1);
                            filepath1 = filepath1.Replace(fileName2, fileName1);
                            if (!f1.Exists)
                            {
                                f1.CopyTo(filepath1);
                                f1.Delete();
                            }

                        }

                    }
                    else
                        retValue = false;
                }

                object Printable = null;
                object IsVariableDisplayFormat = null;

                foreach (var col in this.Columns)
                {
                    McGridColumn column = col as McGridColumn;

                    if (column != null)
                    {
                        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + fileName1 + "\\" + column.Name;
                
                        Printable = null;
                        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
                        if (Printable != null)
                        {
                            if (!Convert.ToBoolean(Printable))
                                column.OptionsColumn.Printable = DefaultBoolean.False;
                            else
                                column.OptionsColumn.Printable = DefaultBoolean.Default;
                        }
                        else
                            column.OptionsColumn.Printable = DefaultBoolean.Default;

                        IsVariableDisplayFormat = null;
                        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "IsVariableDisplayFormat", ref IsVariableDisplayFormat);
               
                        if (IsVariableDisplayFormat != null)
                        {
                            if (!Convert.ToBoolean(IsVariableDisplayFormat))
                                column.IsVariableDisplayFormat = false;
                            else
                                column.IsVariableDisplayFormat = true;
                        }
                        


                    }
                }
                return retValue;
            }
            catch (Exception err)
            {
                Globals.LogError(err);
                MessageBox.Show(err.Message);
            }
            return false;
        }

        public void ImportRules(GridColumn column)
        {
            //this.FormatRules.Add()
            // FormatCondition ruleBase = new FormatCondition();
            GridFormatRule rule = new GridFormatRule();
            rule.Column = column;

        }

        public void SaveAppearance(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void SavePrintAppearance(bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(this.Name, this, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void PrintPreview()
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;
            // Disable margins warning.  
            report.ShowPrintMarginsWarning = false;


            report.Landscape = this.IsReportLandscape();
            //if (IsLayoutChanged)
            // Enterprise.Controls.Report.Helpers.ReportHelper.InitReport(report);
            if (this.ReportName != null)
                ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //OpenFileDialog dlg = new OpenFileDialog();
            //dlg.DefaultExt = "repx";
            //dlg.ShowDialog();

            //if (dlg.FileName != null)
            //    report.LoadLayout(dlg.FileName);
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
            //ReportDesignTool designTool = new ReportDesignTool(report);
            //designTool.ShowDesignerDialog();
            //McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report);

        }
        public void PrintPreview(XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;
            // Disable margins warning.  
            report.ShowPrintMarginsWarning = false;
            if (IsLayoutChanged)
                ReportHelper.InitReport(report);
            if (this.ReportName != null)
                ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //OpenFileDialog dlg = new OpenFileDialog();
            //dlg.DefaultExt = "repx";
            //dlg.ShowDialog();

            //if (dlg.FileName != null)
            //    report.LoadLayout(dlg.FileName);
            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.ShowPreviewDialog();
            //ReportDesignTool designTool = new ReportDesignTool(report);
            //designTool.ShowDesignerDialog();
            //McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report);

        }
        public void DesignReport()
        {
            bool IsReportExist = false;
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;
            if (this.ReportName != null)
                IsReportExist = ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            //if (IsLayoutChanged)

            if (!IsReportExist)
                ReportHelper.InitReport(report);

            //else
            // {
            //    if (this.ReportName != null)
            //       Enterprise.Controls.Report.Helpers.ReportHelper.RestoreReportLayout(ref report, this.ReportName);
            // }
            //ReportPrintTool printTool = new ReportPrintTool(report);
            // printTool.ShowPreviewDialog();

            ReportDesignTool designTool = new ReportDesignTool(report);           

            designTool.ShowDesignerDialog();
            if (this.ReportName != null)
                McREAD.Utilities.CFunctions.SaveReportLayout(this.ReportName, report, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void DesignReport(XtraForm xfrm)
        {
            Reports.XtraReport1 report = new Reports.XtraReport1(this);
            report.Name = this.ReportName;

            if (IsLayoutChanged)
                ReportHelper.InitReport(report);
            else
            {
                if (this.ReportName != null)
                    ReportHelper.RestoreReportLayout(ref report, this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }

            //ReportPrintTool printTool = new ReportPrintTool(report);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(report);
            designTool.ShowDesignerDialog();
            if (this.ReportName != null)
                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, report, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        public void DesignGrid()
        {
            MyGridControlDesigner myDesigner = new MyGridControlDesigner(GridControl);
            myDesigner.LevelDesignerVisible = false;
            myDesigner.Selector.AllowDesignerButton = false;
            myDesigner.ShowDesigner(null, null);
        }

        public void LoadGridLayout()
        {
            OpenFileDialog txtFileDialog = new OpenFileDialog();
            txtFileDialog.Multiselect = false;
            txtFileDialog = McREAD.Utilities.CFunctions.OpenFile("Load from XML file", "XML Files|*.xml");
            if (txtFileDialog != null)
                if (txtFileDialog.FileName != null)
                {
                    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
                    options.StoreAppearance = true;
                    options.StoreVisualOptions = true;
                    options.StoreAllOptions = true;
                    options.StoreFormatRules = true;

                    string filepath1 = txtFileDialog.FileName;

                    if (System.IO.File.Exists(filepath1))
                        this.RestoreLayoutFromXml(filepath1);
                }
        }

        private void ChangeGridPartFont(object sender, EventArgs e)
        {
            // var frm = GetXtraFormParent(View.GridControl) as Enterprise.Controls.Forms.IGridView;

            this.ChangeGridFont(gHitInfo);

        }

        private void ChangePrintPartFont(object sender, EventArgs e)
        {
            this.ChangePrintFont(gHitInfo);
        }

        #endregion

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // McGridView
            // 
            this.AppearancePrint.Row.Options.UseBorderColor = true;
            this.AppearancePrint.Row.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.OptionsBehavior.AlignGroupSummaryInGroupRow = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsBehavior.AutoExpandAllGroups = true;
            this.OptionsLayout.Columns.StoreAppearance = true;
            this.OptionsLayout.StoreAllOptions = true;
            this.OptionsLayout.StoreAppearance = true;
            this.OptionsLayout.StoreFormatRules = true;
            this.OptionsMenu.EnableGroupRowMenu = true;
            this.OptionsMenu.ShowConditionalFormattingItem = true;
            this.OptionsMenu.ShowFooterItem = true;
            this.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.OptionsPrint.AutoWidth = false;
            this.OptionsPrint.SplitDataCellAcrossPages = true;
            this.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleAlways;
            this.OptionsView.RowAutoHeight = true;
            this.OptionsView.ShowFooter = true;
            this.OptionsView.ShowGroupedColumns = true;
            this.CustomDrawColumnHeader += new DevExpress.XtraGrid.Views.Grid.ColumnHeaderCustomDrawEventHandler(this.McGridView_CustomDrawColumnHeader);
            this.CustomDrawRowFooterCell += new DevExpress.XtraGrid.Views.Grid.FooterCellCustomDrawEventHandler(this.McGridView_CustomDrawRowFooterCell);
            this.CustomDrawFooterCell += new DevExpress.XtraGrid.Views.Grid.FooterCellCustomDrawEventHandler(this.McGridView_CustomDrawFooterCell);
            this.CustomDrawGroupRowCell += new DevExpress.XtraGrid.Views.Base.RowGroupRowCellEventHandler(this.McGridView_CustomDrawGroupRowCell);
            this.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.McGridView_RowCellStyle);
            this.CustomRowCellEdit += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.McGridView_CustomRowCellEdit);
            this.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.McGridView_PopupMenuShowing);
            this.CalcRowHeight += new DevExpress.XtraGrid.Views.Grid.RowHeightEventHandler(this.McGridView_CalcRowHeight);
            this.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.McGridView_CustomColumnDisplayText);
            this.PrintInitialize += new DevExpress.XtraGrid.Views.Base.PrintInitializeEventHandler(this.McGridView_PrintInitialize);
            this.LayoutUpgrade += new DevExpress.Utils.LayoutUpgradeEventHandler(this.McGridView_LayoutUpgrade);
            this.DoubleClick += new System.EventHandler(this.McGridView_DoubleClick);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        protected void McGridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Value != null)
            {
                if (e.Value.GetType() == typeof(Decimal) || e.Value.GetType() == typeof(Double))
                {

                    if (e.Column is McGridColumn)
                        if (((McGridColumn)e.Column).IsVariableDisplayFormat)
                        {
                            decimal value = Convert.ToDecimal(e.Value);
                            var diff = Math.Floor(value);
                            var places = value - diff;
                            if (places == 0)
                            {
                                e.DisplayText = string.Format("{0:#,##0}", value);
                            }
                            else
                            {
                                int decimal_places = McREAD.Utilities.MoreFunctions.GetDecimalPlaces(places.ToString());
                                e.DisplayText = string.Format("{0:#,##0." + $"{new string('0',decimal_places)}" + "}", value);
                            }
                        }
                    if (Convert.ToDecimal(e.Value) == 0)
                    {
                        e.DisplayText = "-";
                    }
                }


                if (e.Value.GetType() == typeof(Int64))
                {
                    if (Convert.ToInt64(e.Value) == 0)
                    {
                        e.DisplayText = "-";
                    }
                }


                if (e.Value.GetType() == typeof(Int32))
                {
                    if (Convert.ToInt32(e.Value) == 0)
                    {
                        e.DisplayText = "-";
                    }
                }

                if (e.Value.GetType() == typeof(string))
                {
                    e.DisplayText = e.Value.ToString().Trim();
                }
            }
        }

        private void McGridView_LayoutUpgrade(object sender, DevExpress.Utils.LayoutUpgradeEventArgs e)
        {
            IsLayoutChanged = true;

        }

        GridHitInfo gHitInfo;
        static DXSubMenuItem subMenuRoles = new DXSubMenuItem("Grant Role Access");
        static DXSubMenuItem subMenuUsers = new DXSubMenuItem("Grant User Access");
        static DXSubMenuItem subMenuSaveToBranches = new DXSubMenuItem("Save Layout [Common]");
        static DXSubMenuItem subMenuRestoreFromBranches = new DXSubMenuItem("Restore Layout [Common]");
        private int lockUnboundColumnChanged;

        public void McGridView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = (McGridView)sender;

            gHitInfo = e.HitInfo;


            bool isFound = false;
            if (e.Menu != null)
            {
                foreach (var item in e.Menu.Items)
                {
                    if (item is DXSubMenuItem)
                    {
                        if (((DXSubMenuItem)item).Caption.Contains("Font Settings"))
                        {
                            isFound = true;
                        }
                    }

                }

                if (!isFound)
                {

                    DXSubMenuItem subMenuFont = new DXSubMenuItem("Font Settings");
                    DXSubMenuItem subMenuHorizontalAlignment = new DXSubMenuItem("Horizontal Alignment");
                    DXSubMenuItem subMenuVerticalAlignment = new DXSubMenuItem("Vertical Alignment");

                    DXSubMenuItem subMenuLayout = new DXSubMenuItem("Layout Settings");

                    if (e.HitInfo.InDataRow)
                    {
                        subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Larger", gridFontsLarger) { BeginGroup = true });
                        subMenuFont.Items.Add(new DXMenuItem("Grid Fonts Smaller", gridFontsSmaller));
                        subMenuFont.Items.Add(new DXMenuItem("Fonts Larger") { BeginGroup = true });
                        subMenuFont.Items.Add(new DXMenuItem("Fonts Smaller"));
                        subMenuFont.Items.Add(new DXMenuItem("Set Grid Font", setGridFont) { BeginGroup = true });
                        subMenuFont.Items.Add(new DXMenuItem("Set Print Font", setPrintFont));
                    }

                    if (e.HitInfo.InColumnPanel)
                    {
                        if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
                        {
                            if (ParentFormName != null)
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

                                }

                            if (this.SourceViewName != null)
                            {
                                setAllowedAccessRoles();
                                setAllowedUsers();
                            }

                        }
                        if (e.HitInfo.Column != null)
                        {
                            if (e.HitInfo.Column.Fixed == FixedStyle.None)
                            {
                                DXMenuItem dxColumnLeftFreeze = new DXMenuItem("Freeze Left", freezeLeft);
                                dxColumnLeftFreeze.Tag = e.HitInfo.Column;
                                e.Menu.Items.Add(dxColumnLeftFreeze);

                                DXMenuItem dxColumnRightFreeze = new DXMenuItem("Freeze Right", freezeRight);
                                dxColumnRightFreeze.Tag = e.HitInfo.Column;
                                e.Menu.Items.Add(dxColumnRightFreeze);
                            }
                            else
                            {
                                DXMenuItem dxColumnUnfreeze = new DXMenuItem("UnFreeze Column", UnfreezeColumn);
                                dxColumnUnfreeze.Tag = e.HitInfo.Column;
                                e.Menu.Items.Add(dxColumnUnfreeze);

                            }
                            if (e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.False)
                            {
                                DXMenuItem dxColumnPrint = new DXMenuItem("Print Column", PrintColumn);
                                dxColumnPrint.Tag = e.HitInfo.Column;
                                subMenuLayout.Items.Add(dxColumnPrint);

                            }

                            if (e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.True || e.HitInfo.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.Default)
                            {
                                DXMenuItem dxColumnPrint = new DXMenuItem("Do Not Print Column", DoNotPrintColumn);
                                dxColumnPrint.Tag = e.HitInfo.Column;
                                subMenuLayout.Items.Add(dxColumnPrint);
                            }

                            if (e.HitInfo.Column.ColumnType == typeof(decimal) || e.HitInfo.Column.ColumnType == typeof(double))
                            {

                                DXMenuItem dxColumn = new DXMenuItem("Toggle Variable Display Format", ToggleFixedWidth);
                                dxColumn.Tag = e.HitInfo.Column;
                                subMenuLayout.Items.Add(dxColumn);

                            }


                            if (e.HitInfo.Column.AppearanceCell.TextOptions.WordWrap == WordWrap.Wrap)
                            {
                                DXMenuItem dxColumnWrapOff = new DXMenuItem("Word Wrap OFF", WrapOnOffColumn);
                                dxColumnWrapOff.Tag = e.HitInfo.Column;
                                subMenuLayout.Items.Add(dxColumnWrapOff);
                            }
                            if (e.HitInfo.Column.AppearanceCell.TextOptions.WordWrap == WordWrap.Default || e.HitInfo.Column.AppearanceCell.TextOptions.WordWrap == WordWrap.NoWrap)
                            {
                                DXMenuItem dxColumnWrapOff = new DXMenuItem("Word Wrap ON", WrapOnOffColumn);
                                dxColumnWrapOff.Tag = e.HitInfo.Column;
                                subMenuLayout.Items.Add(dxColumnWrapOff);
                            }

                            DXMenuItem dxColumnReadWrite = new DXMenuItem("Toggle Read/Write", ToggleReadWriteColumn);
                            dxColumnReadWrite.Tag = e.HitInfo.Column;
                            subMenuLayout.Items.Add(dxColumnReadWrite);

                        }
                        subMenuFont.Items.Add(new DXMenuItem("Set Header Font", setHeaderFont) { BeginGroup = true });
                        subMenuFont.Items.Add(new DXMenuItem("Set Print Header Font", setPrintHeaderFont));

                        DXMenuItem dxColumnHeaderFont = new DXMenuItem("Set Column Header Font", setColumnHeaderFont) { BeginGroup = true };
                        dxColumnHeaderFont.Tag = e.HitInfo.Column;
                        subMenuFont.Items.Add(dxColumnHeaderFont);

                        DXMenuItem dxResetColumnHeadersFont = new DXMenuItem("Reset Column Headers Font", resetColumnHeaderFont) { BeginGroup = false };
                        dxResetColumnHeadersFont.Tag = view.Columns;
                        subMenuFont.Items.Add(dxResetColumnHeadersFont);

                        DXMenuItem dxResetColumnHeaderFont = new DXMenuItem("Reset Column Header Font", resetColumnHeaderFont) { BeginGroup = true };
                        dxResetColumnHeaderFont.Tag = e.HitInfo.Column;
                        subMenuFont.Items.Add(dxResetColumnHeaderFont);

                        DXMenuItem dxColumnCellFont = new DXMenuItem("Set Column Cell Font", setColumnCellFont);
                        dxColumnCellFont.Tag = e.HitInfo.Column;
                        subMenuFont.Items.Add(dxColumnCellFont);

                        DXMenuItem dxResetColumnCellFont = new DXMenuItem("ReSet Column Cell Font", resetColumnCellFont);
                        dxResetColumnCellFont.Tag = e.HitInfo.Column;
                        subMenuFont.Items.Add(dxResetColumnCellFont);

                        DXMenuItem dxResetColumnCellsFont = new DXMenuItem("ReSet Column Cells Font", resetColumnCellFont);
                        dxResetColumnCellsFont.Tag = view.Columns;
                        subMenuFont.Items.Add(dxResetColumnCellsFont);

                        DXMenuItem dxLeft = new DXMenuItem("Left", setHorizontalLeftAlignment);
                        dxLeft.Tag = e.HitInfo.Column;
                        subMenuHorizontalAlignment.Items.Add(dxLeft);
                        DXMenuItem dxCenter = new DXMenuItem("Center", setHorizontalCenterAlignment);
                        dxCenter.Tag = e.HitInfo.Column;
                        subMenuHorizontalAlignment.Items.Add(dxCenter);
                        DXMenuItem dxRight = new DXMenuItem("Right", setHorizontalRightAlignment);
                        dxRight.Tag = e.HitInfo.Column;
                        subMenuHorizontalAlignment.Items.Add(dxRight);
                        DXMenuItem dxDefault = new DXMenuItem("Default", setHorizontalDefaultAlignment);
                        dxDefault.Tag = e.HitInfo.Column;
                        subMenuHorizontalAlignment.Items.Add(dxDefault);

                        DXMenuItem dxVLeft = new DXMenuItem("Top", setVerticalTopAlignment);
                        dxVLeft.Tag = e.HitInfo.Column;
                        subMenuVerticalAlignment.Items.Add(dxVLeft);
                        DXMenuItem dxVCenter = new DXMenuItem("Center", setVerticalCenterAlignment);
                        dxVCenter.Tag = e.HitInfo.Column;
                        subMenuVerticalAlignment.Items.Add(dxVCenter);
                        DXMenuItem dxVRight = new DXMenuItem("Bottom", setVerticalBottomAlignment);
                        dxVRight.Tag = e.HitInfo.Column;
                        subMenuVerticalAlignment.Items.Add(dxVRight);
                        DXMenuItem dxVDefault = new DXMenuItem("Bottom", setVerticalDefaultAlignment);
                        dxVDefault.Tag = e.HitInfo.Column;
                        subMenuVerticalAlignment.Items.Add(dxVDefault);
                        //subMenuHorizontalAlignment.Items.Add(new DXMenuItem("Right", setHorizontalRightAlignment));
                        subMenuFont.Items.Add(new DXMenuItem("Rename Column Header", renameColumnHeader));
                        DXEditMenuItem dxMi = new DXEditMenuItem("New Header Caption", new RepositoryItemTextEdit(),
                new EventHandler(OnEditValueChanged), null, null, 100, 0);
                        //          var chk = new RepositoryItemCheckEdit();
                        //          var bl = ((McGridColumn)e.HitInfo.Column);

                        //          DXEditMenuItem dxIsDoNotPrint = new DXEditMenuItem("Do No Print This Column", chk,
                        dxMi.Tag = e.HitInfo.Column;    //new EventHandler(OnEditValueChanged), null, null, 100, 0);
                        if (e.HitInfo.Column != null)
                            dxMi.EditValue = e.HitInfo.Column.GetTextCaption();

                        // dxIsDoNotPrint.Tag = e.HitInfo.Column;
                        e.Menu.Items.Add(dxMi);
                        // e.Menu.Items.Add(dxIsDoNotPrint);
                        DXEditMenuItem dxM2i = new DXEditMenuItem("New Column Display Format", new RepositoryItemTextEdit(),
        new EventHandler(OnColumnDisplayFormatChanged), null, null, 100, 0);
                        dxM2i.Tag = e.HitInfo.Column;    //new EventHandler(OnEditValueChanged), null, null, 100, 0);
                        if (e.HitInfo.Column != null)
                            if (e.HitInfo.Column.DisplayFormat != null)
                                if (!string.IsNullOrEmpty(e.HitInfo.Column.DisplayFormat.FormatString))
                                    dxM2i.EditValue = e.HitInfo.Column.DisplayFormat.FormatString;

                        // dxIsDoNotPrint.Tag = e.HitInfo.Column;
                        e.Menu.Items.Add(dxM2i);
                    }

                    subMenuLayout.Items.Add(new DXMenuItem("Save Layout", saveGridLayout) { BeginGroup = true });
                    subMenuLayout.Items.Add(new DXMenuItem("Save Appearance", saveAppearanceLayout));
                    subMenuLayout.Items.Add(new DXMenuItem("Save Print Appearance", savePrintAppearanceLayout));
                    subMenuLayout.Items.Add(new DXMenuItem("Restore Layout", restoreGridGridLayout));
                    subMenuLayout.Items.Add(new DXMenuItem("Reset View", resetGridView));
                    subMenuLayout.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));
                    subMenuLayout.Items.Add(new DXMenuItem("Format Columns", formatColumns));
                    if (e.HitInfo.InColumnPanel)
                    {
                        //setAllowedAccessRoles();
                        //subMenuLayout.Items.Add(new DXMenuItem("Allowed Users", setAllowedUsers));
                        // subMenuLayout.Items.Add(new DXMenuItem("Allowed Access Roles", setAllowedAccessRoles));
                        subMenuLayout.Items.Add(subMenuHorizontalAlignment);
                        subMenuLayout.Items.Add(subMenuVerticalAlignment);
                        if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
                        {

                            if (ParentFormName != null)
                            {
                                e.Menu.Items.Add(subMenuSaveToBranches);
                                e.Menu.Items.Add(subMenuRestoreFromBranches);
                            }
                            if (this.SourceViewName != null)
                            {
                                subMenuUsers.Tag = e.HitInfo.Column;
                                subMenuRoles.Tag = e.HitInfo.Column;
                                e.Menu.Items.Add(subMenuUsers);
                                e.Menu.Items.Add(subMenuRoles);
                            }
                        }
                    }
                    if (e.Menu == null)
                        e.Menu = new DevExpress.XtraGrid.Menu.GridViewMenu(this);


                    subMenuLayout.Items.Add(new DXMenuItem(this.IsLandscape ? "Set Portrait" : "Set Landscape", setPrintOrientation));

                    DXMenuItem pv = new DXMenuItem("Print Preview", printPreview);
                    pv.Tag = this;
                    e.Menu.Items.Add(pv);

                    if (Enterprise.Controls.Globals.IsConfigure || Globals.LoggedPersonnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)))
                    {
                        e.Menu.Items.Add(new DXMenuItem("Design Grid", designGrid));
                    }
                    e.Menu.Items.Add(new DXMenuItem("Design Report", designReport));


                    subMenuFont.Items.Add(new DXMenuItem("Set GridPart Font", ChangeGridPartFont) { BeginGroup = true });
                    subMenuFont.Items.Add(new DXMenuItem("Set PrintPart Font", ChangePrintPartFont));

                    e.Menu.Items.Add(new DXMenuItem("Customize Grid Appearance", custommizeGridAppearance));
                    e.Menu.Items.Add(new DXMenuItem("Customize Print Appearance", custommizeGridAppearance));

                    if (!e.Menu.Items.Contains(subMenuFont))
                    {
                        e.Menu.Items.Add(subMenuFont);
                        e.Menu.Items.Add(subMenuLayout);
                    }
                }
            }
        }

        private void formatColumns(object sender, EventArgs e)
        {
           this.FormatColumns();
        }

        private void selectSaveToBranch(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                DataViewRecord col = menuItem.Tag as DataViewRecord;
                if (col != null)
                {

                    SaveLayout(parentName: ParentFormName, settingsFolder: Convert.ToString(col["BranchCode"]), IsSaveToCommon: true);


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
                    RestoreLayout(parentName: ParentFormName, settingsFolder: Convert.ToString(col["BranchCode"]), IsRestoreFromCommon: true);
                }

            }
        }

        private void setPrintOrientation(object sender, EventArgs e)
        {
            this.IsLandscape = !this.IsLandscape;

        }


        private void restoreGridGridLayout(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            OpenFileDialog openFileDialog = McREAD.Utilities.CFunctions.OpenFile(dlgTitle: "Restore Layout", dlgFilter: "XML Files|*.xml");
            if (openFileDialog != null)
                RestoreLayout(parentName: ParentFormName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: true, FilePath: openFileDialog.FileName);

            //this.RestoreLayout(name: title, filePath);
        }

        private void DoNotPrintColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                    col.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.False;
            }
        }


        private void ToggleFixedWidth(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                    col.IsVariableDisplayFormat = !col.IsVariableDisplayFormat;
            }
        }

        private void WrapOnOffColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    if (col.AppearanceCell.TextOptions.WordWrap == WordWrap.Default || col.AppearanceCell.TextOptions.WordWrap == WordWrap.NoWrap)
                    {
                        col.AppearanceCell.TextOptions.WordWrap = WordWrap.Wrap;                       
                    }
                    else
                        col.AppearanceCell.TextOptions.WordWrap = WordWrap.NoWrap;

                }
            }
        }



        private void ToggleReadWriteColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    //if (col.AppearanceCell.TextOptions.WordWrap == WordWrap.Default || col.AppearanceCell.TextOptions.WordWrap == WordWrap.NoWrap)
                    //{
                    //    col.AppearanceCell.TextOptions.WordWrap = WordWrap.Wrap;
                    //}
                    //else
                    col.OptionsColumn.ReadOnly = !col.OptionsColumn.ReadOnly;

                }
            }
        }
        private void PrintColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                    col.OptionsColumn.Printable = DevExpress.Utils.DefaultBoolean.True;
            }
        }

        private void freezeRight(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    if (col.Fixed != FixedStyle.Right)
                        col.Fixed = FixedStyle.Right;
                    else
                        col.Fixed = FixedStyle.None;



                }

            }

        }

        private void freezeLeft(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    if (col.Fixed != FixedStyle.Left)
                        col.Fixed = FixedStyle.Left;
                    else
                        col.Fixed = FixedStyle.None;



                }

            }
        }

        private void UnfreezeColumn(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                    col.Fixed = FixedStyle.None;
            }
        }

        private void OnEditValueChanged(object sender, EventArgs e)
        {
            DXEditMenuItem item = sender as DXEditMenuItem;
            McGridColumn col = item.Tag as McGridColumn;
            if (col != null)
            {
                //if (item.EditValue is Boolean)
                //    col.IsDoNotPrint = Convert.ToBoolean(item.EditValue);
                //else
                //{
                col.Caption = item.EditValue.ToString();
                col.Tag = true;
                //}
            }
        }
  private void OnColumnDisplayFormatChanged(object sender, EventArgs e)
        {
            DXEditMenuItem item = sender as DXEditMenuItem;
            McGridColumn col2 = item.Tag as McGridColumn;
            if (col2 != null)
            {
                if (item.EditValue != null)
                    if (!string.IsNullOrEmpty(Convert.ToString(item.EditValue)))
                    {
                        col2.DisplayFormat.FormatString = item.EditValue.ToString();
                        col2.DisplayFormat.FormatType = FormatType.Custom;
                    }
            }
        }
        private void setColumnHeaderCaption(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.Caption = "Test";
                }

            }
        }

        private void setColumnCellFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font = this.Appearance.Row.Font;


                    fontDlg.Font = this.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowDialog();
                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.AppearanceCell.Font = fontDlg.Font;

                }

            }

        }

        private void setColumnHeaderFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {

                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font = this.Appearance.Row.Font;


                    fontDlg.Font = this.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.AppearanceHeader.Font = fontDlg.Font;


                }

            }
        }

        private void setColumnCellPrintFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font = this.Appearance.Row.Font;


                    fontDlg.Font = this.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowDialog();
                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    // this.Priycol.PrintAppearanceCell.Font = fontDlg.Font;

                }

            }

        }

        private void setColumnHeaderPrintFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {

                    FontDialog fontDlg = new FontDialog();
                    fontDlg.Font = this.Appearance.Row.Font;


                    fontDlg.Font = this.Appearance.HeaderPanel.Font;


                    fontDlg.ShowApply = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.FontMustExist = true;
                    fontDlg.AllowSimulations = true;
                    fontDlg.ShowApply = true;
                    fontDlg.ShowColor = true;
                    fontDlg.ShowEffects = true;
                    fontDlg.ShowDialog();

                    //col.AppearanceHeader.Font = new Font(font.Name, font.Size, font.Style, font.Unit);
                    col.AppearanceHeader.Font = fontDlg.Font;


                }

            }
        }


        private void resetColumnHeaderFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.Reset();


                }
                if (menuItem.Tag is McGridColumnCollection)
                {
                    McGridColumnCollection colCollection = (McGridColumnCollection)menuItem.Tag;
                    foreach (McGridColumn mcGridColumn in colCollection)
                    {
                        mcGridColumn.AppearanceHeader.Reset();
                    }
                }

            }
        }
        private void resetColumnCellFont(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceCell.Reset();
                }
                if (menuItem.Tag is McGridColumnCollection)
                {
                    McGridColumnCollection colCollection = (McGridColumnCollection)menuItem.Tag;
                    foreach (McGridColumn mcGridColumn in colCollection)
                    {
                        mcGridColumn.AppearanceCell.Reset();
                    }
                }
            }
        }
        private void setHorizontalRightAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                }

            }

        }

        private void setHorizontalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                }
            }
        }

        private void setHorizontalLeftAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                }

            }
        }

        private void setHorizontalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                    col.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Default;
                }

            }
        }

        private void setVerticalBottomAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom;
                }

            }

        }

        private void setVerticalCenterAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
                }
            }
        }

        private void setVerticalTopAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
                }

            }
        }
        private void setVerticalDefaultAlignment(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                McGridColumn col = menuItem.Tag as McGridColumn;
                if (col != null)
                {
                    col.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                    col.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Default;
                }

            }
        }
        private void setAllowedUsers()
        {
            subMenuUsers.Items.Clear();
            foreach (Enterprise.Types.GeneratedTypes.XPO.Personnel user in FormHelper.ProgramUsers)
            {
                if (gHitInfo.Column != null)
                {
                    gHitInfo.Column.Tag = this.SourceViewName;
                    object[] obj = { user.PersonnelId, gHitInfo.Column }; //pass aas array to gridcolumn Tag property
                    AppendToUsersMenu(user.Username, user.PersonnelId.ToString(), FormHelper.HasColumnAccess(gHitInfo.Column.FieldName, this.SourceViewName, user.PersonnelId), columnObject: obj);
                }
            }
        }

        private void setAllowedAccessRoles()
        {
            subMenuRoles.Items.Clear();
            foreach (Enterprise.Types.Generated.XPO.Enterprise.AccessRole role in FormHelper.ProgramRoles)
            {
                // DXMenuItem dxColumnCellFont = new DXMenuItem("Set Column Cell Font", setColumnCellFont);
                if (gHitInfo.Column != null)
                {
                    //   object[] obj = { role.AccessRoleId, gHitInfo.Column };
                    //   gHitInfo.Column.Tag = obj;
                    gHitInfo.Column.Tag = this.SourceViewName;
                    object[] obj = { role.AccessRoleId, gHitInfo.Column }; //pass aas array to gridcolumn Tag property

                    AppendToRolesMenu(role.Description, role.AccessRoleId.ToString(), FormHelper.HasColumnAccess(role.AccessRoleId.ToString(), gHitInfo.Column.FieldName, this.SourceViewName), columnObject: obj);
                }
            }

        }
        public static void AppendToUsersMenu(string Username, string itemName, bool HasAccess, object[] columnObject)
        {
            if (Username != null)
            {
                DXMenuCheckItem userGrant = new DXMenuCheckItem(Username);
                // userGrant.Caption = itemName;
                // userGrant.ButtonStyle = BarButtonStyle.Check;
                userGrant.Click += UserGrant_Click;
                userGrant.Tag = columnObject;
                userGrant.Checked = HasAccess;

                subMenuUsers.Items.Add(userGrant);
            }
            else
            {

            }
        }


        public static void AppendToRolesMenu(string Caption, string itemName, bool HasAccess, object[] columnObject)
        {
            if (Caption != null)
            {
                DXMenuCheckItem roleGrant = new DXMenuCheckItem(Caption);
                //roleGrant.Tag = itemName;
                //roleGrant..ButtonStyle = BarButtonStyle.Check;
                roleGrant.Click += RoleGrant_Click;
                roleGrant.Tag = columnObject;
                roleGrant.Checked = HasAccess;
                subMenuRoles.Items.Add(roleGrant);
            }
            else
            {

            }
        }



        private static void UserGrant_Click(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                object[] obj = menuItem.Tag as object[];
                McGridColumn col = obj[1] as McGridColumn;

                bool hasAccess = FormHelper.HasColumnAccess(controlName: col.FieldName, getType: col.Tag as string, PersonnelId: (int)obj[0]);

                FormHelper.SetColumnPermission(controlName: col.FieldName, getType: col.Tag as string, caption: col.Caption, PersonnelId: (int)obj[0], IsVisible: !hasAccess, IsEnabled: !hasAccess);

            }
        }

        private void UserAccess_CheckChanged(object sender, EventArgs e)
        {
            DXMenuCheckItem dx = sender as DXMenuCheckItem;

        }
        private static void RoleGrant_Click(object sender, EventArgs e)
        {
            var menuItem = sender as DXMenuItem;
            if (menuItem != null)
            {
                object[] obj = menuItem.Tag as object[];
                McGridColumn col = obj[1] as McGridColumn;
                bool hasAccess = FormHelper.HasColumnAccess(accessRoleId: obj[0].ToString(), controlName: col.FieldName, getType: col.Tag.ToString());

                FormHelper.SetColumnPermission(accessRoleId: (int)obj[0], controlName: col.FieldName, getType: col.Tag.ToString(), caption: col.Caption, IsVisible: !hasAccess, IsEnabled: !hasAccess);

            }
        }

        private void loadGridLayout(object sender, EventArgs e)
        {
            this.LoadGridLayout();

        }

        private void renameColumnHeader(object sender, EventArgs e)
        {
            this.ChangeColumnCaption(gHitInfo);
        }

        private void ChangeColumnCaption(GridHitInfo gHitInfo)
        {
            gHitInfo.Column.Caption = "ColumnHeader " + gHitInfo.Column.FieldName;
        }

        private void custommizeGridAppearance(object sender, EventArgs e)
        {
            new GridViewApperancesForm(this).Show();
        }
 private void custommizePrintAppearance(object sender, EventArgs e)
        {
            new GridViewApperancesForm(this, IsPrintAppearance: true).Show();
        }

        private void printPreview(object sender, EventArgs e)
        {
            this.PrintPreview();
        }

        private void designGrid(object sender, EventArgs e)
        {
            this.DesignGrid();
        }

        private void designReport(object sender, EventArgs e)
        {
            this.DesignReport();
        }

        //private void resetGridView(object sender, EventArgs e)
        //{
        //    this.ResetGridView();
        //}

        private void savePrintAppearanceLayout(object sender, EventArgs e)
        {
            this.SavePrintAppearance();
        }

        private void saveAppearanceLayout(object sender, EventArgs e)
        {
            this.SaveAppearance();
        }

        private void saveGridLayout(object sender, EventArgs e)
        {
            string title = "";
            // FormHelper.InputBox("Layout Title", "Enter Layout Title:", ref title);
            string folderPath = McREAD.Utilities.CFunctions.GetFolderPath(IsForWriteAccess: true);
            this.SaveLayout(name: this.ParentFormName, folderPath: folderPath);
        }

        private void setPrintHeaderFont(object sender, EventArgs e)
        {
            this.SetPrintHeaderFont();
        }

        private void setHeaderFont(object sender, EventArgs e)
        {
            this.SetHeaderFont();
        }

        private void setPrintFont(object sender, EventArgs e)
        {
            this.SetPrintFont();
        }

        private void setGridFont(object sender, EventArgs e)
        {
            this.SetGridFont();
        }

        private void gridFontsLarger(object sender, EventArgs e)
        {
            this.GridFontGrowOrShrink(true);
        }
        private void gridFontsSmaller(object sender, EventArgs e)
        {
            this.GridFontGrowOrShrink(false);
        }

        private void McGridView_CalcRowHeight(object sender, RowHeightEventArgs e)
        {
        }


        private void McGridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column != null)
                if (e.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.False)
                {
                    e.Appearance.ForeColor = Color.Gray;
                    //e.Appearance.Font = new Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size, FontStyle.Strikeout);
                }
        }

        private void McGridView_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Column != null)
                if (e.Column.OptionsColumn.Printable == DevExpress.Utils.DefaultBoolean.False)
                {
                    e.Appearance.ForeColor = Color.Gray;
                    //e.Appearance.Font = new System.Drawing.Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size, FontStyle.Italic);
                }
        }

        public void ResetGridView()
        {
            if (stream != null)
            {
                this.RestoreLayoutFromStream(stream);
                stream.Seek(0, System.IO.SeekOrigin.Begin);
            }
        }

        public void FormatColumns()
        {
            foreach (McGridColumn column in this.Columns)
            {
                var getType = column.ColumnType;
                if (column.DisplayFormat.FormatString == null || column.DisplayFormat.FormatString == "")
                {
                    if (getType.ToString().Contains("Decimal") || getType.ToString().Contains("Double"))
                    {
                        column.DisplayFormat.FormatString = "{0:n2}";
                        column.DisplayFormat.FormatType = FormatType.Custom;
                        column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                        column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                    }
                    if (getType.ToString().Contains("Bool"))
                    {
                        column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                        column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                    }
                    if (getType.ToString().Contains("Int"))
                    {
                        column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                        column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                    }
                    if (getType.ToString().Contains("Date"))
                    {
                        column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                        column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                    }
                }
            }
        }

        bool IsChangeColumnEditor = false;
        private void McGridView_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
            if (IsChangeColumnEditor)
                if ((e.Column.ColumnType == typeof(string) || (e.Column.ColumnType == typeof(MemoEdit))) &&
        e.RowHandle == this.FocusedRowHandle)
                {
                    //if (e.RepositoryItem == null)
                    //{
                        // Create and assign a specific editor for the cell
                        RepositoryItemMemoEdit customMemoEdit = new RepositoryItemMemoEdit();
                        e.RepositoryItem = customMemoEdit;
                    //}
                }
        }

        private void McGridView_DoubleClick(object sender, EventArgs e)
        {
            IsChangeColumnEditor = !IsChangeColumnEditor;
        }

        private void McGridView_CustomDrawGroupRow(object sender, RowObjectCustomDrawEventArgs e)
        {
            GridView view = sender as GridView;
            //if (e.RowHandle >= 0)
            //{
                // Get the summary value for the group
                string summaryText = view.GetGroupSummaryText(e.RowHandle);

                // Draw the group row with the summary text
                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                e.Appearance.DrawString(e.Cache, summaryText, e.Bounds);

                // Prevent default drawing
                e.Handled = true;
            //}
        }

        private void McGridView_CustomDrawGroupRowCell(object sender, RowGroupRowCellEventArgs e)
        {
            var value = e.Value;
            GridView view = sender as GridView;
            GridViewInfo viewInfo = view.GetViewInfo() as GridViewInfo;
            
                //if (e.RowHandle >= 0)
                //{
                // Customize the appearance of the group row cell
                //e.Appearance.BackColor = System.Drawing.Color.LightBlue;
                //e.Appearance.ForeColor = System.Drawing.Color.DarkBlue;

                // Draw the cell content

                //string newText = e.DisplayText.Replace("SUM=","");

                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                e.Appearance.DrawString(e.Cache, e.DisplayText.Replace("SUM=", ""), e.Bounds);


            // Prevent default drawing
            e.Handled = true;
            //}
        }

        private void McGridView_CustomDrawFooterCell(object sender, FooterCellCustomDrawEventArgs e)
        {
            string displayFormat = "";
            if (((McGridColumn)e.Column).IsVariableDisplayFormat)
            {
                decimal value = Convert.ToDecimal(e.Column.SummaryItem.SummaryValue);
                displayFormat =  McREAD.Utilities.MoreFunctions.GetDisplayFormat(value);
                e.Column.SummaryItem.DisplayFormat = displayFormat;
            }

            // Customize the appearance of the footer cell
            //e.Appearance.BackColor = System.Drawing.Color.LightGreen;
            //e.Appearance.ForeColor = System.Drawing.Color.DarkGreen;

            // Draw the cell content
            e.Appearance.DrawBackground(e.Cache, e.Bounds);
            e.Appearance.DrawString(e.Cache, e.Info.DisplayText, e.Bounds);
            //e.Appearance.DrawString(e.Cache, e.Info.DisplayText.Replace("SUM=", displayText), e.Bounds);

            // Prevent default drawing
            e.Handled = true;
        }

        private void McGridView_PrintInitialize(object sender, PrintInitializeEventArgs e)
        {
           
        }

        private void McGridView_CustomDrawRowFooterCell(object sender, FooterCellCustomDrawEventArgs e)
        {
            string displayText = "";
            if (((McGridColumn)e.Column).IsVariableDisplayFormat)
            {
                
                decimal value = Convert.ToDecimal(e.Column.SummaryItem.SummaryValue);
                displayText = McREAD.Utilities.MoreFunctions.GetDisplayText(value);
                e.Info.DisplayText = displayText;
                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                e.Appearance.DrawString(e.Cache, e.Info.DisplayText, e.Bounds);
            }
            //e.Appearance.DrawString(e.Cache, e.Info.DisplayText.Replace("SUM=", displayText), e.Bounds);

            // Prevent default drawing
            e.Handled = true;

        }
    }

}
