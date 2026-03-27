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
    public partial class xctlBranches :Enterprise.Controls.DerivedClasses.McControl
    {      
        //private Enterprise.Controls.ServiceReferenceBranch.BranchRequest officesRequest;
        //private Enterprise.Controls.ServiceReferenceBranch.BranchResponse officesResponse;
        //private Enterprise.Controls.ServiceReferenceBranch.BrancherviceClient officeService = new Enterprise.Controls.ServiceReferenceBranch.BrancherviceClient();
        public xctlBranches()
        {
            InitializeComponent();
            session1 = new Session();

        }


        public delegate void OnBranchelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnBranchelectedEventHandler OnBranchelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBranchelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBranchelectedEvent != null)
                OnBranchelectedEvent(this, new EventArgs());
        }
  public delegate void OnBranchEditedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnBranchEditedEventHandler OnBranchEditedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnBranchEditedEvent()
        {
            // Raise the event by using the () operator.
            if (OnBranchEditedEvent != null)
                OnBranchEditedEvent(this, new EventArgs());
        }
        public void FillBranchNames(bool IsActiveOnly=true)
        {
            //officesRequest = new Enterprise.Controls.ServiceReferenceBranch.BranchRequest();
            //officesRequest.Sorted =true;
            //officesResponse = officeService.GetAllBranch(officesRequest);
            XPCollection branches = Branch.GetOfficeBranches();// (Globals.DefaultCompany.CompanyId,IsActiveOnly: IsActiveOnly);  // officesResponse.BranchList;
            if (branches != null)
            {
                this.gridControl1.DataSource = branches;
                if (branches.Count == 1)
                {
                    this.BranchSelected = branches[0] as Branch;
                    RaiseOnBranchelectedEvent();
                }
            }
        }
    
        public Enterprise.Types.GeneratedTypes.XPO.Branch BranchSelected
        {
            get;
            set;
        }

        public XPCollection<Branch> SelectedBranch
        {
            get;
            set;
        }
        public void GetSelectedBranch()
        {
            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedBranch == null)
                SelectedBranch = new XPCollection<Branch>(XpoDefault.Session, false);
            else
            {
                SelectedBranch = null;
                SelectedBranch = new XPCollection<Branch>(XpoDefault.Session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                Branch drv = gridView1.GetRow(selectedRows[i]) as Branch;
                SelectedBranch.Add(drv);
                drv = null;
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            BranchSelected = this.gridView1.GetFocusedRow() as Branch;
            RaiseOnBranchelectedEvent();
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
            RaiseOnBranchelectedEvent();
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            rec1 = view.GetFocusedRow() as DataViewRecord;
            if (rec1 != null)
            {
              // this.Branchelected.PreparedBy = Convert.ToString(rec1["EmployeeName"]);
               // this.Branchelected.PreparedByPosition = Convert.ToString(rec1["Designation"]);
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
          //  this.Branchelected.NotedBy = Convert.ToString(rec2["EmployeeName"]);
          //  this.Branchelected.NotedByPosition = Convert.ToString(rec2["Designation"]);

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

            BranchSelected = this.gridView1.GetRow(e.RowHandle) as Branch;
            RaiseOnBranchelectedEvent();

        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            BranchSelected = this.gridView1.GetRow(e.RowHandle) as Branch;
            RaiseOnBranchelectedEvent();
            
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {

        }

        private void xctlGridBranches_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                FillBranchNames();
            }
        }
    }
}
