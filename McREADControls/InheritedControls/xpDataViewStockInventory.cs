using DevExpress.Xpo;
using DevExpress.Xpo.DB;
//using Enterprise.DB;
using Enterprise.Types.Generated.XPO.Database;
using System.Data.Linq.Mapping;
using System.Windows.Forms;

namespace Enterprise.Controls.InheritedControls
{
    public partial class xpDataViewStockInventory : DevExpress.Xpo.XPDataView
    {
        public xpDataViewStockInventory()
        {
            InitializeComponent();

            //  PopulateProperties();
        }

        public string WhereClause
        {
            get;
            set;
        }

        public string OrderByClause
        {
            get; set;
        }
        public void PopulateProperties()
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                this.Properties.Clear();
                this.PopulateProperties(new Session().GetClassInfo(typeof(StockInventoryView)));
            }
        }

        public void LoadData(Session session=null)
        {
            if (!this.IsInDesignMode())
            {             


                if (session==null)
                session = new Session();
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM StockInventoryView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;
                if (OrderByClause != null)
                    strSQL += " ORDER BY " + OrderByClause;

                this.LoadData(session.ExecuteQuery(strSQL));
            }
        }

        public void LoadData2()
        {
            if (!this.IsInDesignMode())
            {
                Session session = new Session();

                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM StockInventoryByStockReceiptDetailView ";
                
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;
                if (OrderByClause != null)
                    strSQL += " ORDER BY " + OrderByClause;

                this.LoadData(session.ExecuteQuery(strSQL));
             

            }
        }



    }
}
