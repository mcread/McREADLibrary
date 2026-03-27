using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewStockMovementLedger : DevExpress.Xpo.XPDataView
    {
        public xpDataViewStockMovementLedger()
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
                this.PopulateProperties(new Session().GetClassInfo(typeof(StockMovementLedgerView)));
            }
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT DISTINCT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM StockMovementLedgerView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }

        public string GetSqlCommandString()
        {
            string strSQL = "SELECT DISTINCT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM StockMovementLedgerView ";
            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            return strSQL;
        }
    }
}
