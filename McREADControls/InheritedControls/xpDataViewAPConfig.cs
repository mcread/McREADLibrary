using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using McREAD.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Utilities.Database.MsSql;

namespace McREAD.Controls.InheritedControls
{
    public partial class xpDataViewAPConfig : DevExpress.Xpo.XPDataView
    {
        public xpDataViewAPConfig()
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

            if (!McREAD.Controls.Globals.IsInDesignMode())
            {
                if (!this.IsInDesignMode())
                {
                    this.Properties.Clear();

                    // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));
                    McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetTableSchema("AccountsPayableConfig", sqlConn: Globals.DefaultSqlConnection));
                    LoadData();
                }
            }
        }

        public void LoadData()
        {
            if (!McREAD.Controls.Globals.IsInDesignMode())
            {

                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM AccountsPayableConfig ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }
    }
}
