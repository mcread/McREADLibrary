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
    public partial class xctlDivisions :Enterprise.Controls.DerivedClasses.McControl
    {      
        //private Enterprise.Controls.ServiceReferenceDivision.DivisionsRequest officesRequest;
        //private Enterprise.Controls.ServiceReferenceDivision.DivisionsResponse officesResponse;
        //private Enterprise.Controls.ServiceReferenceDivision.DivisionServiceClient officeService = new Enterprise.Controls.ServiceReferenceDivision.DivisionServiceClient();
        public xctlDivisions()
        {
            InitializeComponent();
            session1 = new Session();
        }


        public delegate void OnDivisionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDivisionSelectedEventHandler OnDivisionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDivisionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDivisionSelectedEvent != null)
                OnDivisionSelectedEvent(this, new EventArgs());
        }
  public delegate void OnDivisionEditedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDivisionEditedEventHandler OnDivisionEditedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDivisionEditedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDivisionEditedEvent != null)
                OnDivisionEditedEvent(this, new EventArgs());
        }
        public void FillDivisionNames(bool IsActiveOnly=true)
        {
            //officesRequest = new Enterprise.Controls.ServiceReferenceDivision.DivisionsRequest();
            //officesRequest.Sorted =true;
            //officesResponse = officeService.GetAllDivision(officesRequest);
            XPCollection divisions = Division.GetAllDivisions(Globals.DefaultCompany.CompanyId,IsActiveOnly: IsActiveOnly);  // officesResponse.DivisionList;
            if (divisions != null)
            {
                this.gridControl1.DataSource = divisions;
                if (divisions.Count == 1)
                {
                    this.DivisionSelected = divisions[0] as Division;
                    RaiseOnDivisionSelectedEvent();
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

        public Enterprise.Types.GeneratedTypes.XPO.Division DivisionSelected
        {
            get;
            set;
        }

        public XPCollection<Division> SelectedDivisions
        {
            get;
            set;
        }
        public void GetSelectedDivisions()
        {
            if (this.IsInDesignMode()) {
                return;
            }
            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedDivisions == null)
                SelectedDivisions = new XPCollection<Division>(XpoDefault.Session, false);
            else
            {
                SelectedDivisions = null;
                SelectedDivisions = new XPCollection<Division>(XpoDefault.Session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                Division drv = gridView1.GetRow(selectedRows[i]) as Division;
                SelectedDivisions.Add(drv);
                drv = null;
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DivisionSelected = this.gridView1.GetFocusedRow() as Division;
            RaiseOnDivisionSelectedEvent();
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
            RaiseOnDivisionSelectedEvent();
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            rec1 = view.GetFocusedRow() as DataViewRecord;
            if (rec1 != null)
            {
              // this.DivisionSelected.PreparedBy = Convert.ToString(rec1["EmployeeName"]);
               // this.DivisionSelected.PreparedByPosition = Convert.ToString(rec1["Designation"]);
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
          //  this.DivisionSelected.NotedBy = Convert.ToString(rec2["EmployeeName"]);
          //  this.DivisionSelected.NotedByPosition = Convert.ToString(rec2["Designation"]);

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

            DivisionSelected = this.gridView1.GetRow(e.RowHandle) as Division;
            RaiseOnDivisionSelectedEvent();

        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            DivisionSelected = this.gridView1.GetRow(e.RowHandle) as Division;
            RaiseOnDivisionSelectedEvent();
            
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {

        }

        private void xctlGridDivisions_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                FillDivisionNames();
            }
        }
    }
}
