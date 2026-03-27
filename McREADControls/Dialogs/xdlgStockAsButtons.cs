using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockAsButtons : McREAD.Utilities.rfrmGridBaseForm
    {
        public xdlgStockAsButtons()
        {
            InitializeComponent();
        }
        private void xdlgStockAsButtons_Load(object sender, EventArgs e)
        {
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iSave.Caption = "Select";
            
            // this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.tscrnStockDialog1.RestoreLayout(this.Name.ToString());

            this.tscrnStockDialog1.LoadRef();
        }

        public SimpleButton SelectedButton;
        private void tscrnStockDialog1_OnStockConfirmedUpdatedEvent(object sender, EventArgs e)
        {
            SelectedButton = this.tscrnStockDialog1.ActiveButton;
            this.DialogResult = DialogResult.OK;
        }
    }
}
