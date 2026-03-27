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
    [ToolboxItem(true)]
    public partial class xpDataViewAPNTRegister : DevExpress.Xpo.XPDataView
    {
        public xpDataViewAPNTRegister()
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

            if (Enterprise.Controls.Globals.IsInDesignMode())
            {

                this.Properties.Clear();

                // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetTableSchema("APTradeRegisterView", sqlConn: Globals.DefaultSqlConnection));
                //LoadData();
            }
        }

        public void LoadData()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM APNonTradeRegisterView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }
    }
}
