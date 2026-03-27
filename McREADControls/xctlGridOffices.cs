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
using DevExpress.Xpo.DB;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlGridOffices :Enterprise.Controls.DerivedClasses.McControl
    {      
        //private Enterprise.Controls.ServiceReferenceOffice.OfficesRequest officesRequest;
        //private Enterprise.Controls.ServiceReferenceOffice.OfficesResponse officesResponse;
        //private Enterprise.Controls.ServiceReferenceOffice.OfficeServiceClient officeService = new Enterprise.Controls.ServiceReferenceOffice.OfficeServiceClient();
        public xctlGridOffices()
        {
            InitializeComponent();
            session1 = new Session();
        }


        public delegate void OnOfficeSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnOfficeSelectedEventHandler OnOfficeSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnOfficeSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnOfficeSelectedEvent != null)
                OnOfficeSelectedEvent(this, new EventArgs());
        }
  public delegate void OnOfficeEditedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnOfficeEditedEventHandler OnOfficeEditedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnOfficeEditedEvent()
        {
            // Raise the event by using the () operator.
            if (OnOfficeEditedEvent != null)
                OnOfficeEditedEvent(this, new EventArgs());
        }
        public void FillOfficeNames(bool? IsActiveOnly=true, bool VisibleOnly= true)
        {
            //officesRequest = new Enterprise.Controls.ServiceReferenceOffice.OfficesRequest();
            //officesRequest.Sorted =true;
            //officesResponse = officeService.GetAllOffice(officesRequest);
            XPCollection offices = Enterprise.Types.Generated.XPO.Timekeeping.Office_tk.GetAllOffices(IsActiveOnly: IsActiveOnly, VisibleOnly: VisibleOnly);  // officesResponse.OfficeList;
            if (offices != null)
            {
                this.gridControl1.DataSource = offices;
                if (offices.Count == 1)
                {
                    this.OfficeSelected = offices[0] as Office_tk;
                    RaiseOnOfficeSelectedEvent();
                }
            }
        }
        public void LoadOffices()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewOffice) + " FROM Office ";                

                SelectedData officesData = new Session().ExecuteQuery(strSQL);
                this.xpDataViewOffice.LoadData(officesData);
            }
        }

        public Enterprise.Types.Generated.XPO.Timekeeping.Office_tk OfficeSelected
        {
            get;
            set;
        }

        public XPCollection<Office_tk> SelectedOffices
        {
            get;
            set;
        }
        public void GetSelectedOffices(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if (this.IsInDesignMode()) {
                return;
            }
            int[] selectedRows = this.gridView1.GetSelectedRows();
            if (SelectedOffices == null)
                SelectedOffices = new XPCollection<Office_tk>(session, false);
            else
            {
                SelectedOffices = null;
                SelectedOffices = new XPCollection<Office_tk>(session, false);
            }
            for (int i = 0; i < selectedRows.Length; i++)
            {
                Enterprise.Types.Generated.XPO.Timekeeping.Office_tk drv = gridView1.GetRow(selectedRows[i]) as Enterprise.Types.Generated.XPO.Timekeeping.Office_tk;
                SelectedOffices.Add(drv);
                drv = null;
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            OfficeSelected = this.gridView1.GetFocusedRow() as Enterprise.Types.Generated.XPO.Timekeeping.Office_tk;
            RaiseOnOfficeSelectedEvent();
        }

        public void RestoreLayout()
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.gridView1);
        }
        public new void SaveLayout(string formName, bool isSaveToCommon = false)
        {
            this.gridView1.SaveLayout(parentName:formName + this.Name, IsSaveToCommon: isSaveToCommon);
        }

        public new void RestoreLayout(string formName, bool isRestoreFromCommon = false)
        {
            this.gridView1.RestoreLayout(parentName:formName + this.Name, IsRestoreFromCommon: isRestoreFromCommon);
        }
    
        public void DeleteLayout()
        {
            McREAD.Utilities.CFunctions.DeleteLayoutFromXML(this.Name, this.gridView1);
        }
    
      
   
        public void RestoreDefaultLayout()
        {
            this.gridView1.ResetGridView();
        }
  

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            RaiseOnOfficeSelectedEvent();
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            rec1 = view.GetFocusedRow() as DataViewRecord;
            if (rec1 != null)
            {
                this.OfficeSelected.PreparedBy = Convert.ToString(rec1["EmployeeName"]);
                this.OfficeSelected.PreparedByPosition = Convert.ToString(rec1["Designation"]);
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
            this.OfficeSelected.NotedBy = Convert.ToString(rec2["EmployeeName"]);
            this.OfficeSelected.NotedByPosition = Convert.ToString(rec2["Designation"]);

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

            OfficeSelected = this.gridView1.GetRow(e.RowHandle) as Enterprise.Types.Generated.XPO.Timekeeping.Office_tk;
            RaiseOnOfficeSelectedEvent();

        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            OfficeSelected = this.gridView1.GetRow(e.RowHandle) as Enterprise.Types.Generated.XPO.Timekeeping.Office_tk;
            RaiseOnOfficeSelectedEvent();
            
        }

        private void gridControl1_Load(object sender, EventArgs e)
        {

        }

        private void xctlGridOffices_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                FillOfficeNames();
            }
        }
    }
}
