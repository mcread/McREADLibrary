using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using Enterprise.Types.Generated.XPO.Database;

namespace Enterprise.Reports
{
    public partial class xrptSalesReturn2 : McREAD.Utilities.McXtraReport
    {

        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }

        public Personnel receivedBy
        { get; set; }

        public DocumentInfoView Doc_Info
        {
            get;
            set;
        }

        public bool HasRemarks
        {
            get; set;
        }
        public xrptSalesReturn2()
        {
            InitializeComponent();
        }

    }
}
