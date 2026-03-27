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
    public partial class xpDataViewContactLedger : DevExpress.Xpo.XPDataView
    {
        public xpDataViewContactLedger()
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
                this.PopulateProperties(new Session().GetClassInfo(typeof(ContactLedgerView)));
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
    McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM ContactLedgerView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData ContactLedgers = new Session().ExecuteQuery(strSQL);


                this.LoadData(ContactLedgers);
            }
        }
    }
}
