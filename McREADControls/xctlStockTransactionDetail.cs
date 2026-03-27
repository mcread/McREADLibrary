using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
//using DB = Enterprise.DB;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering;

namespace Enterprise.Controls
{
    public partial class xctlStockTransactionDetail : DevExpress.XtraEditors.XtraUserControl
    {
        StockReceiptDetail stockReceiptDetail;
        //StockMovementLedger stockMovementLedger;
        StockInventory stockInventory;
        //StockIssuance stockIssuance;
        //StockIssuanceDetail stockIssuanceDetail;
        Stock stock;
        //VoucherDetail voucherDetail;


        private List<Package> _PackageList;
        public List<Package> PackageList
        {
            get { return _PackageList; }
            set { _PackageList = value; }
        }
        
        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }
        


        public xctlStockTransactionDetail()
        {
            InitializeComponent();
        }
        private void stockTransactionDetailBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            DataRowView dr = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (dr != null)
            {

                if (!Convert.IsDBNull(dr["UnitCost"]) && !Convert.IsDBNull(dr["Quantity"]))
                {
                    dr["TotalCost"] = Math.Round(Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]), 2);
                }
            }
        }

        private void repositoryItemLookUpEdit1_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            DataRowView dr = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (dr != null)
            {
               DataRowView sdr = this.stockInventoryLookUpBindingSource.Current as DataRowView;
                // DataRowView sdr = this.stockViewByDescriptionBindingSource.Current as DataRowView; 

                if (!Convert.IsDBNull(dr["UnitCost"]) && !Convert.IsDBNull(dr["Quantity"]))
                {
                    dr["TotalCost"] = Math.Round(Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]), 2);
                }
            }

        }



        public void SaveToReceiving(StockReceipt stockReceipt, Int32 transactionId)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                stockReceiptDetail = new StockReceiptDetail();
                stockInventory = new StockInventory();
                stockReceiptDetail.StockReceiptId = stockReceipt.StockReceiptId;
                stockReceiptDetail.ReceiptDate = Convert.ToDateTime(stockReceipt.TransactionDate);
                stockReceiptDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                stockReceiptDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                stockReceiptDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                stockReceiptDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                stockReceiptDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                stockReceiptDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                DateTime expiry = Convert.ToDateTime(drStock["ExpiryDate"]);
                if (expiry != DateTime.MinValue)
                    stockReceiptDetail.ExpiryDate = expiry;

                stockReceiptDetail.Save();
                //stockReceiptDetail.Reload();

                string criteria = "StockId=" + stockReceiptDetail.StockId.ToString();
                //stockInventory.WhereClause.StockId =Convert.ToInt32(stockReceiptDetail.StockId);
                if (!Convert.IsDBNull((drStock["PackageId"])))
                {
                    criteria += " AND PackageId=" + drStock["PackageId"].ToString();
                }
                if (!Convert.IsDBNull((drStock["TagName"])))
                {
                    criteria += " AND Tag='" + Convert.ToString(drStock["Tag"]) + "'";
                }
                // stockInventory.WhereClause.MyTop = "TOP 100";
                Session session = new Session();
                XPCollection stockInventoryList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

                StockInItem stockInItem = new StockInItem();


                //stockInItem.InventoryId =
                stockInItem.stock = stock;
                stockInItem.TransactionId = Convert.ToInt32(this.TransactionId);
                stockInItem.StockInventoryList = stockInventoryList;
                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    stockInItem.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["WholesalePrice"]))
                    stockInItem.WholesalePrice = Convert.ToDecimal(drStock["WholesalePrice"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    stockInItem.PackageId = Convert.ToInt32(drStock["PackageId"]);
                if (!Convert.IsDBNull(drStock["TagName"]))
                    stockInItem.TagName = Convert.ToString(drStock["TagName"]);
                if (!Convert.IsDBNull(drStock["WarehouseId"]))
                    stockInItem.WarehouseId = Convert.ToInt32(drStock["WarehouseId"]);
                if (!Convert.IsDBNull(drStock["IsGiveAway"]))
                    stockInItem.IsGiveAway = Convert.ToBoolean(drStock["IsGiveAway"]);
                if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                    stockInItem.StoreAsPacked = Convert.ToBoolean(drStock["StoreAsPacked"]);
                if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                    stockInItem.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                stockInItem.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
               
                stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, Convert.ToDecimal(drStock["RetailPrice"]), Convert.ToDecimal(drStock["WholesalePrice"]), Convert.ToInt32(drStock["PackageId"]), Convert.ToString(drStock["TagName"]), Convert.ToInt32(drStock["WarehouseId"]), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                stockReceiptDetail.Save();
                stockReceiptDetail.Reload();
                stockInventory = null;
                stock = null;
            }


        }

        private void repositoryItemLookUpEdit2_EditValueChanged(object sender, EventArgs e)
        {
            XPCollection packList = new XPCollection(new Session(), typeof(Package)) ;
            LookUpEdit lokup = sender as LookUpEdit;
            foreach (Package item in this.PackageList )
            {
            	if (item.StockPackageType==lokup.EditValue.ToString())
                {
                    packList.Add(item);
                }
            }
            this.packageBindingSource.DataSource = packList;
        }

        private void repositoryItemCalcEditQty_ValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["UnitCost"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(calc.Value);
                }
            }

        }

        private void repositoryItemCalcEditUnitCost_ValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["Quantity"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["Quantity"]) * Convert.ToDecimal(calc.Value);
                }
            }
        }

        private void xctlStockTransactionDetail_Load(object sender, EventArgs e)
        {
            this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
            this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
            this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
        }

        public void ImportCSV()
        {
            TextFieldParser importFile;
            String[] currentRow;
            String[] fieldName;
            importFile = McREAD.Utilities.VBFunctions.GetCSVFile();
            fieldName = importFile.ReadFields();
            Int16 i=0;
            while (!(importFile.EndOfData))
            {
                currentRow = importFile.ReadFields();
                DataRow dr;
                i++;
                dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                dr[fieldName[0]] = i;
                dr[fieldName[1]] = Convert.ToInt32(currentRow[0]);
                dr[fieldName[11]] = Convert.ToDecimal(currentRow[1]);
                dr[fieldName[12]] = Convert.ToDecimal(currentRow[2]);
                dr[fieldName[13]] = Convert.ToDecimal(dr[fieldName[11]]) * Convert.ToDecimal(dr[fieldName[12]]);
                dr[fieldName[16]] = currentRow[4];
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            }
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

            importFile = null;
            fieldName = null;
        }

        public void LoadPOStockItems(int purchaseOrderId)
        {
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows.Count > 0)
            {
                foreach (DataRow drSource in this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows)
                {
                    DataRow dr;

                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    dr["StockId"] = drSource["StockId"];
                    dr["Description"] = drSource["Description"];
                    dr["StockPackageType"] = drSource["StockPackageType"];
                    dr["Quantity"]=drSource["Quantity"];
                    dr["UnitOfMeasure"] = drSource["UnitOfMeasure"];
   dr["UnitCost"] = drSource["UnitCost"];
                    dr["TotalCost"] = drSource["TotalCost"];
     
                    dr["PackedQty"] = drSource["PackedQty"];
                    dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    dr["PackedTotalCost"] = drSource["PackedTotalCost"];

                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                }
            }

        }

    }
}

