//using CrystalDecisions.ReportAppServer;
using DevExpress.CodeParser;
using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.Xpo;
using DevExpress.XtraBars;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraTreeList.Data;
using DevExpress.XtraVerticalGrid.Rows;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using McREAD.Utilities.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.ServiceModel.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using XmlElement = System.Xml.XmlElement;
using XmlNode = System.Xml.XmlNode;

namespace Enterprise.Controls
{
    public partial class xctlDataBrowser : Enterprise.Controls.DerivedClasses.McControl
    {

        public string ViewType
        {
            get;
            set;
        }

        public string ReportHeader
        {
            get;
            set;
        }
        public string ViewName
        {
            get;
            set;
        }

        public string ReportName
        {
            get;
            set;
        }

        public xctlDataBrowser()
        {
            InitializeComponent();
        }

        private void gridViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewType = "G";
            SelectViewType(ViewType);
        }

        private void pivotGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewType = "P";
            SelectViewType(ViewType);

        }

        private void verticalGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewType = "V";
            SelectViewType(ViewType);


        }

        private void chartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewType = "C";
            SelectViewType(ViewType);

        }

        private void dataSourceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        public void RestoreLayoutFromXML(string parentName, bool IsRestoreFromCommon = false, string folderPath = "", string filePath = "")
        {
            ParentFormName = parentName;
        if (xpDataViewData.ViewName != null)
            {
                object viewTitle = null;
                object reportName = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + ParentFormName + this.Name + "\\" + xpDataViewData.ViewName + "\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ref reportName);
                if (reportName!=null)
                    ReportName=reportName.ToString();
                else
                    ReportName=this.Name;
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
            
            McREAD.Utilities.RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.mcGridView1.RestoreLayout(parentName: parentName+this.ReportName, IsRestoreFromCommon: IsRestoreFromCommon, RootFolder: folderPath, FilePath: filePath);
          //  McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentName, ref this.splitContainerControlRoot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
         //   McREAD.Utilities.CFunctions.RestoreLayoutFromXML(parentName, ref this.splitContainerControlPivot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            this.pivotGridControl1.RestoreLayoutFromXML(parentName+this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.vGridControl1.RestoreLayoutFromXML(parentName+this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.chartControl1.RestoreLayoutFromXML(parentName+this.ReportName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
         
        }

        public void SaveChartLayout()
        {
            this.chartControl1.SaveLayoutToXML(ParentFormName+this.Name.ToString() + this.xpDataViewData.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void ResetChartLayout()
        {

        }

        public void LoadChartLayout()
        {
            this.chartControl1.RestoreLayoutFromXML(ParentFormName+this.Name.ToString() + this.xpDataViewData.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void SaveLayoutToXML(string viewName, bool IsSaveToCommon = false, string folderPath = "")
        {
            McREAD.Utilities.RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.mcGridView1.SaveLayout(IsSaveToCommon: IsSaveToCommon, name: ParentFormName+viewName, folderPath: folderPath);
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(viewName, this.splitContainerControlRoot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          //  McREAD.Utilities.CFunctions.SaveLayoutToXML(viewName, this.splitContainerControlPivot, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.pivotGridControl1.OptionsView.ShowFilterHeaders = false;
            this.pivotGridControl1.OptionsView.ShowDataHeaders = false;
            this.pivotGridControl1.OptionsView.ShowColumnHeaders = false;
            this.pivotGridControl1.OptionsView.ShowRowHeaders = true;

            this.pivotGridControl1.SaveLayoutToXML(ParentFormName+viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.vGridControl1.SaveLayoutToXML(ParentFormName+viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            this.chartControl1.SaveLayoutToXML(ParentFormName + viewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (xpDataViewData.ViewName != null)
            {
                object viewTitle = null;
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + xpDataViewData.ViewName + "\\";
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ReportName == null ? this.xpDataViewData.ViewName : ReportName, Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ViewType == null ? "G" : ViewType, Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", this.ReportHeader, Microsoft.Win32.RegistryValueKind.String);
            }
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
                        break;
                    case "V":
                     
                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        splitContainerControlGrid.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        break;
                    case "P":
                        
                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        splitContainerControlPivot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        break;
                    case "C":
                        this.chartControl1.RefreshData();
                        
                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        splitContainerControlPivot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel2;
                        break;

                    default:
                        
                        splitContainerControlRoot.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        splitContainerControlGrid.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Panel1;
                        break;

                }

            }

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
                        rows = session.ExecuteScalar("Select Sum(" + pvRow.Name + ") from " + this.xpDataViewData.ViewName);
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



        public void LoadXpDataViewData(string ViewName = "", bool IsLoadProperties = false)
        {
            //if (string.IsNullOrEmpty(ViewName))
            //{
            //    object parentName = null;
            //    string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Data\\Views\\" + this.Name + "\\" + parentName + "";
            //    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTtile", ref parentName);
            //    if (parentName != null)
            //    {
            //        ViewName = Convert.ToString(parentName);
            //        CurrentViewName = Convert.ToString(parentName);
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

            //XmlDocument xmlDoc2 = null;
            //XmlElement poElement = null;
            //bool IsXMLExist = false;
            //string fileName = Application.UserAppDataPath + "\\CustomReportsDefs" + ".xml";
            //if (poElement == null)
            //    poElement = xmlDoc.CreateElement(string.Empty, "Reports", string.Empty);
            //else
            //{
            //    var match1 = xmlDoc.SelectSingleNode("/Reports/Report[@ReportName='" + ReportName+ "']");
            //    if (match1 == null)
            //    {
            //        poElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
            //    }
            //}

            //poElement.SetAttribute("PurchaseOrderId", Convert.ToString(purchaseOrderId));
            //if (rootElement != null)
            //    rootElement.AppendChild(poElement);

            //if (File.Exists(fileName))
            //{
            //    // FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //    xmlDoc2 = new XmlDocument();
            //    xmlDoc2.Load(fileName);
            //    IsXMLExist = true;
            //}

            //XmlNode match = null;
            //if (xmlDoc2 != null)
            //    match = xmlDoc2.SelectSingleNode("/SerialNumbers/PurchaseOrder/PurchaseOrderDetails[@PurchaseOrderStockId='" + dr["PurchaseOrderStockId"].ToString() + "']");
            //if (match != null)
            //{
            //    var sn = match.Attributes["SerialNumbers"].Value;
            //    string[] cnt = sn.Split(',');
            //    dr["SerialNumbers"] = sn;
            //    if (cnt.Length > 0)
            //        dr["Quantity"] = cnt.Length;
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

              //  this.ribbonPageGroupPeriodCovered.Visible = false;
              //  this.ribbonPageGroupBranchSelection.Visible = false;


               LoadViewData(ref this.xpDataViewData, strSQL);

               // IsRefreshed = true;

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




             //   this.iRestoreLayout.PerformClick();

                if (IsLoadProperties)
                    this.HideEmptyColumns();

                //if (FormName != null)
                //    this.RestoreLayout(parentName: FormName + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""));
                //else
                //    this.RestoreLayout(parentName: this.Name + (this.xpDataViewData.ViewName != null ? this.xpDataViewData.ViewName : ""));

              //  this.ribbonPageGroupPeriodCovered.Visible = false;
              //  this.ribbonPageGroupBranchSelection.Visible = false;

                if (this.DateColumn == null)
                    this.DateColumn = "TransactionDate";

                foreach (DataViewProperty prop in this.xpDataViewData.Properties)
                {
                  //  if (prop.Name == base.DateColumn)
                  //      this.ribbonPageGroupPeriodCovered.Visible = true;
                    // if (prop.Name == "HostBranchId")
                    //     this.ribbonPageGroupBranchSelection.Visible = true;

                }
            }
        }

        private void toolStripMenuItemReportHeader_Click(object sender, EventArgs e)
        {
            string reportTitle = ReportHeader;
            FormHelper.InputBox("Enter report heading", "Report Heading", ref reportTitle);
            ReportHeader = reportTitle;

        }

        System.Xml.XmlDocument xmlDoc = null;
        System.Xml.XmlElement rootElement = null;
        FileStream fs = null;
        public string filename = Application.UserAppDataPath.ToString() + "\\CustomReportsDefs" + ".xml";
        XmlElement reportElement = null;
        private void xctlDataBrowser_Load(object sender, EventArgs e)
        {

            this.xpDataViewData.ViewName = this.ViewName;
            xmlDoc = new System.Xml.XmlDocument();
            // fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            //    xmlDoc.Save(WRITER);
            //    WRITER.Close();
            FileStream writerStream = null;
            System.Xml.XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement root = xmlDoc.DocumentElement;
            xmlDoc.InsertBefore(xmlDeclaration, root);
            XmlElement rootElement = xmlDoc.CreateElement(string.Empty, "Reports", string.Empty);
            if (reportElement != null)
                rootElement.AppendChild(reportElement);

            this.RestoreLayout(this.ParentFormName);

            this.LoadXpDataViewData(this.xpDataViewData.ViewName, IsLoadProperties:  true);
        }


        private void CreateUpdateReport(string ReportTitle)
        {
            FileStream fs = null;
            bool IsXMLExist = false;
            string fileName = Application.UserAppDataPath + "\\CustomReportDefs" + ".xml";

            if (rootElement == null)
                rootElement = xmlDoc.CreateElement(string.Empty, "Reports", string.Empty);
            else
            {
                fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlDoc = new XmlDocument();
                xmlDoc.Load(fs);
                rootElement = xmlDoc.GetElementById("ViewName");
                //fs.Close();
                IsXMLExist = true;
            }

            //if (!Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])))
            //{
            //    var poId = dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"]);
                XmlElement level1 = null;

                if (IsXMLExist)
                {
                level1 = xmlDoc.GetElementById("PurchaseOrder");
                //level1.GetAttribute("PurchaseOrderStockId");
                XmlNode match = xmlDoc.SelectSingleNode("/Reports/ViewName/PurchaseOrder[@PurchaseOrderStockId='" + "test"+ "']");
                if (match != null)
                {
                    xmlDoc.DocumentElement.RemoveChild(match);// xmlDoc.DocumentElement.ChildNodes[1]);                                  
                    FileStream WRITER = new FileStream(fileName, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
                    xmlDoc.Save(WRITER);
                    WRITER.Close();
                }
            }
                // else
                if (reportElement == null)
                {
                    reportElement = this.xmlDoc.CreateElement(string.Empty, "NonPOReceiving", string.Empty);
                    //reportElement.SetAttribute("ProviderId", Convert.ToString(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])));
                    rootElement.AppendChild(reportElement);
                }

                if (level1 == null)
                    level1 = this.xmlDoc.CreateElement(string.Empty, "ReportDetails", string.Empty);
                //   level1 = xmlDoc.GetElementById("PurchaseOrder");

                level1.SetAttribute("ViewName", Convert.ToString("test"));
                level1.SetAttribute("ViewType", Convert.ToString(ViewType));
                level1.SetAttribute("Title", Convert.ToString("Test Title"));
                //level1.SetAttribute("UserId", Convert.ToString(dwEnrollNumber));
                //level1.SetAttribute("Time", timeStr);
                //level1.SetAttribute("Position", Convert.ToString(entryCount));
                //level1.SetAttribute("IsAttendance", isAttendanceOnly.ToYesNoString());

                reportElement.AppendChild(level1);
                rootElement.AppendChild(reportElement);
                xmlDoc.AppendChild(rootElement);
                xmlDoc.Save(filename);
          //  }



        }

        private void reportNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string reportName = ReportName;
            FormHelper.InputBox("Enter report heading", "Report Heading", ref reportName);
            ReportName = reportName;

        }
    }
}
