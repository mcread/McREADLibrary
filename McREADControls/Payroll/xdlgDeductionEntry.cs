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

namespace Enterprise.Controls.Payroll
{
    public partial class xdlgDeductionEntry : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public int EmployeeId { get; set; }
        public int Payroll_Id { get; set; }  
        public string Deduction_Id { get; set; }
        public string EmployeeName 
        { 
            get;
            set;
        }

        public xdlgDeductionEntry()
        {
            InitializeComponent();         
        }

        private void xdlgIncomeEntry_OnAcceptActivatedEvent(object sender, EventArgs e)
        {

            Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
            Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
            try
            {
                Session session = new Session();
                Income income = Income.GetByCompoundKey(employeeId: EmployeeId, incomeId: Deduction_Id, session: session);
                if (income == null)
                {
                    income = new Income(session);
                    var key = new Income.CompoundKey1Struct
                    {
                        Employee_Id = EmployeeId,
                        Income_Id = Deduction_Id
                    };
                    income.CompoundKey1 = key;
                }

                income.Payroll_Id = Payroll_Id;
                income.Amount = Convert.ToDecimal(this.calcEditAmount.EditValue);
                income.Save();
                income.Reload();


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

        private void xdlgIncomeEntry_Load(object sender, EventArgs e)
        {
            this.xpDataViewDeduction.LoadData();
            this.RestoreLayout();
            this.SetControlValues(EmployeeName);
        }

        public void SetControlValues(string name, Deduction deduction = null)
        {
            this.textEditEmployeeName.EditValue = name;
            if (deduction != null)
            {
                //this.listBoxControl1.SelectedValue = income.CompoundKey1.Income_Id.ToString();
                this.calcEditAmount.EditValue = deduction.Amount_Billed;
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
