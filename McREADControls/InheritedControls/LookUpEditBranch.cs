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
    public partial class LookUpEditBranch : DevExpress.XtraEditors.LookUpEdit
    {
        public LookUpEditBranch()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewBranch) + " FROM Branch ";
            SelectedData branches = new Session().ExecuteQuery(strSQL);
            this.xpDataViewBranch.LoadData(branches);
        }
    }
}
