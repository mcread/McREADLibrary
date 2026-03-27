using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Utilities.Database;
    

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewCashReceiptHeader : DevExpress.Xpo.XPDataView
    {
        public xpDataViewCashReceiptHeader()
        {
            InitializeComponent();
        }

        public string WhereClause
        {
            get;
            set;
        }
        public void PopulateProperties()
        {

            if (!this.IsInDesignMode())
            {

                this.Properties.Clear();
               // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("CashReceiptHeaderView", sqlConn: Globals.DefaultSqlConnection));
               // LoadData();
            }
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM CashReceiptHeaderView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                if (!McREAD.Utilities.Database.CFunctions.IsSqlSyntaxValid(sqlQuery: strSQL, sqlConnection: Enterprise.Controls.Globals.DefaultSqlConnection))
                {
                    return;
                }

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }
    }
}
