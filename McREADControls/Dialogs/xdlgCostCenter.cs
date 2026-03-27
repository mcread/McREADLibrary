using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgCostCenter : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xdlgCostCenter()
        {
            InitializeComponent();
        }

        private void xdlgCostCenter_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            this.xctlCostCenter1.SaveCostCenter();
            this.DialogResult= DialogResult.OK;
            this.Close();
        }

        private void xdlgCostCenter_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);


            this.xctlCostCenter1.SaveLayout(this.Name, IsSaveToCommon: true);


        }

        private void xdlgCostCenter_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            this.xctlCostCenter1.RestoreLayout(this.Name, IsRestoreFromCommon: false);

        }


        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            this.xctlCostCenter1.RestoreLayout(this.Name, IsRestoreFromCommon: false);


        }
        private void xdlgCostCenter_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);


            this.xctlCostCenter1.SaveLayout(this.Name, IsSaveToCommon: false);

        }

        private void xdlgCostCenter_Load(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        private void xdlgCostCenter_OnEditEntryActivatedEvent(object sender, EventArgs e)
        {

        }
    }
}
