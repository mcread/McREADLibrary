using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls
{
    public partial class xfrmOffice : Enterprise.Controls.Forms.xfrmBaseForm
    {
               
        Enterprise.Types.Generated.XPO.Timekeeping.Office_tk officeSelected;

        public Enterprise.Types.Generated.XPO.Timekeeping.Office_tk OfficeSelected
        {
            get { return officeSelected; }
            set
            {
                officeSelected = value;
            }
        }

        public void SetEdit(bool status)
        {
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.xctlOffice1.MarkReadOnly(false);
        }

        public xfrmOffice()
        {
            InitializeComponent();
            //this.iEdit.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            // this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iEdit.Enabled = false;
            this.RestoreLayout();
        }

        private void xfrmOffice_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            this.xctlOffice1.SaveLayout(this.Name);

        }


        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
            this.xctlOffice1.RestoreLayout(this.Name);
        }

        private void xfrmOffice_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to save office info entry", "Office Information Entry", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {

                    this.xctlOffice1.SaveOffice();
                    this.iSave.Enabled = false;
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
                    MessageBox.Show("TRANSACTION ABORTED: " +err.Message);
                }
                finally
                {

                }



            }
        }

        private void xfrmOffice_OnEditEntryActivatedEvent(object sender, EventArgs e)
        {
            this.xctlOffice1.MarkReadOnly(false);
        }

        public void LoadControls()
        {
            if (this.IsInDesignMode())
                return;
            this.xctlOffice1.CurrentOffice = this.OfficeSelected;
            this.xctlOffice1.LoadOfficeControls();
        }

        private void xfrmOffice_Load(object sender, EventArgs e)
        {

        }
    }
}
