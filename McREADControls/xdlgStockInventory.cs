using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo.DB;
using System.Data.Linq.Mapping;
//using Enterprise.DB;
using McREAD.Utilities.Database;

namespace Enterprise.Controls
{
    public partial class xdlgStockInventory : Enterprise.Controls.Forms.xfrmBaseForm
        
    {
        public xdlgStockInventory()
        {
            InitializeComponent();
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1);
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
        }

        

        public int WarehouseId
        { get; set; }
        public Nullable<int> StockInventoryId
        {
            get;
            set; 
        }

        public string ProductDescription
        {
            get;
            set;
        }

        public int? StockClassId
        {
            get;
            set;
        }

        public int? StockCategoryId
        {
            get;
            set;
        }

        public int? StockFamilyId
        {
            get;
            set;
        }

        public decimal PercentDiscount
        {
            get;
            set;
        }

        public decimal SelectedDiscountedPrice
        {
            get;
            set;
        }
       


        private void xdlgStockInventory_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.ProviderView' table. You can move, or remove it, as needed.
            // this.providerViewTableAdapter.Fill(this.enterpriseDataset.ProviderView);
            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
 

        }

        public void LoadData(Session session = null)
        {
            if (session == null)
                session = new Session();

            this.xpDataViewStockInventory1.WhereClause = " WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            if (this.StockClassId != null)
                this.xpDataViewStockInventory1.WhereClause += " AND StockClassId=" + StockClassId.ToString();
            if (this.StockCategoryId != null)
                this.xpDataViewStockInventory1.WhereClause += " AND StockCategoryId=" + StockCategoryId.ToString();
            if (this.StockFamilyId != null)
                this.xpDataViewStockInventory1.WhereClause += " AND StockFamilyId=" + StockFamilyId.ToString();

            if (PercentDiscount == 0)
            {
                this.xpDataViewStockInventory1.PopulateProperties();
                //this.xpDataViewStockInventory1.PopulatePropertiesFromStoredProcedure(function);
                this.xpDataViewStockInventory1.LoadData();
            }
            else //if (PercentDiscount > 0)
            {

                //AttributeMappingSource mappping = new System.Data.Linq.Mapping.AttributeMappingSource();
                //var model = mappping.GetModel(typeof(EnterpriseDataContext));

                //MetaFunction function = model.GetFunction(typeof(EnterpriseDataContext).GetMethod("GetStockInventoryViewDiscountedWholesalePrice"));
                //this.xpDataViewStockInventory1.Properties.Clear();

                //this.xpDataViewStockInventory1.PopulatePropertiesFromStoredProcedure(function);
                //var paramDiscount = new SprocParameter("@discount", PercentDiscount);
                //var paramStockClass = new SprocParameter("@classId", StockClassId);
                //var paramStockCategory = new SprocParameter("@categoryId", StockCategoryId);
                //var paramWarehouse = new SprocParameter("@warehouseId", WarehouseId);
                //SelectedData result = null;

                //if (StockClassId > 0)
                //    result = session.ExecuteSprocParametrized("GetStockInventoryViewDiscountedWholesalePriceByStockClass", paramDiscount, paramStockClass, paramWarehouse);
                //if (StockCategoryId > 0)
                //    result = session.ExecuteSprocParametrized("GetStockInventoryViewDiscountedWholesalePriceByStockCategory", paramDiscount, paramStockCategory, paramWarehouse);
                //if (StockCategoryId == 0 && StockClassId == 0)
                //    result = session.ExecuteSprocParametrized("GetStockInventoryViewDiscountedWholesalePrice", paramDiscount, paramWarehouse);

                //this.xpDataViewStockInventory1.LoadData(result);
            }
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.StockInventoryId = (int)dr["StockInventoryId"];
            this.ProductDescription = dr["description"].ToString();
            if (!Convert.IsDBNull(dr["WholesalePrice"]))
                this.SelectedDiscountedPrice = Convert.ToDecimal(dr["WholesalePrice"]);
            this.iOK.Enabled = true;
            // this.toolStripStatusLabel1.Text = "Selected Product: " + this.ProductDescription;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.StockInventoryId = (int)dr["StockInventoryId"];
            this.ProductDescription = dr["description"].ToString();
            this.iOK.Enabled = true;
           // this.toolStripStatusLabel0.Text = "Selected Product: " + this.ProductDescription;

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
       
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void xdlgStockInventory_FormClosing(object sender, FormClosingEventArgs e)
        {
          //  McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1);
        }

        private void xdlgStockInventory_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord dr = gridView1.GetFocusedRow() as DataViewRecord;
            if (dr != null)
            {
                this.StockInventoryId = (int)dr["StockInventoryId"];
                this.ProductDescription = dr["description"].ToString();
                if (!Convert.IsDBNull(dr["WholesalePrice"]))
                    this.SelectedDiscountedPrice = Convert.ToDecimal(dr["WholesalePrice"]);
                this.iOK.Enabled = true;
            }
        }

        private void xdlgStockInventory_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1);
        }

        private void xdlgStockInventory_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1);
        }

        private void xdlgStockInventory_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.F12)
            //    this.xctlSalesFooter1.GetAmountTendered();
            if (e.KeyCode == Keys.Enter)
                this.iOK.PerformClick();
            if (e.KeyCode == Keys.Escape)
                this.iClose.PerformClick();
            if (e.KeyCode == Keys.F4)
                this.iClose.PerformClick();
        }
    }
}
