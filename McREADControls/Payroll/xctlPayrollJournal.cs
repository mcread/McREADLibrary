using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;
using McREAD.Utilities;

namespace Enterprise.Controls.Payroll
{
    public partial class xctlPayrollJournal : Enterprise.Controls.DerivedClasses.McControl
    {
        public int Payroll_Id { get; set; }


        public xctlPayrollJournal()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();

        }

        private void xctlPayrollJournal_Load(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        public void SaveLayout(bool IsSaveToCommon = false)
        {
            this.mcGridViewPayrollJournal.SaveLayout(this.Name,IsSaveToCommon: IsSaveToCommon);
        }

        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            this.mcGridViewPayrollJournal.RestoreLayout(this.Name,IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void LoadData()
        {
            this.xpDataViewPayrollJournal.WhereClause = $"Payroll_Id={Payroll_Id}";
            this.xpDataViewPayrollJournal.LoadData();
        }

        public new void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.RestoreLayout(frmName, IsRestoreFromCommon: IsRestoreFromCommon);
            this.mcGridViewPayrollJournal.RestoreLayout(parentName: frmName, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public new void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            base.SaveLayout(frmName, IsSaveToCommon: IsSaveToCommon);
            this.mcGridViewPayrollJournal.SaveLayout(parentName: frmName, IsSaveToCommon: IsSaveToCommon);
        }
    }
}
