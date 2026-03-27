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
using Enterprise.Types.Generated.XPO.Timekeeping;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo.DB;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlSections :Enterprise.Controls.DerivedClasses.McControl
    {      
        //private Enterprise.Controls.ServiceReferenceSection.SectionsRequest SectionsRequest;
        //private Enterprise.Controls.ServiceReferenceSection.SectionsResponse SectionsResponse;
        //private Enterprise.Controls.ServiceReferenceSection.SectionserviceClient Sectionservice = new Enterprise.Controls.ServiceReferenceSection.SectionserviceClient();
        public xctlSections()
        {
            InitializeComponent();
            session1 = new Session();
        }


        public delegate void OnSectionSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSectionSelectedEventHandler OnSectionSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSectionSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSectionSelectedEvent != null)
                OnSectionSelectedEvent(this, new EventArgs());
        }
  public delegate void OnSectionEditedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSectionEditedEventHandler OnSectionEditedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSectionEditedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSectionEditedEvent != null)
                OnSectionEditedEvent(this, new EventArgs());
        }
        public void FillSectionNames(bool IsActiveOnly=true)
        {
            //SectionsRequest = new Enterprise.Controls.ServiceReferenceSection.SectionsRequest();
            //SectionsRequest.Sorted =true;
            //SectionsResponse = Sectionservice.GetAllSection(SectionsRequest);
            XPCollection Sections = Section.GetAllSections(IsActiveOnly: IsActiveOnly, companyId: Globals.DefaultCompany.CompanyId);  // SectionsResponse.SectionList;
          if (Sections != null)
            {
                this.gridControl1.DataSource = Sections;
                if (Sections.Count == 1)
                {
                    this.SectionSelected = Sections[0] as Section;
                    RaiseOnSectionSelectedEvent();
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

        public Section SectionSelected
        {
            get;
            set;
        }

        public XPCollection<Section> SelectedSections
        {
            get;
            set;
        }
        public void GetSelectedSections()
        {
            if (this.IsInDesignMode())
                return; 

            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedSections == null)
                SelectedSections = new XPCollection<Section>(XpoDefault.Session, false);
            else
            {
                SelectedSections = null;
                SelectedSections = new XPCollection<Section>(XpoDefault.Session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                Enterprise.Types.GeneratedTypes.XPO.Section drv = gridView1.GetRow(selectedRows[i]) as Enterprise.Types.GeneratedTypes.XPO.Section;
                SelectedSections.Add(drv);
                drv = null;
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            SectionSelected = this.gridView1.GetFocusedRow() as Section;
            RaiseOnSectionSelectedEvent();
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
            RaiseOnSectionSelectedEvent();
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            rec1 = view.GetFocusedRow() as DataViewRecord;
            if (rec1 != null)
            {
              //  this.Sectionselected.PreparedBy = Convert.ToString(rec1["EmployeeName"]);
                //this.Sectionselected.PreparedByPosition = Convert.ToString(rec1["Designation"]);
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
           // this.Sectionselected.NotedBy = Convert.ToString(rec2["EmployeeName"]);
           // this.Sectionselected.NotedByPosition = Convert.ToString(rec2["Designation"]);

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

            SectionSelected = this.gridView1.GetRow(e.RowHandle) as Section;
            RaiseOnSectionSelectedEvent();

        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            SectionSelected = this.gridView1.GetRow(e.RowHandle) as Section;
            RaiseOnSectionSelectedEvent();
            
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {

        }

        private void xctlGridSections_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                FillSectionNames();
            }
        }
    }
}
