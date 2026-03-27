using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Types.Generated.XPO.Enterprise;

namespace McREAD.Controls.InheritedControls
{
    public partial class LookUpEditDR : DevExpress.XtraEditors.LookUpEdit
    {
        public LookUpEditDR()
        {
            InitializeComponent();
            this.xpDataViewDR1.LoadData();
        }
    }
}
