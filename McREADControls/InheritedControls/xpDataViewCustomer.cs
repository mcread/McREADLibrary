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
    public partial class xpDataViewCustomer : DevExpress.Xpo.XPDataView
    {
        public xpDataViewCustomer()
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
                this.PopulateProperties(new Session().GetClassInfo(typeof(CustomerView)));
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
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM CustomerView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                SelectedData Customer = new Session().ExecuteQuery(strSQL);
                this.LoadData(Customer);
            }
        }
    }
}
