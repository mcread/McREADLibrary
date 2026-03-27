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

namespace Enterprise.Controls
{
    public partial class xdlgExInclusion : DevExpress.XtraEditors.XtraForm 
    {
        public xdlgExInclusion()
        {
            InitializeComponent();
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

    


        private void xdlgStockInventory_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.ProviderView' table. You can move, or remove it, as needed.
            // this.providerViewTableAdapter.Fill(this.enterpriseDataset.ProviderView);
            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1);
 

        }

        public void LoadData(int stockInventoryId)
        {
            var stockInv = StockInventory.GetByInventoryId((int)stockInventoryId);
            if (stockInv.ExInclusionId != null)
            {
                var ExIncl = ExInclusion.GetById((int)stockInv.ExInclusionId);
                 //         if (this.StockInventoryId != null)
                 //   this.xpDataViewStockInventory1.WhereClause += " AND StockInventoryId=" + stockInventoryId.ToString();
                this.xpDataViewStockInventory1.WhereClause = " WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
                if (ExIncl.StockClassId != null)
                    this.xpDataViewStockInventory1.WhereClause += " AND StockClassId=" + ExIncl.StockClassId.ToString();
                if (ExIncl.StockCategoryId != null)
                    this.xpDataViewStockInventory1.WhereClause += " AND StockCategoryId=" + ExIncl.StockCategoryId.ToString();
                //if (this.StockFamilyId != null)
                //    this.xpDataViewStockInventory1.WhereClause += " AND StockFamilyId=" + StockFamilyId.ToString();

                this.xpDataViewStockInventory1.LoadData();
                ExIncl = null;
            }
            stockInv = null;
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.StockInventoryId = (int)dr["StockInventoryId"];
            this.ProductDescription = dr["description"].ToString();
            this.iSelect.Enabled = true;
            this.toolStripStatusLabel1.Text = "Selected Product: " + this.ProductDescription;
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.StockInventoryId = (int)dr["StockInventoryId"];
            this.ProductDescription = dr["description"].ToString();
            this.iSelect.Enabled = true;
            this.toolStripStatusLabel1.Text = "Selected Product: " + this.ProductDescription;

        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void xdlgStockInventory_FormClosing(object sender, FormClosingEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1);
        }
    }
}
