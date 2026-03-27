using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Timekeeping;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewHRIS_Employee : DevExpress.Xpo.XPDataView
    {
        public xpDataViewHRIS_Employee()
        {
            InitializeComponent();
            LoadProperties();
            LoadData();
        }

        public void LoadProperties()
        {
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();
                this.PopulateProperties(new Session().GetClassInfo(typeof(HRIS_Employee)));
            }
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM HRIS_Employee ";
                SelectedData Personnels = new Session().ExecuteQuery(strSQL);
                this.LoadData(Personnels);
            }
        }
    }
}
