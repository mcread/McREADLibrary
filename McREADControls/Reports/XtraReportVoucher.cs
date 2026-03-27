using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;

namespace Enterprise.Controls.Reports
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
