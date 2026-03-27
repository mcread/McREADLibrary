using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewSalesOrderDetails : DevExpress.Xpo.XPDataView
    {
        public xpDataViewSalesOrderDetails()
        {
            InitializeComponent();
        }

        //public xpDataViewSalesOrderDetails(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        public void LoadData(int? branchId = null)
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM SalesOrderDetailsView ";
                if (branchId != null)
                    strSQL += " Where BranchId=" + branchId.ToString();
                else
                    strSQL += " Where BranchId=" + Globals.DefaultBranch.BranchId.ToString();

                SelectedData SODs = new Session().ExecuteQuery(strSQL);
                this.LoadData(SODs);
            }
        }
    }
}
