using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Xpo;
using McREAD.Utilities;
using DevExpress.XtraGrid.Views.Base;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.LookAndFeel;
using Enterprise.Controls.Helpers;
using DevExpress.XtraCharts.Design;
//using DevExpress.XtraCharts.Designer;
using McREAD.Utilities.Database;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraBars;
using DevExpress.Xpo.DB;
using Enterprise.Controls.DerivedClasses;
using ChartDesigner = DevExpress.XtraCharts.Designer.ChartDesigner;
using DevExpress.XtraGrid.Design;
using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.CodeParser;
using DevExpress.XtraLayout.Resizing;
using DevExpress.XtraVerticalGrid.Rows;
using DevExpress.XtraReports.Design;
using DevExpress.XtraReports.UI;
using DevExpress.XtraCharts;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmDataBrowser : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public string FormName
        {
            get;
            set;
        }

        public string CurrentViewName
        {
            get;
            set;                
        }
        public bool IsRefreshed
        {
            get;
            set;
        }

        public string ReportName
        {
            get;
            set;
        }
    public string ViewType
        {
            get;
            set;
        }

        public bool IsLoadDataOnOpen
        {
            get;
            set;
        }

        public xfrmDataBrowser()
        {
            InitializeComponent();
            this.session1 = new Session();
            this.barEditItemTitle.EditValue = this.ReportHeader;
           
        }

        public xfrmDataBrowser(string[] viewInfo)
        {
            if (this.defaultLookAndFeel1 == null)
                this.InitLookAndFeel();
            var gt = this.GetType();
            this.FormName = gt.Name;//' +"-"+ viewInfo[1];
            this.ReportHeader = viewInfo[1];
            this.IsLoadDataOnOpen = Convert.ToBoolean(viewInfo[3]);

            this.barEditItemTitle.EditValue = this.ReportHeader;
            var skin = Enterprise.Controls.Helpers.FormHelper.GetSkin(this.FormName);
            if (skin != null)
            {
                this.SkinName = Convert.ToString(skin);
                this.IsUseSkin = true;
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = Convert.ToString(skin);
                this.defaultLookAndFeel1.LookAndFeel.SkinName = Convert.ToString(skin);
                this.lookAndFeel = this.defaultLookAndFeel1.LookAndFeel;
            }
            else
                IsUseSkin = false;

            InitializeComponent();
            this.session1 = new Session();
            this.CurrentViewName = viewInfo[2];
            this.ReportHeader = viewInfo[1];

        }

        private void xfrmDataBrowser_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {

            if (FormName != null)
                this.SaveLayout(viewName: FormName + (this.xpDataViewData.ViewName != null? this.xpDataViewData.ViewName: null));
            else 
                this.SaveLayout(viewName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : null));
          

        }


        private void SelectViewType(string viewType)
        {
            if (viewType != null)
            {
                switch (viewType)
                {
                    case "G":

                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        splitContainerControlGrid.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        this.ribbonControlChart.Visible = false;

                        break;
                    case "V":

                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        splitContainerControlGrid.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        this.ribbonControlChart.Visible = false;
                        break;
                    case "P":

                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        splitContainerControlPivot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        this.ribbonControlChart.Visible = false;
                        break;
                    case "C":
                        this.chartControl1.RefreshData();

                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        splitContainerControlPivot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        this.ribbonControlChart.Visible = true;
                        break;

                    default:

                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        splitContainerControlGrid.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        this.ribbonControlChart.Visible = false;
                        break;

                }

            }

        }



        public bool RestoreLayout(string viewName, bool IsRestoreFromCommmon = false, string folderPath = "", string filePath = "")
        {
            bool ReturnValue = false;
            if (xpDataViewData.ViewName != null)
            {
                object viewTitle = null;
                object reportName = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\"  + this.Name + "\\" + xpDataViewData.ViewName + "\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ref reportName);
                if (reportName != null)
                    ReportName = reportName.ToString();
                else
                    ReportName = this.Name;
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", ref viewTitle);
                if (viewTitle != null)
                {
                    ReportHeader = viewTitle.ToString();
                    //CurrentViewName = Convert.ToString(parentName);
                    object viewType = null;
                    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ref viewType);
                    if (viewType != null)
                    {
                        ViewType = viewType.ToString();
                        SelectViewType(ViewType);
                    }
                }
            }

            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            ReturnValue =  this.mcGridView1.RestoreLayout(parentName: ReportName, IsRestoreFromCommon: IsRestoreFromCommmon, RootFolder: folderPath, FilePath: filePath);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(ReportName, ref this.splitContainerControlRoot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(ReportName, ref this.splitContainerControlPivot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            this.pivotGridControl1.RestoreLayoutFromXML(ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.vGridControl1.RestoreLayoutFromXML(ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.chartControl1.RestoreLayoutFromXML(ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
           
            return ReturnValue;
        }

        public void SaveChartLayout()
        {
            this.chartControl1.SaveLayoutToXML(this.Name.ToString() + this.xpDataViewData.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void ResetChartLayout()
        {

        }

        public void LoadChartLayout()
        {
            this.chartControl1.RestoreLayoutFromXML(this.Name.ToString() + this.xpDataViewData.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
           
        }
        public void SaveLayout(string viewName, bool IsSaveToCommon = false, string folderPath = "")
        {

            if (xpDataViewData.ViewName != null)
            {
                object viewTitle = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + xpDataViewData.ViewName + "\\";
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ReportName == null ? this.xpDataViewData.ViewName : ReportName, Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", this.barEditItemViewType.EditValue == null ? "G" : this.barEditItemViewType.EditValue.ToString(), Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", this.ReportHeader, Microsoft.Win32.RegistryValueKind.String);

                if (ReportName!=null)
                    viewName = ReportName;

            }

            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.mcGridView1.SaveLayout(IsSaveToCommon: IsSaveToCommon, name: viewName, folderPath: folderPath);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(viewName, this.splitContainerControlRoot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(viewName, this.splitContainerControlPivot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.pivotGridControl1.OptionsView.ShowFilterHeaders = false;
            this.pivotGridControl1.OptionsView.ShowDataHeaders = false;
            this.pivotGridControl1.OptionsView.ShowColumnHeaders = false;
            this.pivotGridControl1.OptionsView.ShowRowHeaders = true;
            
            this.pivotGridControl1.SaveLayoutToXML(viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.vGridControl1.SaveLayoutToXML(viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            this.chartControl1.SaveLayoutToXML(viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          
        }

        private void xfrmDataBrowser_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(viewName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : null));
            else
                this.RestoreLayout(viewName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : null));
        }

        private void iDesignChart_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Create a ChartWizard for a new ChartControl
            DevExpress.XtraCharts.Designer.ChartDesigner wiz = new  DevExpress.XtraCharts.Designer.ChartDesigner(this.chartControl1);

            // Invoke the chart's wizard.
            wiz.ShowDialog();

        }

        private void iSaveChartLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.chartControl1.SaveLayoutToXML(this.xpDataViewData.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void iLoadChartControl_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.LoadChartLayout();
        }

        private void xfrmDataBrowser_OnPrintPreviewActivatedEvent(object sender, EventArgs e)
        {
            if (this.mcGridView1.IsFocusedView)
            {
                // Check whether the GridControl can be previewed. 
                if (!mcGridControl1.IsPrintingAvailable)
                {
                    MessageBox.Show("The 'DevExpress.XtraPrinting' library is not found", "Error");
                    return;
                }

                // Open the Preview window. 

                //gridControl1.ShowRibbonPrintPreview();
                UserLookAndFeel usr = new UserLookAndFeel(this);

                printableComponentLink0.Component = this.mcGridControl1;
                printableComponentLink0.CreateDocument();
                printableComponentLink0.ShowRibbonPreview(usr);
            }
            if (this.chartControl1.Focused)
            {
                if (!this.chartControl1.IsPrintingAvailable)
                {
                    MessageBox.Show("Printing not possible", "Error");
                    return;
                }
                // Open the Preview window.
                chartControl1.ShowPrintPreview();
                //gridControl1.ShowRibbonPrintPreview();
           
            }
            if (this.pivotGridControl1.Focused)
            {
                // Verify that the Pivot Grid Control can be printed.
                if (!this.pivotGridControl1.IsPrintingAvailable)
                {
                    MessageBox.Show("Missing DevExpress.XtraPrinting library", "Error");
                    return;
                }
                //pivotGridControl1.ShowPrintPreview();
                UserLookAndFeel usr = new UserLookAndFeel(this);

                printableComponentLink0.Component = this.pivotGridControl1;
                printableComponentLink0.CreateDocument();
                printableComponentLink0.ShowRibbonPreview(usr);

            }
        }

        private void iSelectType_EditValueChanged(object sender, EventArgs e)
        {
            this.barEditItemViewType.EditValue = ((BarEditItem)sender).EditValue;
            SelectViewType(sender, e);

        }


         private void SelectViewType(object sender, EventArgs e)
        {
            BarEditItem source = (BarEditItem)sender;
            if (source.EditValue!=null)
            {
                SelectViewType(source.EditValue.ToString());
            }
                    
        }



        private void iDatasource_EditValueChanged(object sender, EventArgs e)
        {
            BarEditItem barEditItem = (BarEditItem)sender;

            if (barEditItem.EditValue != null)
            {
                this.xpDataViewData.ViewName = Convert.ToString(barEditItem.EditValue);
                object viewName = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + viewName + "\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", ref viewName);
                if (viewName != null)
                {
                    CurrentViewName = Convert.ToString(viewName);
                    this.Text = Convert.ToString(viewName);
                    this.ReportName= Convert.ToString(viewName);
                    this.ReportHeader = this.Text;
                    object viewType = null;
                        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ref viewType);
                    if (viewType != null)
                        this.barEditItemViewType.EditValue = Convert.ToString(viewType);
         
                }
                else
                {
                    //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views" + this.xpDataViewData.ViewName + "\\";
                   // RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "DefaultView", this.xpDataViewData.ViewName, Microsoft.Win32.RegistryValueKind.String);
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", this.xpDataViewData.ViewName, Microsoft.Win32.RegistryValueKind.String);
                }
                IsRefreshed = false;
                LoadData(Convert.ToString(barEditItem.EditValue), IsLoadProperties: true);
            }
        }
     

        private void xfrmDataBrowser_OnRefreshDataActivatedEvent(object sender, EventArgs e)
        {
            if (this.xpDataViewData.ViewName != null)
            {
                //strWhere = "";
                     //string strSQL = "SELECT " + this.xpDataViewData.GetFields() + " FROM " + this.xpDataViewData.ViewName;

                //this.LoadData(ref this.xpDataViewData, strSQL);
                this.LoadData(this.xpDataViewData.ViewName, IsLoadProperties: false, IsLoadData: true);
            }
        }

        private void xfrmDataBrowser_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(viewName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""), IsRestoreFromCommmon: true);
            else
                this.RestoreLayout(viewName: this.Name +( this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""), IsRestoreFromCommmon: true);

        }

        private void xfrmDataBrowser_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.SaveLayout(viewName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""), IsSaveToCommon: true);
            else
                this.SaveLayout(viewName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""), IsSaveToCommon: true);

        }

        private void xfrmDataBrowser_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                if (biStartingDate.EditValue == null)
                    biStartingDate.EditValue = Convert.ToDateTime("01/01/" + DateTime.Now.Year.ToString().Trim());

                if (this.Tag != null)
                    if (this.Tag is string[])
                    {
                        string[] p_parameter = (string[])this.Tag;
                        if (p_parameter.Length > 0)
                        {
                            this.CurrentViewName = p_parameter[2].ToString();
                            this.xpDataViewData.ViewName = this.CurrentViewName;
                            this.ReportHeader = p_parameter[1].ToString();
                            this.Text = p_parameter[1].ToString();
                        }
                    }
                SelectedData tbl = McREAD.Utilities.Database.CFunctions.GetDatabaseObjects() as SelectedData;
                this.xpDataViewDataSource.LoadData(tbl);

                bool isLayoutLoaded = false;

                if (FormName != null)
                  isLayoutLoaded =  this.RestoreLayout(viewName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : null));
                else
                 isLayoutLoaded =  this.RestoreLayout(viewName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : null));

                
                if (this.xpDataViewData.ViewName != null)                    
                    this.LoadData(ViewName: xpDataViewData.ViewName, IsLoadProperties: true, IsLoadData: this.IsLoadDataOnOpen);
            }
        }

        private void pivotGridControl1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
//          this.pivotGridControl1.McPivotGridControl_PopupMenuShowing(sender, e);
        }

        private void mcGridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            McGridView view = (McGridView)sender;
            view.McGridView_PopupMenuShowing(sender, e);
        }

        public void LoadData(string ViewName = "", bool IsLoadProperties = false, bool IsLoadData = false)
        {
            //if (string.IsNullOrEmpty(ViewName))
            //{
            //    object viewName = null;
            //    string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + viewName + "";
            //    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTtile", ref viewName);
            //    if (viewName != null)
            //    {
            //        ViewName = Convert.ToString(viewName);
            //        CurrentViewName = Convert.ToString(viewName);
            //        object viewTitle = null;
            //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", ref viewTitle);
            //        if (viewTitle != null)
            //        {
            //            this.Text = Convert.ToString(viewTitle);
            //            this.ReportHeader = this.Text;
            //        }
            //        else
            //        {
            //            this.Text = CurrentViewName;
            //            this.ReportHeader = CurrentViewName;
            //        }
            //    }
            //}
            if (!string.IsNullOrEmpty(ViewName))
                this.xpDataViewData.ViewName = ViewName;

            if (this.xpDataViewData.ViewName != null)
            {
                if (IsLoadProperties)
                {
                    this.xpDataViewData.Properties.Clear();
                    this.xpDataViewData.PopulateXPDataViewProperties(McREAD.Utilities.Database.CFunctions.GetViewSchema(ViewName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                }

                //this.xpDataViewData.Properties.Clear();
                //this.xpDataViewData.PopulateXPDataViewProperties(McREAD.Utilities.Database.CFunctions.GetViewSchema(this.xpDataViewData.ViewName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));

                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewData) + " FROM " + this.xpDataViewData.ViewName;


                if (!string.IsNullOrEmpty(this.xpDataViewData.WhereClause))
                    strSQL += " WHERE " + this.xpDataViewData.WhereClause;


                this.ribbonPageGroupPeriodCovered.Visible = false;
                this.ribbonPageGroupBranchSelection.Visible = false;

                if (IsLoadData)
                    this.LoadData(dataView2:ref this.xpDataViewData, strSQL);

                IsRefreshed = true;

                if (IsLoadProperties)
                    this.mcGridView1.Columns.Clear();

                this.mcGridControl1.DataSource = this.xpDataViewData;

                this.mcGridControl1.RefreshDataSource();
                this.mcGridView1.RefreshData();
                if (IsLoadProperties)
                    mcGridView1.PopulateColumns(this.xpDataViewData);
                this.vGridControl1.Rows.Clear();
                this.vGridControl1.DataSource = this.xpDataViewData;
                vGridControl1.UpdateData();

                this.pivotGridControl1.DataSource = this.xpDataViewData;
                this.pivotGridControl1.RefreshData();

                this.pivotGridControl1.Fields.Clear();
                this.pivotGridControl1.RetrieveFields();

                this.chartControl1.DataSource = this.pivotGridControl1;


                this.iRestoreLayout.PerformClick();

                if (IsLoadProperties && IsLoadData)
                    this.HideEmptyColumns();

                //if (FormName != null)
                //    this.RestoreLayout(viewName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""));
                //else
                //    this.RestoreLayout(viewName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""));

                this.ribbonPageGroupPeriodCovered.Visible = false;
                this.ribbonPageGroupBranchSelection.Visible = false;

                if (base.DateColumn == null)
                    base.DateColumn = "TransactionDate";

                foreach (DataViewProperty prop in this.xpDataViewData.Properties)
                {
                    if (prop.Name == base.DateColumn)
                        this.ribbonPageGroupPeriodCovered.Visible = true;
                    // if (prop.Name == "HostBranchId")
                    //     this.ribbonPageGroupBranchSelection.Visible = true;

                }
            }
        }

        private void pivotGridControl1_CustomFieldValueCells(object sender, PivotCustomFieldValueCellsEventArgs e)
        {
            Enterprise.Controls.Helpers.GridHelper.HideEmptyValues(true, e);

        }



        private void barEditItemTitle_EditValueChanged(object sender, EventArgs e)
        {
            BarEditItem rcvr = sender as BarEditItem;
            if (rcvr.EditValue != null)
            {
                object viewName = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + this.xpDataViewData.ViewName + "\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", ref viewName);
                if (viewName != null)
                {
                    this.ReportHeader = rcvr.EditValue.ToString();
                    this.Text = this.ReportHeader;
                    // CurrentViewName = Convert.ToString(viewName);
                    // this.Text = Convert.ToString(viewName);
                    // this.ReportHeader = this.Text;
                    object viewType = null;
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", rcvr.EditValue.ToString(), Microsoft.Win32.RegistryValueKind.String);
                    //  RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ref viewType);
                    // if (viewType != null)
                    //   this.barEditItemViewType.EditValue = Convert.ToString(viewType);
                }
                else
                {
                    //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views" + this.xpDataViewData.ViewName + "\\";
                    // RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "DefaultView", this.xpDataViewData.ViewName, Microsoft.Win32.RegistryValueKind.String);
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", rcvr.EditValue.ToString(), Microsoft.Win32.RegistryValueKind.String);
                }

            }
        }

        private void pivotGridControl1_CustomFilterPopupItems(object sender, PivotCustomFilterPopupItemsEventArgs e)
        {
            //if (e.Items.Count > 0)
            //{
            //    foreach (var item in e.Items)
            //    {
            //        if (item.GetType() == typeof(Int32))
            //        {

            //        }
            //    }
            //}

        }

        private void barEditItemViewType_EditValueChanged(object sender, EventArgs e)
        {
            if (((BarEditItem)sender).Name == "barEditItemViewType")
                iSelectType.EditValue = ((BarEditItem)sender).EditValue;
        }

        private void iDesignChart_ItemClick_1(object sender, ItemClickEventArgs e)
        {
            ChartDesigner designer = new ChartDesigner(chartControl1);
            designer.ShowDialog();
        }

        public DataViewRecord focusedGridRow;
        public void mcGridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            focusedGridRow = mcGridView1.GetFocusedRow() as DataViewRecord;
        }
        public void HideEmptyColumns()
        {
            if (this.xpDataViewData.ViewName != null)
            {
                Session session = new Session();
                foreach (DataViewProperty pvRow in this.xpDataViewData.Properties)
                {
                    object rows;
                    if (pvRow.ValueType.ToString().Contains("Decimal"))
                        rows = session.ExecuteScalar("Select Sum("+ pvRow.Name+") from " + this.xpDataViewData.ViewName) ;
                    else
                        rows = session.ExecuteScalar("Select Count(*) from " + this.xpDataViewData.ViewName + " where " + pvRow.Name + " IS NOT NULL");
                    if (Convert.ToInt32(rows) == 0)
                    {
                        foreach (McGridColumn column in this.mcGridView1.Columns)
                        {
                            if (pvRow.Name == column.FieldName)
                            {
                                column.Visible = false;
                                break;
                            }

                        }
                        foreach (EditorRow vRow in this.vGridControl1.Rows)
                        {
                            if (vRow.Properties.FieldName == pvRow.Name)
                            {
                                vRow.Visible = false;
                                break;
                            }
                        }
                        foreach (PivotGridField field in this.pivotGridControl1.Fields)
                        {
                            if (field.Name.Contains(pvRow.Name))
                            {
                                field.Visible = false;
                                break;
                            }

                        }
                    }
                }

                this.mcGridView1.Invalidate();
                this.pivotGridControl1.Invalidate(true);
                this.vGridControl1.Invalidate(true);
            }
        }

        private void barEditItemReportName_EditValueChanged(object sender, EventArgs e)
        {
            BarEditItem rcvr = sender as BarEditItem;
            if (rcvr.EditValue != null)
            {
                object reportName = ReportName;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + this.xpDataViewData.ViewName + "\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ref reportName);
                if (reportName != null)
                {
                    this.ReportName = reportName.ToString().Trim();
                    this.ReportName = rcvr.EditValue.ToString();
                    //this.Text = this.ReportHeader;
                    // CurrentViewName = Convert.ToString(viewName);
                    // this.Text = Convert.ToString(viewName);
                    // this.ReportHeader = this.Text;
                    object viewType = null;
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", rcvr.EditValue.ToString(), Microsoft.Win32.RegistryValueKind.String);
                    //  RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ref viewType);
                    // if (viewType != null)
                    //   this.barEditItemViewType.EditValue = Convert.ToString(viewType);
                }
                else
                {
                    //string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views" + this.xpDataViewData.ViewName + "\\";
                    // RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "DefaultView", this.xpDataViewData.ViewName, Microsoft.Win32.RegistryValueKind.String);
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", rcvr.EditValue.ToString(), Microsoft.Win32.RegistryValueKind.String);
                }
            }
        }




      //  private XtraChart chart;
        private Series series;

        private void InitializeChart()
        {
            // Create a new instance of the XtraChart control
          //  chart = new XtraChart();

            // Create a new instance of the Series object and set its DataSource property to the XtraPivotGridControl
            series = new Series();
            series.DataSource = this.pivotGridControl1;

            // Set the DataAdapter property of the Series object to a new instance of the PivotGridDataAdapter
          //  series.DataAdapter = new PivotGridDataAdapter(pivotGridControl1);

            // Set the CrosshairEnabled property of the XtraChart control to true to enable crosshair support
           this.chartControl1.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.True;

            // Set the AxisX and AxisY properties of the XtraChart control to specify the labels for the chart axes
          //  this.chartControl1.AxisX.Title.Text = "X Axis Label";
          //  chart.AxisY.Title.Text = "Y Axis Label";

            // Add the series to the chart
            this.chartControl1.Series.Add(series);

            // Add the chart to your form or control
           // this.Controls.Add(chart);

            // Attach an event handler to the XtraPivotGridControl's DataSourceChanged event
            pivotGridControl1.DataSourceChanged += XtraPivotGridControl1_DataSourceChanged;
        }

        private void XtraPivotGridControl1_DataSourceChanged(object sender, EventArgs e)
        {
            // Update the DataSource property of the Series object to the new data source
            series.DataSource = pivotGridControl1;

            // Refresh the chart with the new data
         //  this.chartControl1.BindToData();
        }

        private void mcGridView1_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {

        }
    }
}
