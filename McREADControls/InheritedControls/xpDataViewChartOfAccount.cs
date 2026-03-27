using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewChartOfAccount : DevExpress.Xpo.XPDataView
    {
        public Session session
        {
            get;
            set;
        }

        public xpDataViewChartOfAccount()
        {
            InitializeComponent();
        }

        public void PopulateProperties()
        {

            if (!this.IsInDesignMode())
            {
                if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                    session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
                else
                    session = new Session();
                        
                this.Properties.Clear();
                this.PopulateProperties(session.GetClassInfo(typeof(ChartOfAccount)));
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
                if (Enterprise.Controls.Globals.DataSessions.SessionLocal != null)
                    session = Enterprise.Controls.Globals.DataSessions.SessionLocal;
                else
                    session = new Session();

                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM ChartOfAccount ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(session.ExecuteQuery(strSQL));
            }
        }
    }
}
