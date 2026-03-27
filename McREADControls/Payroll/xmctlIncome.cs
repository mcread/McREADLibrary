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
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;

namespace Enterprise.Controls.Payroll
{
    public partial class xMctlIncome : Enterprise.Controls.DerivedClasses.McControl
    {
        public IncomeJournalView CurrentIncomeJournal
        {
            get;
            set;
        }

        public int Payroll_Id
        {
            get;
            set;
        }

        public int EmployeeId
        {
            get;
            set;
        }

        public int Income_Id
        {
            get;
            set;
        }
        public xMctlIncome()
        {
            InitializeComponent();
            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewIncomeJournal) + " FROM incomeJournalView ";

        }


        public string strSQL
        {
            get;
            set;
        }
        public void RefreshData()
        {

            SelectedData paySessions = new Session().ExecuteQuery(strSQL);

        }

        public void GetByPayroll_Id(int Payroll_Id)
        {
            string strWhere = " Where Payroll_Id=" + Payroll_Id.ToString();

            SelectedData result = new Session().ExecuteQuery(strSQL + strWhere);

            this.xpDataViewIncomeJournal.LoadData(result);
        }

        public void GetByPayroll_IdAndEmployeeId(int Payroll_Id, int employeeId)
        {
            string strWhere = " Where Payroll_ID=" + Payroll_Id.ToString() + " AND Employee_ID=" + employeeId.ToString();

            SelectedData result = new Session().ExecuteQuery(strSQL + strWhere);

            this.xpDataViewIncomeJournal.LoadData(result);
        }

        public void GetByPayrollIdAndEmployeeId(int Payroll_Id, int incomeId)
        {
            string strWhere = " Where Payroll_ID=" + Payroll_Id.ToString() + " AND Income_ID=" + incomeId.ToString();

            SelectedData result = new Session().ExecuteQuery(strSQL + strWhere);

            this.xpDataViewIncomeJournal.LoadData(result);
        }

        private void xMctlIncomeJournal_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void mcGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord focusedRow = mcGridView1.GetFocusedRow() as DataViewRecord;
            CurrentIncomeJournal = IncomeJournalView.GetByPayrollSessionId(Convert.ToInt32(focusedRow["Payroll_Id"]));
        }
    }
}
