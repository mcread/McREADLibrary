using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgAskForDate : McREAD.Utilities.xtraForm
    {
        public xdlgAskForDate()
        {
            InitializeComponent();
        }

        public DateTime TargetDate
        {
            get;
            set;
        }

        private void xdlgAskForDate_Load(object sender, EventArgs e)
        {

        }

        private void dateEditTargetDate_EditValueChanged(object sender, EventArgs e)
        {
        }

        private void dateNavigator1_Click(object sender, EventArgs e)
        {
            TargetDate = Convert.ToDateTime(dateNavigator1.EditValue);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void dateNavigator1_EditDateModified(object sender, EventArgs e)
        {
            TargetDate = Convert.ToDateTime(dateNavigator1.EditValue);

            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void simpleButtonOK_Click(object sender, EventArgs e)
        {
            TargetDate = Convert.ToDateTime(dateNavigator1.EditValue);

            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }
    }
}