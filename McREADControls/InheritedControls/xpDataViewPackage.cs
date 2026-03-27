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
using Enterprise.Types.GeneratedTypes.XPO;



namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewPackage : XPDataView
    {
        public xpDataViewPackage()
        {
            InitializeComponent();
          //  this.Properties.Clear();
          //  LoadProperties();
        }
        public string WhereClause
        {
            get;
            set;
        }
        protected void LoadProperties()
        {
            if (!this.IsInDesignMode())
                this.PopulateProperties(new Session().GetClassInfo(typeof(Package)));

        }
        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM Package ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData package = new Session().ExecuteQuery(strSQL);
                this.LoadData(package);
            }
        }
    }
}
