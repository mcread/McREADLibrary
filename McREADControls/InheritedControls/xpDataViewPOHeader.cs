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
using System.Threading.Tasks;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewPOHeader : DevExpress.Xpo.XPDataView
    {
        public xpDataViewPOHeader()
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
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("POHeaderView", sqlConn: Globals.DefaultSqlConnection));
                LoadData();
            }
        }

        public  void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM POHeaderView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;
    
                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }

        public async void LoadDataAsync()
        {
            if (!this.IsInDesignMode())
            {

                string strSQL = "SELECT " +
 McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM POHeaderView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                await Task.Run(() => this.LoadData(new Session().ExecuteQuery(strSQL)));

            }
        }
    }
}
