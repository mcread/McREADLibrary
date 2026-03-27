using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.InheritedControls
{
    [ToolboxItem(true)]
    public partial class xpDataViewSubsidiary : DevExpress.Xpo.XPDataView
    {
        Session session;
        public xpDataViewSubsidiary()
        {
            if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                session = Enterprise.Controls.Globals.DataSessions.SessionLocal;           
            else
                session = new Session();

            InitializeComponent();
            LoadProperties();
            LoadData();
        }

        protected void LoadProperties()
        {
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("SubsidiaryAccountView", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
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
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM SubsidiaryAccountView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData subsidiary = session.ExecuteQuery(strSQL);
                this.LoadData(subsidiary);
            }
        }
    }
}
