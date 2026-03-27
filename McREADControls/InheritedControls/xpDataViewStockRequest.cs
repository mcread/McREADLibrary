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
using McREAD.Utilities;


namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewStockRequest : XPDataView
    {
        public xpDataViewStockRequest()
        {
            InitializeComponent();
            //  CFunctions.PopulateProperties(this, CFunctions.GetViewSchema("SRHeaderView"));

        }
        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM SRHeaderView WHERE  IsDelivered=-1";
                SelectedData DRs = new Session().ExecuteQuery(strSQL);
                this.LoadData(DRs);
            }
        }
    }
}
