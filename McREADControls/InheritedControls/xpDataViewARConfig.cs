using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Utilities.Database.MsSql;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewARConfig : DevExpress.Xpo.XPDataView
    {
        public xpDataViewARConfig()
        {
            InitializeComponent();
        }

        //public xpDataViewAPConfig(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        public string WhereClause
        {
            get;
            set;
        }
        public void PopulateProperties()
        {

            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {

                this.Properties.Clear();

                // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetTableSchema("AccountsReceivableConfig", sqlConn: Globals.DefaultSqlConnection));
                LoadData();
            }
        }

        public void LoadData()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM AccountsReceivableConfig ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }
    }
}
