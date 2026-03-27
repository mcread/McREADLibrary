using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.XtraEditors;

namespace Enterprise.Controls
{
    public partial class xctlProviderLookUp : DevExpress.XtraEditors.XtraUserControl
    {
        private XPDataView providers = Globals.ProviderLookUp;
        public xctlProviderLookUp()
        {
            InitializeComponent();
            this.searchLookUpEdit1.Properties.DataSource = providers;
            this.searchLookUpEdit1.Properties.DisplayMember = "ProviderName";
            this.searchLookUpEdit1.Properties.ValueMember = "ProviderId";


        }

        private int _providerId;
        public int ProviderId
        {
            get { return _providerId; }
        }
        private void searchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit snder = sender as SearchLookUpEdit;
            _providerId = Convert.ToInt32(snder.EditValue);
        }
    }
}
