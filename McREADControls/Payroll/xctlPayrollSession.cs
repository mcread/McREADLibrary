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
using DevExpress.XtraCharts.Native;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using Enterprise.Types.Generated.XPO.Timekeeping;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;

namespace Enterprise.Controls.Payroll
{
    public partial class xctlPayrollSession : Enterprise.Controls.DerivedClasses.McControl
    {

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


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnFocusedRowChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnFocusedRowChangedEventHandler OnFocusedRowChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnFocusedRowChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnFocusedRowChangedEvent != null)
                OnFocusedRowChangedEvent(this, new EventArgs());
        }

        public int EmployeeId { get; set; }
        public int Payroll_Id { get; set; }
        public string EmployeeName { get; set; }

        public xctlPayrollSession()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
        }

        public void LoadData()
        {
            this.xpDataViewPayrollSessions.WhereClause = $"Payroll_Id={Payroll_Id}";
            this.xpDataViewPayrollSessions.LoadData();
        }

        private void iNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            //Payroll.xdlgManhourEntry dlg = new Payroll.xdlgManhourEntry();
            //dlg.EmployeeId = EmployeeId;
            //dlg.Payroll_Id = Payroll_Id;
            //dlg.EmployeeName = EmployeeName;

            //if (focusedRow != null)
            //{
            //    dlg.Income_Id = focusedRow["Income_Id"].ToString();
            //}

            //dlg.ShowDialog();
        }



        public DataViewRecord focusedPayrollSession;
        private void mcGridViewPayrollSession_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            focusedPayrollSession = mcGridViewPayrollSession.GetFocusedRow() as DataViewRecord;

            if (focusedPayrollSession != null)
            {
                iEdit.Enabled = true;
                iRemove.Enabled = true;
                RaiseOnFocusedRowChangedEvent();
            }
            else
            {
                iEdit.Enabled = false;
                iRemove.Enabled = false;
            }

        }

        public PayrollSession currentPayrollSessionItem = null;
        private void iEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            currentPayrollSessionItem = PayrollSession.GetByPayrollId(id: Convert.ToInt32(focusedPayrollSession["Payroll_Id"]), session: new Session());
            if (currentPayrollSessionItem != null)
            {
                //Payroll.xctlPayrollSessionxdlgManhourEntry dlg = new Payroll.xdlgManhourEntry();
                //dlg.EmployeeId = EmployeeId;
                //dlg.Payroll_Id = Payroll_Id;
                //dlg.EmployeeName = EmployeeName;
                //dlg.Income_Id = focusedRow["Income_Id"].ToString();

                //dlg.SetControlValues(EmployeeName, currentPayrollSessionItem);
                //dlg.ShowDialog();
            }
        }

        private void iRemove_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            currentPayrollSessionItem = PayrollSession.GetByPayrollId(id: Convert.ToInt32(focusedPayrollSession["Payroll_Id"]), session: new Session());
            if (currentPayrollSessionItem != null)
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    currentPayrollSessionItem.Delete();
                    // currentIncomeItem.Save();
                    currentPayrollSessionItem.Session.PurgeDeletedObjects();
                    LoadData();
                }
            }
        }

        private void iStopResume_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //currentPayrollSessionItem = PayrollSession.GetByEmployeeIdAndPayrollIdAndIncomeId(employee_Id: EmployeeId, incomeId: focusedRow["Income_Id"].ToString(), payroll_Id: Convert.ToInt32(focusedRow["Payroll_Id"]), session: new Session());
            //if (currentPayrollSessionItem != null)
            //{
            //    string message = currentPayrollSessionItem.IsSuspended ? "Resume" : "Suspend";
            //    if (MessageBox.Show($"Are you sure you want to {message} this record?", $"{message} Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        if (currentPayrollSessionItem.IsSuspended)
            //        {
            //            currentPayrollSessionItem.IsSuspended = false;
            //        }
            //        else
            //        {
            //            currentPayrollSessionItem.IsSuspended = true;
            //        }
            //        currentPayrollSessionItem.Save();
            //        currentPayrollSessionItem.Reload();
            //        LoadData();
            //    }
            //}
        }

        private void iExpand_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.iExpand.Enabled = false;
            this.iCollapse.Enabled = true;

            RaiseOnExpandEvent();
        }

        private void iCollapse_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.iExpand.Enabled = true;
            this.iCollapse.Enabled = false;

            RaiseOnCollapseEvent();
        }


        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.mcGridViewPayrollSession.RestoreLayout(parentName: frmName, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.mcGridViewPayrollSession.SaveLayout(parentName: frmName, IsSaveToCommon: IsSaveToCommon);

        }

        private void iImportManhours_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            //ManhourOutput manhoursOutput = 
        }
    }
}
