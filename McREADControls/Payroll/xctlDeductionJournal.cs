using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Xpo;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.Design.ParameterEditor;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;

namespace Enterprise.Controls.Payroll
{
    public partial class xctlDeductionsJournal : Enterprise.Controls.DerivedClasses.McControl
    {
        PrintingSystem printingSystem = new PrintingSystem();
        PrintableComponentLink printableComponentLink0 = new PrintableComponentLink();

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnExpandEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnExpandEventHandler OnExpandEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnExpandEvent()
        {
            // Raise the event by using the () operator.
            if (OnExpandEvent != null)
                OnExpandEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCollapseEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCollapseEventHandler OnCollapseEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCollapseEvent()
        {
            // Raise the event by using the () operator.
            if (OnCollapseEvent != null)
                OnCollapseEvent(this, new EventArgs());
        }

        public int EmployeeId { get; set; }
        public int Payroll_Id { get; set; }
        public string EmployeeName { get; set; }

        public string ReportHeader { get; set; }


        public string ReportName { get; set; }

        public xctlDeductionsJournal()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
            this.printingSystem.Links.AddRange(new object[] {
            this.printableComponentLink0});
          
        }

        public void LoadData()
        {
            if (Payroll_Id > 0)
            {
                this.xpDataViewDeductionsReflected.WhereClause = $"Payroll_ID={Payroll_Id}";
                this.xpDataViewDeductionsReflected.LoadData();
                this.mcPivotGridControlDeductionsJournal.RefreshData();


            }
        }

        public void RefreshProperties()
        {
             this.mcPivotGridControlDeductionsJournal.Fields.Clear();
            this.mcPivotGridControlDeductionsJournal.RetrieveFields();
        }

        DataViewRecord focusedRow;
           Deduction currentDeductionItem= null;
          private void iCollapse_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.iExpand.Enabled = true;
            this.iCollapse.Enabled = false;

            RaiseOnCollapseEvent();
        }

        private void iExpand_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.iExpand.Enabled = false;
            this.iCollapse.Enabled = true;

            RaiseOnExpandEvent();
        }
        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            if (this.xpDataViewDeductionsReflected.ViewName != null)
            {
                object viewTitle = null;
                object reportName = null;
                string strKey = $"Software\\McREAD\\{Application.ProductName}\\Data\\Views\\{frmName}\\{xpDataViewDeductionsReflected.ViewName}\\";
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ref reportName);
                if (reportName != null)
                    ReportName = reportName.ToString();
                else
                    ReportName = frmName;
                RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", ref viewTitle);
                if (viewTitle != null)
                {
                    ReportHeader = viewTitle.ToString();
                    //CurrentViewName = Convert.ToString(parentName);
                    object viewType = null;
                    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType", ref viewType);
                   
                }
            }


            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.mcPivotGridControlDeductionsJournal.RestoreLayoutFromXML(name:frmName,IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            if (xpDataViewDeductionsReflected.ViewName != null)
            {
                object viewTitle = null;
                string strKey = $"Software\\McREAD\\{Application.ProductName}\\Data\\Views\\{frmName}\\{xpDataViewDeductionsReflected.ViewName}\\";
             
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ReportName", ReportName == null ? this.xpDataViewDeductionsReflected.ViewName : ReportName, Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewType",  "P" , Microsoft.Win32.RegistryValueKind.String);
                RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "ViewTitle", this.ReportHeader, Microsoft.Win32.RegistryValueKind.String);

                //if (ReportName != null)
                //    frmName = ReportName;

            }
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.mcPivotGridControlDeductionsJournal.SaveLayoutToXML(name:frmName,IsSaveToCommon: IsSaveToCommon);

        }

        private void iPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            // Verify that the Pivot Grid Control can be printed.
            if (!this.mcPivotGridControlDeductionsJournal.IsPrintingAvailable)
            {
                MessageBox.Show("Missing DevExpress.XtraPrinting library", "Error");
                return;
            }
            //mcPivotGridControlDeductionsJournal.ShowPrintPreview();
            UserLookAndFeel usr = new UserLookAndFeel(this);

            printableComponentLink0.Component = this.mcPivotGridControlDeductionsJournal;
            printableComponentLink0.CreateDocument();
            printableComponentLink0.ShowRibbonPreview(usr);


        }
    }
}
