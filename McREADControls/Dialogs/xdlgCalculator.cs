using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Controls.Dialogs
{
    public partial class xdlgCalculator : McREAD.Controls.Forms.xfrmBaseForm
    {
        public xdlgCalculator()
        {
            InitializeComponent();
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
        }

        private void xdlgCalculator_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult= DialogResult.OK;
        }
    }
}
