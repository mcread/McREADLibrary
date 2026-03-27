using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Types.Generated.XPO.Enterprise;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewProvider : DevExpress.Xpo.XPDataView
    {
        public xpDataViewProvider()
        {
            InitializeComponent();
            LoadProperties();
            LoadData();
        }

        public string WhereClause
        {
            get;
            set;
        }

        public bool LoadingEnabled
        { get; set; }

        protected void LoadProperties()
        {
            this.Properties.Clear();
            this.PopulateProperties(new Session().GetClassInfo(typeof(ProviderView)));
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode() && LoadingEnabled)
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM ProviderView ";
                SelectedData providers = new Session().ExecuteQuery(strSQL);
                this.LoadData(providers);
            }
        }

        public async void LoadDataAsync()
        {
            if (!this.IsInDesignMode() && LoadingEnabled)
            {
                await Task.Run(() =>
                {
                    string strSQL = "SELECT " +
      McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM ProviderView ";
                    SelectedData providers = new Session().ExecuteQuery(strSQL);
                    this.LoadData(providers);
                });
            }
        }
    }
    
    
}
