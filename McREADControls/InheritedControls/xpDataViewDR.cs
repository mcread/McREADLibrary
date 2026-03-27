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
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewDR : DevExpress.Xpo.XPDataView
    {
        public xpDataViewDR()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData(int? branchId = null, Session session=null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM DRHeaderEntityView Where IsDelivered=0 ";
                if (branchId != null)
                    strSQL += $" AND BranchId={branchId} AND HostBranchId<>{branchId}";
                else
                    strSQL += $" AND BranchId={Globals.DefaultBranch.BranchId} AND HostBranchId<>{Globals.DefaultBranch.BranchId}";

                SelectedData DRs = session.ExecuteQuery(strSQL);
                this.LoadData(DRs);
            }
        }

    }
}
