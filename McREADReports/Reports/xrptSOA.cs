using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using McREAD.Types.GeneratedTypes.XPO;

namespace McREAD.Reports
{
    public partial class xrptSOA : DevExpress.XtraReports.UI.XtraReport
    {
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        public xrptSOA()
        {
            InitializeComponent();
        }

    }
}
