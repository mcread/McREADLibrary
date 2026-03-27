using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewStockInventoryView : DevExpress.Xpo.XPDataView
    {
        public xpDataViewStockInventoryView()
        {
            InitializeComponent();

            //  PopulateProperties();
        }

        public string WhereClause
        {
            get;
            set;
        }
        public void PopulateProperties()
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                this.Properties.Clear();
                this.PopulateProperties(new Session().GetClassInfo(typeof(StockInventoryView)));
            }
        }

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM StockInventoryView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }

        }
    }
}
