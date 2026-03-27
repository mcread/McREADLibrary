using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using McREAD.Utilities;
using Enterprise.Controls.Helpers;
using DevExpress.Xpo;

namespace Enterprise.Controls.Payroll
{
    public partial class xctlPayroll_Info : DerivedClasses.McControl
    {

        public Employee SelectedEmployee { get; set; }

        public xctlPayroll_Info()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();
        }

        private void xctlPayroll_Info_Load(object sender, EventArgs e)
        {
            this.xpDataViewBankCode.LoadData();
            this.xpDataViewEmploymentStatus.LoadData();
            this.xpDataViewJobPosition.LoadData();
            this.xpDataViewOffice.LoadData();
            this.xpDataViewPayType.LoadData();
            this.xpDataViewTaxExemptCode.LoadData();
        }

        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.xctlNameInfo1.RestoreLayout(frmName: frmName, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.xctlNameInfo1.SaveLayout(frmName: frmName, IsSaveToCommon: IsSaveToCommon);
        }

        public void LoadEmployee(int employeeId)
        {
            this.SelectedEmployee = Employee.GetByEmployeeId(employeeId);
            if (this.SelectedEmployee != null)
            {
                if (SelectedEmployee.Photo!=null)
                {
                    this.pictureEditPhoto.Image = McREAD.Utilities.MoreFunctions.ToImage(SelectedEmployee.Photo);
                }
                this.xctlNameInfo1.FirstName = this.SelectedEmployee.FirstName;
                this.xctlNameInfo1.LastName = this.SelectedEmployee.LastName;
                this.xctlNameInfo1.MiddleName = this.SelectedEmployee.MiddleName;
                this.xctlNameInfo1.NameSuffix = this.SelectedEmployee.Suffix;
                this.xctlNameInfo1.LoadControls();
                this.textEditEmployeeID.EditValue = this.SelectedEmployee.Employee_Id;
                this.textEditPersonnelId.EditValue = this.SelectedEmployee.PersonnelId;
                this.textEditBankAcctNo.EditValue = this.SelectedEmployee.BankAcctNumber;
                this.textEditSalaryGrade.EditValue = this.SelectedEmployee.SalaryGrade_ID;
                this.checkEditIsDeductGSIS.EditValue = this.SelectedEmployee.hasGSIS;
                this.checkEditIsDeductHDMF.EditValue = this.SelectedEmployee.hasPagIBIG1;
                this.checkEditIsDeductPhilHealth.EditValue = this.SelectedEmployee.HasPHIC;
                this.checkEditIsDeductTax.EditValue = this.SelectedEmployee.HasBIR;
                //  this.checkEditIsDeductSSS.EditValue = this.Employee.hasSSS;
                this.checkEditIsIncludePayroll.EditValue = this.SelectedEmployee.HasPayroll;
                this.lookUpEditTaxExemptCode.EditValue = this.SelectedEmployee.TaxExemptionCode;
                this.lookUpEditBankCode.EditValue = this.SelectedEmployee.BankCode;
                this.lookUpEditEmploymentStatus.EditValue = this.SelectedEmployee.EmploymentStatus;
                this.mcSearchLookUpEditJobPosition.EditValue = this.SelectedEmployee.JobPositionCode;
                this.mcSearchLookUpEditOffice.EditValue = this.SelectedEmployee.OfficeCode;
                this.lookUpEditPayType.EditValue = this.SelectedEmployee.PayType;
                this.dateEditHireDate.EditValue = this.SelectedEmployee.EmploymentDate;
                this.calcEditSalary.EditValue = this.SelectedEmployee.Salary;
                this.calcEditNetPayLimit.EditValue = this.SelectedEmployee.NetPayLimit;

            }
        }
   
          public void SaveEmployee()
        {
            if (SelectedEmployee==null)
            {
                SelectedEmployee = new Employee(new Session());
            }

            if (this.SelectedEmployee != null)
            {

                if (this.pictureEditPhoto.Image != null)
                {
                    this.SelectedEmployee.Photo = McREAD.Utilities.MoreFunctions.ImageToByteArray(this.pictureEditPhoto.Image);
                }
                this.SelectedEmployee.FirstName = this.xctlNameInfo1.FirstName;
                this.SelectedEmployee.LastName = this.xctlNameInfo1.LastName;
                this.SelectedEmployee.MiddleName = this.xctlNameInfo1.MiddleName;
                this.SelectedEmployee.Suffix = this.xctlNameInfo1.NameSuffix;
                
                this.SelectedEmployee.Employee_Id = Convert.ToInt32(this.textEditEmployeeID.EditValue);
                if (this.textEditPersonnelId.EditValue != null)
                    this.SelectedEmployee.PersonnelId = Convert.ToInt32(this.textEditPersonnelId.EditValue);
                if (this.textEditBankAcctNo.EditValue != null)
                    this.SelectedEmployee.BankAcctNumber = Convert.ToString(this.textEditBankAcctNo.EditValue);
                if (this.textEditSalaryGrade.EditValue != null)
                    this.SelectedEmployee.SalaryGrade_ID = Convert.ToInt16(this.textEditSalaryGrade.EditValue);
                this.SelectedEmployee.hasGSIS = Convert.ToBoolean(this.checkEditIsDeductGSIS.EditValue);
                this.SelectedEmployee.hasPagIBIG1 = Convert.ToBoolean(this.checkEditIsDeductHDMF.EditValue);
                this.SelectedEmployee.HasPHIC = Convert.ToBoolean(this.checkEditIsDeductPhilHealth.EditValue);
                this.SelectedEmployee.HasBIR = Convert.ToBoolean(this.checkEditIsDeductTax.EditValue);
                //  this.checkEditIsDeductSSS.EditValue = this.Employee.hasSSS;
                this.SelectedEmployee.HasPayroll = Convert.ToBoolean(this.checkEditIsIncludePayroll.EditValue);
                if (this.lookUpEditTaxExemptCode.EditValue != null)
                    this.SelectedEmployee.TaxExemptionCode = Convert.ToString(this.lookUpEditTaxExemptCode.EditValue);
                if (this.lookUpEditBankCode.EditValue != null)
                    this.SelectedEmployee.BankCode = Convert.ToString(this.lookUpEditBankCode.EditValue);
                if (this.lookUpEditEmploymentStatus.EditValue != null)
                    this.SelectedEmployee.EmploymentStatus = Convert.ToString(this.lookUpEditEmploymentStatus.EditValue);
                if (this.mcSearchLookUpEditJobPosition.EditValue != null)
                    this.SelectedEmployee.JobPositionCode = Convert.ToInt32(this.mcSearchLookUpEditJobPosition.EditValue);
                if (this.mcSearchLookUpEditOffice.EditValue != null)
                    this.SelectedEmployee.OfficeCode = Convert.ToString(this.mcSearchLookUpEditOffice.EditValue);
                if (this.lookUpEditPayType.EditValue != null)
                    this.SelectedEmployee.PayType = Convert.ToString(this.lookUpEditPayType.EditValue);
                if (this.dateEditHireDate.EditValue != null)
                    this.SelectedEmployee.EmploymentDate = Convert.ToDateTime(this.dateEditHireDate.EditValue);
                this.SelectedEmployee.Salary = Convert.ToDecimal(this.calcEditSalary.EditValue);
                this.SelectedEmployee.NetPayLimit = Convert.ToDecimal(this.calcEditNetPayLimit.EditValue);

                this.SelectedEmployee.Save();
                this.SelectedEmployee.Reload();
            }
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (MessageBox.Show("Do you want to save the changes?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    SaveEmployee();
                    MessageBox.Show("Employee information saved successfully.", "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    throw ex; // Re-throw the exception to be handled by the calling code
                    //MessageBox.Show($"Error saving employee information: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
