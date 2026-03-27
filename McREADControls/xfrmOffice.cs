using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Controls
{
    public partial class xfrmOffice : McREAD.Controls.Forms.xfrmBaseForm
    {
               
        McREAD.Types.Generated.XPO.Timekeeping.Office_tk officeSelected;

        public McREAD.Types.Generated.XPO.Timekeeping.Office_tk OfficeSelected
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

                McREAD.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                McREAD.Controls.Globals.ExplicitTransactionIsInProgress = true;
                try
                {

                    this.xctlOffice1.SaveOffice();
                    this.iSave.Enabled = false;
                    McREAD.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                    McREAD.Controls.Globals.ExplicitTransactionIsInProgress = false;
                }
                catch (Exception err)
                {
                    McREAD.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitRollbackTransaction();
                    McREAD.Controls.Globals.ExplicitTransactionIsInProgress = false;
                    McREAD.Controls.Globals.LogError(err);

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
