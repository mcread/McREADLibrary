using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Utils;


namespace Enterprise.Controls.Helpers
{
    public partial class xdlgAppearanceDialog : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xdlgAppearanceDialog()
        {
            InitializeComponent();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
        }
               
        

        public Object SetSelectedObject
        {
            get
            { return this.propertyGridControl1.SelectedObject; }
            set
            {
                this.propertyGridControl1.SelectedObject = value;
            }
        }


       public AppearanceObject DefinedAppearance
        {
            get;
            set;
        }
        




        private void xdlgAppearanceDialog_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;            
        }
    }
}
