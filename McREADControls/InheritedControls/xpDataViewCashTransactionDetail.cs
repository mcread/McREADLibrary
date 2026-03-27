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
    public partial class xpDataViewCashTransactionDetail : DevExpress.Xpo.XPDataView
    {
        public xpDataViewCashTransactionDetail()
        {
            InitializeComponent();
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("CashRegisterTransactionDetailView", sqlConn: Globals.DefaultSqlConnection));
                LoadData();
            }
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.Database.CFunctions.GetFields(this) + " FROM CashRegisterTransactionDetailView";
                SelectedData queryData = new Session().ExecuteQuery(strSQL);
                this.LoadData(queryData);
            }
        }   
        
        //public xpDataViewCashTransactionDetail(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}


    }
}
