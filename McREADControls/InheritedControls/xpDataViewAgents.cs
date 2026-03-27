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
    public partial class xpDataViewAgent :DevExpress.Xpo.XPDataView
    {
        public xpDataViewAgent()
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
                this.PopulateProperties(new Session().GetClassInfo(typeof(AgentView)));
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
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM AgentView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData Contacts = new Session().ExecuteQuery(strSQL);
                this.LoadData(Contacts);
            }
        }
    }
}
