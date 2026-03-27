using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using DevExpress.XtraEditors;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Types.Generated.XPO.Timekeeping;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Enterprise.Controls.Payroll
{
    public partial class xdlgManhourDeductionEntry : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public int EmployeeId { get; set; }
        public int Payroll_Id { get; set; }  
        public string Deduction_Id { get; set; }
        public string EmployeeName 
        { 
            get;
            set;
        }

        public xdlgManhourDeductionEntry()
        {
            InitializeComponent();         
        }

        private void xdlgManhourEntry_OnAcceptActivatedEvent(object sender, EventArgs e)
        {

            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            try
            {
                Session session = new Session();
               
                ManhourDeduction currentManhourDeductionItem = ManhourDeduction.GetByEmployeeIdAndPayrollIdAndDeductionId(employee_Id: EmployeeId, deductionId: Deduction_Id, payroll_Id: Payroll_Id, session: new Session());

                //Income income = Income.GetByCompoundKey(employeeId: EmployeeId, incomeId: Income_Id, session: session);
                if (currentManhourDeductionItem == null)
                {
                    currentManhourDeductionItem = new ManhourDeduction(session);
                    var key = new ManhourDeduction.CompoundKeyStruct();

                    key.Employee_ID = EmployeeId;
                    key.Deduction_Id = Deduction_Id;
                    key.Payroll_Id = Payroll_Id;
                    currentManhourDeductionItem.CompoundKey = key;
                }

                currentManhourDeductionItem.DurationTicks = ((TimeSpanEdit) this.timeSpanEditMahours).TimeSpan.Ticks;
                currentManhourDeductionItem.TotalHours = (decimal)((TimeSpanEdit)this.timeSpanEditMahours).TimeSpan.TotalHours;
                currentManhourDeductionItem.TotalDays = (decimal)((TimeSpanEdit)this.timeSpanEditMahours).TimeSpan.TotalHours / 8;
                currentManhourDeductionItem.Save();
                currentManhourDeductionItem.Reload();


                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
            }
            catch (Exception err)
            {
                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;
                Enterprise.Controls.Globals.LogError(err);

                if (err is System.Data.SqlClient.SqlException)
                {
                    var ex = (System.Data.SqlClient.SqlException)err;
                     if (ex.Number == 1205)
                          MessageBox.Show("TRANSACTION ABORTED: " +ex.Message);
                }
                else
                  MessageBox.Show("TRANSACTION ABORTED: " +err.Message);
            }
            finally
            {

            }

         
        }

        private void xdlgManhourEntry_Load(object sender, EventArgs e)
        {
            this.xpDataViewManhourDeductions.LoadData();
            this.RestoreLayout();
            this.SetControlValues(EmployeeName);
        }

        public void SetControlValues(string name, ManhourDeduction ManhourDeduction = null)
        {
            this.textEditEmployeeName.EditValue = name;
            if (ManhourDeduction != null)
            {
                this.radioGroupManhourDeductionType.EditValue = ManhourDeduction.CompoundKey.Deduction_Id.ToString();
                this.timeSpanEditMahours.EditValue = TimeSpan.FromTicks(ManhourDeduction.DurationTicks);
            }
        }

        private void xdlgIncomeEntry_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xdlgIncomeEntry_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        public void SaveLayout(bool isSaveToCommon = false)
        {
            this.mcLayoutControl1.SaveLayout(parentName: this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: isSaveToCommon);
        }

        public void RestoreLayout(bool isRestoreFromCommon = false)
        {
            this.mcLayoutControl1.RestoreLayout(this.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: isRestoreFromCommon);
        }

        private void mcLayoutControl1_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            McLayoutControl layoutControl = (McLayoutControl)sender;
            layoutControl.McLayoutControl_PopupMenuShowing(sender, e);
        }

        private void listBoxControl1_SelectedValueChanged(object sender, EventArgs e)
        {
            ListBoxControl control = sender as ListBoxControl;
            if (control.SelectedValue != null)
            {
                Deduction_Id = control.SelectedValue.ToString();
            }
        }
    }
}
