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
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;

namespace Enterprise.Controls.Payroll
{
    public partial class xctlDeductions : Enterprise.Controls.DerivedClasses.McControl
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

        public int EmployeeId { get; set; }
        public int Payroll_Id { get; set; }
        public string EmployeeName { get; set; }

        public xctlDeductions()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
        }

        public void LoadData()
        {
            this.xpDataViewDeductions.WhereClause = $"Employee_Id={EmployeeId}";
            this.xpDataViewDeductions.LoadData();
        }

        private void iNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            Payroll.xdlgDeductionEntry dlg = new Payroll.xdlgDeductionEntry();
            dlg.EmployeeId = EmployeeId;
            dlg.Payroll_Id = Payroll_Id;
            dlg.EmployeeName = EmployeeName;

            if (focusedRow != null)
            {
                dlg.Deduction_Id = focusedRow["Deduction_Id"].ToString();
            }
         
            dlg.ShowDialog();
        }

        DataViewRecord focusedRow;
        private void mcGridViewDeductions_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            focusedRow = mcGridViewDeductions.GetFocusedRow() as DataViewRecord;
            if (focusedRow != null)
            {
                iEdit.Enabled = true;
                iRemove.Enabled = true;
            }
            else
            {
                iEdit.Enabled = false;
                iRemove.Enabled = false;
            }

        }

        Deduction currentDeductionItem= null;
        private void iEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            currentDeductionItem = Deduction.GetByCompoundKey(EmployeeId, focusedRow["Deduction_Id"].ToString(), new Session());
            if (currentDeductionItem != null)
            {
                Payroll.xdlgDeductionEntry dlg = new Payroll.xdlgDeductionEntry();
                dlg.EmployeeId = EmployeeId;
                dlg.Payroll_Id = Payroll_Id;
                dlg.EmployeeName = EmployeeName;
                dlg.Deduction_Id = focusedRow["Deduction_Id"].ToString();
                dlg.SetControlValues(EmployeeName, currentDeductionItem);
                dlg.ShowDialog();
            }
        }

        private void iRemove_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            currentDeductionItem = Deduction.GetByCompoundKey(EmployeeId, focusedRow["Deduction_Id"].ToString(), new Session());
            if (currentDeductionItem != null)
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    currentDeductionItem.Delete();
                    // currentDeductionItem.Save();
                    currentDeductionItem.Session.PurgeDeletedObjects();
                    LoadData();
                }
            }
        }

        private void iStopResume_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            currentDeductionItem = Deduction.GetByCompoundKey(EmployeeId, focusedRow["Deduction_Id"].ToString(), new Session());
            if (currentDeductionItem != null)
            {
                string message = currentDeductionItem.IsExcluded ? "Resume" : "Suspend";
                if (MessageBox.Show($"Are you sure you want to {message} this record?", $"{message} Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (currentDeductionItem.IsExcluded)
                    {
                        currentDeductionItem.IsExcluded = false;
                    }
                    else
                    {
                        currentDeductionItem.IsExcluded = true;
                    }
                    currentDeductionItem.Save();
                    currentDeductionItem.Reload();
                    LoadData();
                }
            }
        }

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
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.mcGridViewDeductions.RestoreLayout(parentName: frmName, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.mcGridViewDeductions.SaveLayout(parentName: frmName, IsSaveToCommon: IsSaveToCommon);

        }
    }
}
