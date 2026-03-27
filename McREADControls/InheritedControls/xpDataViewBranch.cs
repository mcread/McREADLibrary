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
    public partial class xpDataViewBranch : DevExpress.Xpo.XPDataView
    {
        public xpDataViewBranch()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
      McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM Branch ";
                SelectedData branches = new Session().ExecuteQuery(strSQL);
                this.LoadData(branches);
            }
        }
    }
}
