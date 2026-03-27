using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewMemberLedger : DevExpress.Xpo.XPDataView
    {
        public xpDataViewMemberLedger()
        {
            InitializeComponent();
            LoadProperties();
            LoadData();
        }

        protected void LoadProperties()
        {
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                this.PopulateProperties(new Session().GetClassInfo(typeof(MemberLedgerView)));
            }
        }


        public string WhereClause
        {
            get;
            set;
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM MemberLedgerView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData MemberLedgers = new Session().ExecuteQuery(strSQL);


                this.LoadData(MemberLedgers);
            }
        }
    }
}
