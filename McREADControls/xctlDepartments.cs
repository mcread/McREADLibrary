using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo.DB;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlDepartments :Enterprise.Controls.DerivedClasses.McControl
    {      
        //private Enterprise.Controls.ServiceReferenceDepartment.DepartmentsRequest officesRequest;
        //private Enterprise.Controls.ServiceReferenceDepartment.DepartmentsResponse officesResponse;
        //private Enterprise.Controls.ServiceReferenceDepartment.DepartmentServiceClient officeService = new Enterprise.Controls.ServiceReferenceDepartment.DepartmentServiceClient();
        public xctlDepartments()
        {
            InitializeComponent();
            session1 = new Session();

        }


        public delegate void OnDepartmentSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDepartmentSelectedEventHandler OnDepartmentSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDepartmentSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDepartmentSelectedEvent != null)
                OnDepartmentSelectedEvent(this, new EventArgs());
        }
  public delegate void OnDepartmentEditedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDepartmentEditedEventHandler OnDepartmentEditedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDepartmentEditedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDepartmentEditedEvent != null)
                OnDepartmentEditedEvent(this, new EventArgs());
        }
        public void FillDepartmentNames(bool IsActiveOnly=true, bool VisibleOnly= true)
        {
            //officesRequest = new Enterprise.Controls.ServiceReferenceDepartment.DepartmentsRequest();
            //officesRequest.Sorted =true;
            //officesResponse = officeService.GetAllDepartment(officesRequest);
            XPCollection departments = Department.GetAllDepartments(IsActiveOnly: IsActiveOnly, companyId: Globals.DefaultCompany.CompanyId);  // officesResponse.DepartmentList;
            if (departments != null)
            {
                this.gridControl1.DataSource = departments;
                if (departments.Count == 1)
                {
                    this.DepartmentSelected = departments[0] as Department;
                    RaiseOnDepartmentSelectedEvent();
                }
            }
        }
        public void LoadEmployees()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataView1) + " FROM EmployeeView ";                

                SelectedData Personnels = new Session().ExecuteQuery(strSQL);
                this.xpDataView1.LoadData(Personnels);
            }
        }

        public Enterprise.Types.GeneratedTypes.XPO.Department DepartmentSelected
        {
            get;
            set;
        }

        public XPCollection<Department> SelectedDepartments
        {
            get;
            set;
        }
        public void GetSelectedDepartments()
        {

            if (this.IsInDesignMode())
                return; 
            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedDepartments == null)
                SelectedDepartments = new XPCollection<Department>(XpoDefault.Session, false);
            else
            {
                SelectedDepartments = null;
                SelectedDepartments = new XPCollection<Department>(XpoDefault.Session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                Department drv = gridView1.GetRow(selectedRows[i]) as Department;
                SelectedDepartments.Add(drv);
                drv = null;
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DepartmentSelected = this.gridView1.GetFocusedRow() as Department;
            RaiseOnDepartmentSelectedEvent();
        }

        public void RestoreLayout()
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.gridView1);
        }
    public void RestoreLayout(string parentName, bool isRestoreFromCommon = false)
        {
            this.gridView1.RestoreLayout(parentName.Trim(), IsRestoreFromCommon: isRestoreFromCommon);
        }
        public void DeleteLayout()
        {
            McREAD.Utilities.CFunctions.DeleteLayoutFromXML(this.Name, this.gridView1);
        }
        public void SaveLayout(string formName, bool isSaveToCommon = false)
        {
            this.gridView1.SaveLayout(formName, IsSaveToCommon: isSaveToCommon);
        }
   public void SaveLayout(string parentName)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(parentName.Trim()+this.Name, this.gridView1);
        }
        public void RestoreAppearanceLayout()
        {
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.Name, this.gridView1);
        }

        public void SavePrintAppearance()
        {
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(this.Name, this.gridView1);

        }
        public void RestorePrintAppearance()
        {
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(this.Name, this.gridView1);

        }
        public void RestoreDefaultLayout()
        {
            this.gridView1.ResetGridView();
        }
        public void SaveAppearanceLayout()
        {
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, this.gridView1);
        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            RaiseOnDepartmentSelectedEvent();
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            rec1 = view.GetFocusedRow() as DataViewRecord;
            if (rec1 != null)
            {
              //  this.DepartmentSelected.PreparedBy = Convert.ToString(rec1["EmployeeName"]);
               // this.DepartmentSelected.PreparedByPosition = Convert.ToString(rec1["Designation"]);
            }
        }

        private void repositoryItemSearchLookUpEdit1_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit2_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit1_Popup(object sender, EventArgs e)
        {
            //repositoryItemSearchLookUpEdit1.SaveGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEdit2_Popup(object sender, EventArgs e)
        {
           // repositoryItemSearchLookUpEdit2.RestoreGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEdit2_EditValueChanged(object sender, EventArgs e)
        {
           // this.DepartmentSelected.NotedBy = Convert.ToString(rec2["EmployeeName"]);
          //  this.DepartmentSelected.NotedByPosition = Convert.ToString(rec2["Designation"]);

        }
        public DataViewRecord rec1;
        private void repositoryItemSearchLookUpEdit1View_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            rec1 = repositoryItemSearchLookUpEdit1View.GetFocusedRow() as DataViewRecord;
        }
        public DataViewRecord rec2;
        private void repositoryItemSearchLookUpEdit2View_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            rec2 = repositoryItemSearchLookUpEdit2View.GetFocusedRow() as DataViewRecord;

        }

        private void gridView1_RowClick(object sender, RowClickEventArgs e)
        {

            DepartmentSelected = this.gridView1.GetRow(e.RowHandle) as Department;
            RaiseOnDepartmentSelectedEvent();

        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            DepartmentSelected = this.gridView1.GetRow(e.RowHandle) as Department;
            RaiseOnDepartmentSelectedEvent();
            
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {

        }

        private void xctlGridDepartments_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                FillDepartmentNames();
            }
        }
    }
}
