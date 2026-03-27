using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;

namespace McREAD.Controls.Reports
{

    public partial class XtraReportVoucher : DevExpress.XtraReports.UI.XtraReport
    {

        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        public Personnel checkedBy
        { get; set; }
        public bool IsPayee
        {
            get; set;
        }

        public XtraReportVoucher()
        {
            InitializeComponent();
        }

    }
}
