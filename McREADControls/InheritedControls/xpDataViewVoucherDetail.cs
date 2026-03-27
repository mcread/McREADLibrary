using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using McREAD.Utilities.Database;
using DevExpress.Xpo.DB;
using DevExpress.Xpo;

namespace Enterprise.Controls.InheritedControls
{
    [ToolboxItem(true)]
    public partial class xpDataViewVoucherDetail : DevExpress.Xpo.XPDataView
    {
        public xpDataViewVoucherDetail()
        {
            InitializeComponent();
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("VoucherDetailView", sqlConn: Globals.DefaultSqlConnection));
            }
        }
        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.Database.CFunctions.GetFields(this) + " FROM VoucherDetailView";
                if (WhereClause != null)
                    if (WhereClause != string.Empty)
                        strSQL += " WHERE " + WhereClause;
                SelectedData VDs = new Session().ExecuteQuery(strSQL);
                this.LoadData(VDs);
            }
        }

        public string WhereClause
        {
            get;
            set;
        }
    }
}
