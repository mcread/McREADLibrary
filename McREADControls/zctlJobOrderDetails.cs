using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Xml;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
//using Enterprise.DB;
using DevExpress.Xpo.DB;
using DevExpress.CodeParser;
using System.IO;

namespace Enterprise.Controls
{
    public partial class zctlJobOrderDetails : DevExpress.XtraEditors.XtraUserControl
    {
        private ICollection _StockReceiptDetailList;
        private ICollection _StockBeginningBalanceDetailList;
        private bool _IsEditMode;
        private stockItem _StockItem;
        private StockInventory _StockInventory;
        private StockConversionDetail _WholesaleToRetail;
        StockReceiptDetail stockBegBal;
        private Package package;

        //    StockMovementLedger stockMovementLedger;
        //   StockInventory stockInventory;
        //     StockIssuance stockIssuance;
        //    StockIssuanceDetail stockIssuanceDetail;
        Stock stock;
        //   VoucherDetail voucherDetail;


        public bool IsEditMode
        {
            get { return _IsEditMode; }
            set
            {
                _IsEditMode = value;
            }
        }

        public ICollection StockBeginningBalanceDetailList
        {
            get
            {
                return _StockBeginningBalanceDetailList;
            }
            set
            {
                _StockBeginningBalanceDetailList = value;
            }
        }


        public ICollection StockReceiptDetailList
        {
            get { return _StockReceiptDetailList; }
            set
            {
                _StockReceiptDetailList = value;
            }
        }


        //private McREAD.Utilities.CFunctions fn = new CFunctions();

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnItemUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnItemUpdatedEventHandler OnItemUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnItemUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnItemUpdatedEvent != null)
                OnItemUpdatedEvent(this, new EventArgs());
        }

        public StockInventory stockInventory
        {
            get { return _StockInventory; }
            set
            {
                _StockInventory = value;
            }
        }


        public StockConversionDetail storeStockDetail
        {
            get { return _WholesaleToRetail; }
            set
            {
                _WholesaleToRetail = value;
            }
        }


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



        public stockItem StockItem
        {
            get { return _StockItem; }
            set
            {
                _StockItem = value;
            }
        }


        public zctlJobOrderDetails()
        {
            InitializeComponent();
        }

     
        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["OrderNumber"]) == null)
            {
                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["OrderNumber"], gridView1.GetFocusedDataSourceRowIndex());
            }

            switch (e.Column.Name)
            {
                case "colStockId":
                    {
                        //DataRowView sdr = this.repositoryItemLookUpEditStock.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;
                        //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], sdr["UnitOfMeasure"]);
                        //if (this.StockItem != null)
                        //{
                        //    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], this.StockItem.TotalCost);
                        //    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], this.StockItem.PackTotalCost);
                        //    //colUnitCost.OptionsColumn.AllowEdit = false;

                        //}
                    }
                    break;
                case "colInventoryId":
                    {
//                        DataRowView sdr = this.repositoryItemLookUpEditStockInventory.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;
//                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], sdr["UnitOfMeasure"]);
//                        if (this.StockItem != null)
//                        {
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], Convert.ToInt32(sdr["StockId"]));
//                            Package unitType = new Package();
//                            unitType = unitType.Load(Convert.ToInt32(sdr["PackageId"]));
//                            Stock stock = new Stock();
//                            stock = stock.Load(Convert.ToInt32(sdr["StockId"]));
//                            if (stock.PackageId == Convert.ToInt32(Convert.ToInt32(sdr["PackageId"])))
//                            {
//                                //this.colPackedQty.Visible = false;
//                                //this.colPackedUnitCost.Visible = false;
//                                //this.colPackedTotalCost.Visible = false;
//                                //this.colStockPackageType.Visible = false;
//                                //this.colPackageId.Visible = false;
//                                this.colStoreAsPacked.Visible = false;
//                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StoreAsPacked"], false);


//                                //this.colQuantity.Visible = true;
//                                //this.colUnitCost.Visible = true;
//                                //this.colTotalCost.Visible = true;
//                            }
//                            else
//                            {
//                                //this.colPackedQty.Visible = true;
//                                //this.colPackedUnitCost.Visible = true;
//                                //this.colPackedTotalCost.Visible = true;
//                                //this.colStockPackageType.Visible = true;
//                                //this.colPackageId.Visible = true;
//                                this.colStoreAsPacked.Visible = true;
//                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StoreAsPacked"], true);


//                                //this.colQuantity.Visible = false;
//                                //this.colUnitCost.Visible = false;
//                                //this.colTotalCost.Visible = false;
//                            }

//                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"], Convert.ToInt32(sdr["PackageId"])); gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"],
//this.StockItem.TotalCost);
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"], this.StockItem.Quantity / unitType.NumberOfContents);

//                            decimal qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], this.StockItem.PackTotalCost);
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"], this.StockItem.PackTotalCost / qty);

//                            //colUnitCost.OptionsColumn.AllowEdit = false;
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"], this.StockItem.Quantity);
//                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], this.StockItem.UnitCost);

//                        }
                    }
                    break;
                case "colStockPackageType":
                    {
                        List<Package> packList = new List<Package>();
                        //LookUpEdit view = sender as LookUpEdit;
                        if (this.PackageList != null)
                        {
                            foreach (Package item in this.PackageList)
                            {
                                if (item.StockPackageType.ToString() == e.Value.ToString())
                                {
                                    packList.Add(item);
                                }
                            }
                            this.packageBindingSource.DataSource = packList;
                            this.repositoryItemLookUpEditPackage.DataSource = this.packageBindingSource;
                        }
                    }
                    break;
                case "colPackageId":
                    {
                        //Int16 cellValue=gridView1.GetRowCellValue(e.RowHandle,gridView1.Columns["])
                    }
                    break;
                case "colUnitCost":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                        }
                    }
                    break;
                case "colPackedQty":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
                        if (!IsNull)
                        {

                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["colPackedUnitCost"]));
                            Package package = new Package();
                            package = package.Load(Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"])));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * package.NumberOfContents));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"])) / Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]))));
                        }
                        else
                        {
                            Boolean IsNull2 = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"]));
                            if (!IsNull2)
                            {

                                Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["colPackedTotalCost"]));
                                //Package package = new Package();
                                //package = package.Load(Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"])));
                                //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                                //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * package.NumberOfContents));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"])) / Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]))));
                                //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]))));
                            }

                        }
                    }
                    break;
               
                case "colPackedUnitCost":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
                        if (!IsNull)
                        {
                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
                            Package package = new Package();
                            package = package.Load(Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"])));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"], Math.Round(Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"])) * Convert.ToDecimal(package.NumberOfContents)), 2));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"])) / Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]))));
                        }
                    }
                    break;
              
                case "colQuantity":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                        if (!IsNull && this.StockItem == null)
                        {
                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                        }
                        else
                            if (this.StockItem != null)
                                if (Convert.ToDecimal(e.Value) > 0)
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) / Convert.ToDecimal(Convert.ToDecimal(e.Value)));

                        DataRowView row = (DataRowView)gridView1.GetFocusedRow();
                        Enterprise.Controls.Globals.ComputePrice(ref row);
                        gridView1.PostEditor();
                        gridView1.UpdateCurrentRow();

                    }
                    break;
                case "UnitPrice":
                    {
                        //if (!isVariableUnitPrice)
                        //{
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                            DataRowView row = (DataRowView)gridView1.GetFocusedRow();
                            Enterprise.Controls.Globals.ComputePrice(ref row);
                            gridView1.PostEditor();
                            gridView1.UpdateCurrentRow();

                        }

                        //}
                    }
                    break;

            }
        }

        private void repositoryItemLookUpEditPackage_DoubleClick(object sender, EventArgs e)
        {
            String text = ";'";
            if (text != "")
            {

                //   if (MessageBox.Show("About to append " + this.repositoryItemLookUpEditPackage.Text + " in the list ", "Update Stock Class List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                // {
                // Package  pack = new Package();
                //pack.StockPackageType = this.gridView1.GetRowCellValue(this.StockClassIdComboBoxEdit.Text;
                // stockClass.Save();
                //stockClassBindingSource.DataSource = stockClass.ToList();
                //}
            }

        }

        public int WarehouseID
        {
            get;
            set;
        }
        public void LoadRef()
        {

         string   strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription ";
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockViewbyDescription.LoadData(viewData);
            viewData = null;

            strSQL = "SELECT " +
     McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup WHERE  WarehouseId=" + WarehouseID;
            viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockInventoryLookup.LoadData(viewData);
            viewData = null;




            this.jobTableAdapter.Fill(this.enterpriseDataset.Job); 
            this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
            this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }


     
        private void packageTypeBindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        public void LoadPOStockItems(int purchaseOrderId)
        {

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows.Count > 0)
            {
                foreach (DataRow drSource in this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows)
                {
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    if (!Convert.IsDBNull(drSource["PackageId"]))
                    {
                        Package pack = new Package();
                        pack = pack.Load(Convert.ToInt32(drSource["PackageId"]));
                        if (pack != null)
                        {
                            dr["StockPackageType"] = pack.StockPackageType;

                            dr["PackageId"] = pack.PackageId;
                        }
                    }
                    if (Convert.IsDBNull(drSource["StockId"]) && !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                        dr["Description"] = drSource["StockGenericDescription"];
                    else
                        dr["Description"] = drSource["Description"];
                    dr["StockId"] = drSource["StockId"];
                    dr["StockGenericDescriptionId"] = drSource["StockGenericDescriptionId"];
                    //   dr["Description"] = drSource["Description"];
                    dr["Quantity"] = drSource["Quantity"];
                    dr["UnitOfMeasure"] = drSource["UnitOfMeasure"];
                    dr["UnitCost"] = drSource["UnitCost"];
                    dr["TotalCost"] = drSource["TotalCost"];

                    if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    {
                        this.colPackedQty.Visible = true;
                        //this.colPackedUnitCost.Visible = true;
                        //this.colPackedTotalCost.Visible = true;
                        this.colPackageId.Visible = true;
                    }
                    dr["PackedQty"] = drSource["PackedQty"];
                    dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                }
            }

        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            DataRowView drv = e.Row as DataRowView;
            if (!Convert.IsDBNull(drv["Quantity"]))
                if (Convert.ToDecimal(drv["Quantity"]) > 0)
                    RaiseOnItemUpdatedEvent();
        }


    
             public void LoadRRStockItems(int stockReceiptId)
        {
            StockReceiptDetail stockReceiptDetail = new StockReceiptDetail();
            _StockReceiptDetailList = stockReceiptDetail.GetByStockReceiptId(stockReceiptId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            if (this.StockReceiptDetailList.Count > 0)
            {
                progressBarControl1.Visible = true;
                progressBarControl1.Reset();
                progressBarControl1.Properties.Step = 1;
                progressBarControl1.Properties.PercentView = true;
                progressBarControl1.Properties.Maximum = this.StockReceiptDetailList.Count;
                progressBarControl1.Properties.Minimum = 0;

                foreach (StockReceiptDetail drSource in StockReceiptDetailList)
                {
                    DataRow dr;
                    Package pack = new Package();
                    Stock stock = new Stock();
                    stock = stock.Load(Convert.ToInt32(drSource.StockId));
                    pack = pack.Load(Convert.ToInt32(drSource.PackageId));
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    dr["StockId"] = drSource.StockId;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    dr["Description"] = stock.Description;
                    if (pack != null)
                    {
                        dr["StockPackageType"] = pack.StockPackageType;

                        dr["PackageId"] = pack.PackageId;

                        if (pack.NumberOfContents >= 1)
                        {
                            this.colPackedQty.Visible = true;
                           // this.colPackedUnitCost.Visible = true;
                            //this.colPackedTotalCost.Visible = true;
                            this.colPackageId.Visible = true;
                            dr["PackedQty"] = drSource.QuantityIn;
                            dr["PackedUnitCost"] = drSource.UnitCost;
                            dr["PackedTotalCost"] = drSource.TotalCost;
                            if (drSource.PurchaseOrderStockId != null)
                                dr["PurchaseOrderStockId"] = drSource.PurchaseOrderStockId;
                            dr["Quantity"] = drSource.QuantityIn * pack.NumberOfContents;
                            if (drSource.TotalCost > 0)
                            {
                                dr["UnitCost"] = Convert.ToDecimal(drSource.TotalCost / (drSource.QuantityIn * pack.NumberOfContents));
                                dr["TotalCost"] = drSource.TotalCost;
                            }
                        }
                        else
                        {
                            dr["Quantity"] = drSource.QuantityIn;
                            dr["UnitOfMeasure"] = drSource.UnitOfMeasure;
                            dr["UnitCost"] = drSource.UnitCost;
                            dr["TotalCost"] = drSource.TotalCost;
                        }
                    }
                    else
                    {
                        dr["Quantity"] = drSource.QuantityIn;
                        dr["UnitOfMeasure"] = drSource.UnitOfMeasure;
                        dr["UnitCost"] = drSource.UnitCost;
                        dr["TotalCost"] = drSource.TotalCost;
                    }
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();


                }
                progressBarControl1.Visible = false;

            }

        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {

            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            //  StockInventory stockInventory = new StockInventory();
            //   stockInventory=stockInventory.Load(Convert.ToInt32(lok.EditValue ));
            //Package package = new Package() ;
            StockInventory stockInv = new StockInventory();
            stockInv = stockInv.Load(Convert.ToInt32(lok.EditValue));
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(stockInv.StockId));

            Package pack = new Package();

            pack = pack.Load(Convert.ToInt32(stockInv.PackageId));
            if (pack != null)
            {
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], pack.PackageId);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockPackageType"], pack.StockPackageType);
            }

            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], stock.UnitOfMeasure);
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);

        }

        private void repositoryItemSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            //  StockInventory stockInventory = new StockInventory();
            //   stockInventory=stockInventory.Load(Convert.ToInt32(lok.EditValue ));
            //Package package = new Package() ;
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(lok.EditValue));
            Package pack = new Package();
            // pack = pack.GetByUnitOfMeasure(stock.UnitOfMeasure, 1);
            pack = pack.Load(Convert.ToInt32(stock.PackageId));
            if (pack != null)
            {
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], pack.PackageId);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockPackageType"], pack.StockPackageType);
            }

            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], stock.UnitOfMeasure);
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);


        }

        private void repositoryItemLookUpEditPackage_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            if (e.DisplayValue != "")
            {
                DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;
                string packType = drs["StockPackageType"].ToString();
                if (packType != null)
                {
                    package = new Package();
                    package = package.GetByPackageTypeAndContents(packType, Convert.ToDecimal(e.DisplayValue));
                    if (package == null)
                    {
                        if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the Packing Contents list ", "Update Packing Quantity List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        {
                            package = new Package();
                            package.StockPackageType = drs["StockPackageType"].ToString();
                            package.NumberOfContents = Convert.ToDecimal(e.DisplayValue);
                            package.Save();
                            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, drs["StockPackageType"].ToString());

                            e.Handled = true;
                        }
                    }
                }

            }
        }

        private void repositoryItemLookUpEditPackage_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            if (lokup.EditValue != null)
            {
                DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                package = new Package();
                package = package.Load(Convert.ToInt32(lokup.EditValue));
                if (!Convert.IsDBNull(drTrans["PackedQty"]))
                {
                    drTrans["Quantity"] = Convert.ToDecimal(package.NumberOfContents) * Convert.ToDecimal(drTrans["PackedQty"]);

                    if (!Convert.IsDBNull(drTrans["PackedUnitCost"]))
                    {
                        drTrans["UnitCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) / package.NumberOfContents;
                        drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(drTrans["PackedQty"]);
                    }

                    if (!Convert.IsDBNull(drTrans["UnitCost"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                    }
                }
            }

        }

        private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        {

            LookUpEdit lokup = sender as LookUpEdit;
            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (this.enterpriseDataset.Package.Rows.Count == 1)
            {
                DataRow dr = this.enterpriseDataset.Package.Rows[0];
                string t1=this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() ;
                string t2 =drTrans["UnitOfMeasure"].ToString().Trim();
                if (t1==t2 || t2=="" )
                    drTrans["PackageId"] = dr["PackageId"];
            }
            else
            {
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() != drTrans["UnitOfMeasure"].ToString().Trim())
                {
                    this.enterpriseDataset.Package.Rows[0].Delete();
                }


            }

        }

        private void clearThisItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = gridView1.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var dr = drs[i] as DataRow;
                    dr.Delete();
                }
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }

        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {         
            {
                this.colPackedQty.Visible = true;
                //this.colPackedUnitCost.Visible = true;
                //this.colPackedTotalCost.Visible = true;
                this.colStockPackageType.Visible = true;
                this.colPackageId.Visible = true;

                this.colQuantity.Visible =true;
                this.colUnitCost.Visible = true;
                this.colTotalCost.Visible = true;
            }
        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(frmName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveLayout(string formName, bool IsSaveToCommon = false)
        {
            this.gridView1.FindFilterText = null;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(formName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(formName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        private void repositoryItemSearchLookUpEditJob_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            Job job = new Job();
            job = job.Load(Convert.ToInt32(lok.EditValue));
            if (Convert.ToBoolean(job.HasNumberSeries))
            {
                this.colStartSeries.Visible = true;
                this.colEndSeries.Visible = true;
            }
            job = null;
        }

        private bool isSwitchView = false;
        private void SwitchViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!isSwitchView)
                this.gridControl1.MainView = this.layoutView1;
            else
                this.gridControl1.MainView = this.gridView1;
            isSwitchView = !isSwitchView;
        }

        public void SaveJobOrder(JobOrder jobOrder)
        {

            foreach (DataRowView drJob in this.stockTransactionDetailBindingSource)
            {
                JobOrderDetail jobDtls = new JobOrderDetail();
                jobDtls.JobId = Convert.ToInt32(drJob["JobId"]);
                jobDtls.JobOrderId = jobOrder.JobOrderId;
                jobDtls.PackageId = Convert.ToInt32(drJob["PackageId"]);
                jobDtls.Quantity = Convert.ToDecimal(drJob["PackedQty"]);

                if (!Convert.IsDBNull(drJob["UnitPrice"]))
                    jobDtls.UnitPrice = Convert.ToDecimal(drJob["UnitPrice"]);
                if (!Convert.IsDBNull(drJob["TotalPrice"]))
                    jobDtls.TotalAmount = Convert.ToDecimal(drJob["TotalPrice"]);
                if (!Convert.IsDBNull(drJob["UnitPriceTaxExcluded"]))
                    jobDtls.UnitPriceTaxExcluded = Convert.ToDecimal(drJob["UnitPriceTaxExcluded"]);


                if (!Convert.IsDBNull(drJob["VAT_OutputAmount"]))
                    jobDtls.TotalSalesTax = Convert.ToDecimal(drJob["VAT_OutputAmount"]);
                if (!Convert.IsDBNull(drJob["UnitPriceTax"]))
                    jobDtls.UnitSalesTax = Convert.ToDecimal(drJob["UnitPriceTax"]);


                if (!Convert.IsDBNull(drJob["TotalPriceTaxIncluded"]))
                    jobDtls.TotalPriceTaxIncluded = Convert.ToDecimal(drJob["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drJob["TotalPriceTaxExcluded"]))
                    jobDtls.TotalPriceTaxExcluded = Convert.ToDecimal(drJob["TotalPriceTaxExcluded"]);

                if (!Convert.IsDBNull(drJob["Specs"]))
                    jobDtls.Specs = drJob["Specs"].ToString();
                if (!Convert.IsDBNull(drJob["StartSeries"]))
                    jobDtls.StartSeries =Convert.ToInt32(drJob["StartSeries"]);
                if (!Convert.IsDBNull(drJob["EndSeries"]))
                    jobDtls.EndSeries = Convert.ToInt32(drJob["EndSeries"]);
                if (!Convert.IsDBNull(drJob["Remarks"]))
                    jobDtls.Remarks = drJob["Remarks"].ToString();
                jobDtls.QuantityServed = 0;

                jobDtls.Save();
            }
        }

        private void repositoryItemSearchLookUpEditJob_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEditJob_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xdlgJobItem xdlg = new xdlgJobItem();
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {
                this.LoadRef();
                e.NewValue = xdlg.JobItem.JobId;
                e.Cancel = false;
            }

        }

        public void ClearEntries()
        {

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
        }


        private void repositoryItemCheckEditIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;
            focusedrow["IsTaxIncluded"] = chk.Checked;
            Globals.ComputePrice(ref focusedrow);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();

        }

        private void repositoryItemCheckEditUnitCostIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedRow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedRow["UnitCostIsTaxIncluded"] = chk.Checked;
            if (this.colUnitCost.Visible)
                Globals.ComputeCost(ref focusedRow);
            Globals.ComputePrice(ref focusedRow);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();
        }

        private void repositoryItemCheckEdit2_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedrow["UnitPriceIsTaxIncluded"] = chk.Checked;
            //  gridView1.PostEditor();
            //  gridView1.UpdateCurrentRow();
            Globals.ComputePrice(ref focusedrow);//, IsBundleMode: IsBundleMode);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();
        }

        private void repositoryItemCalcEditQty_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;

            if (Convert.ToDecimal(calc.EditValue) == 0)
            {
                DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
                Enterprise.Controls.Globals.ComputePrice(currentRow);

            }

            else
            {
                //var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], calc.EditValue);

                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * Convert.ToDecimal(calc.EditValue), 2));


            }
        }

        private void repositoryItemCalcEditPackedQty_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;

            if (Convert.ToDecimal(calc.EditValue) == 0)
            {
                DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
                Enterprise.Controls.Globals.ComputePrice(currentRow);

            }

            else
            {
                //var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackedQty"], calc.EditValue);

                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * Convert.ToDecimal(calc.EditValue), 2));


            }
        }

        private void repositoryItemCalcEditRetailPrice_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;

            if (Convert.ToDecimal(calc.EditValue) == 0)
            {
                DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
                Enterprise.Controls.Globals.ComputePrice(currentRow);

            }

            else
            {
                //var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["RetailPrice"], calc.EditValue);

                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * Convert.ToDecimal(calc.EditValue), 2));


            }
        }


        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
                this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }

            this.xpDataViewCostCenter.LoadData();

        }

        System.Xml.XmlDocument xmlDoc = null;
        System.Xml.XmlElement rootElement = null;
        FileStream fs = null;
        public string filename = Application.UserAppDataPath.ToString() + "\\SerialNumbers" + ".xml";

        System.Xml.XmlElement poElement = null;
        private void zctlJobOrderDetails_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                LoadCostCenter();
                this.WarehouseID = Globals.DefaultBranch.WarehouseId;
                //this.gridControl1.SetDefaultOptions(this, this.gridView1);
                AddIsModifiedColumn();
                //OldPurchaseOrdersList = new List<int>();
                //colStoreAsPacked.Visible = false;
                //this.colPackedQty.Visible = false;
                //this.colPackedUnitCost.Visible = false;
                //this.colPackedTotalCost.Visible = false;
                //this.colPackageId.Visible = false;

                xmlDoc = new System.Xml.XmlDocument();
                // fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                //    xmlDoc.Save(WRITER);
                //    WRITER.Close();
                FileStream writerStream = null;
                System.Xml.XmlDeclaration xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                System.Xml.XmlElement root = xmlDoc.DocumentElement;
                xmlDoc.InsertBefore(xmlDeclaration, root);
                System.Xml.XmlElement rootElement = xmlDoc.CreateElement(string.Empty, "SerialNumbers", string.Empty);
                if (poElement != null)
                    rootElement.AppendChild(poElement);
                // if (File.Exists(fileName))
                //     writerStream = new FileStream(fileName, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
            }
        }

        private bool IsPrimaryKeyInserted = false;

        /// <summary>
        /// Adds Primary Key Column
        /// </summary>
        public void AddKeyColumn()
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains("Primary_Key"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "Primary Key";
                column.ColumnName = "Primary_Key";
                column.DataType = typeof(int);

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;
                IsPrimaryKeyInserted = true;
            }
            if (!enterpriseDataset.StockTransactionDetail1.Columns.Contains("Primary_Key"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "Primary Key";
                column.ColumnName = "Primary_Key";
                column.DataType = typeof(int);

                this.enterpriseDataset.StockTransactionDetail1.Columns.Add(column);
                column = null;
                IsPrimaryKeyInserted = true;
            }
        }

        public void AddIsModifiedColumn()
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains("IsModified"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "IsModified";
                column.ColumnName = "IsModified";
                column.DataType = typeof(Boolean);
                column.DefaultValue = true;

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;
                //IsPrimaryKeyInserted = true;
            }
            if (!enterpriseDataset.StockTransactionDetail1.Columns.Contains("IsModified"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "IsModified";
                column.ColumnName = "IsModified";
                column.DataType = typeof(Boolean);
                column.DefaultValue = true;

                this.enterpriseDataset.StockTransactionDetail1.Columns.Add(column);
                column = null;
                //IsPrimaryKeyInserted = true;
            }



        }

        private void AddColumn(string columnName, Type dataType)
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = dataType;
                //column.DefaultValue = true;

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;
                //IsPrimaryKeyInserted = true;
            }
            //if (!enterpriseDataset.StockTransactionDetail1.Columns.Contains("IsModified"))
            //{
            //    DataColumn column = new DataColumn();
            //    column.Caption = "IsModified";
            //    column.ColumnName = "IsModified";
            //    column.DataType = typeof(Boolean);
            //    column.DefaultValue = true;

            //    this.enterpriseDataset.StockTransactionDetail1.Columns.Add(column);
            //    column = null;
            //    //IsPrimaryKeyInserted = true;
            //}   



        }

        private void repositoryItemMcSearchLookUpEditInventory_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            //  StockInventory stockInventory = new StockInventory();
            //   stockInventory=stockInventory.Load(Convert.ToInt32(lok.EditValue ));
            //Package package = new Package() ;
            SetStockInventoryId(Convert.ToInt32(lok.EditValue));
        }

        public bool IsGetSerials
        {
            get;
            set;
        }

        private void SetStockInventoryId(int stockInventoryId)
        {
            StockInventory stockInv = new StockInventory();
            stockInv = stockInv.Load(Convert.ToInt32(stockInventoryId));
            Stock stock = new Stock();
            stock = stock.Load(Convert.ToInt32(stockInv.StockId));

            if (stock.PackageId != null)
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stock.PackageId);

            Package pack = new Package();

            pack = pack.Load(Convert.ToInt32(stockInv.PackageId));
            if (pack != null)
            {

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], pack.PackageId);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockPackageType"], pack.StockPackageType);
            }

            //var value = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Inventoryd"]);
            //if (value==null)
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], stockInventoryId);

            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stockInv.StockId);
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], stock.UnitOfMeasure);
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], stockInv.OnHand);
            this.colQuantity.OptionsColumn.AllowEdit = false;

            if (stock.IsItemTracked)
            {
                int itemCount = 0;
                var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                string[] toBeSeparateSerialNumbers;
                var serialnumbers = GetSerialNumbers(stock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialnumbers);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsModified"], true);
                this.colQuantity.OptionsColumn.AllowEdit = false;

            }
        }

        
        private string GetSerialNumbers(Stock stock, string serialNumbers, out int itemCount, out string[] toBeSeparateSerialNumbers, bool IsEdit = true, int itemQty = 1)
        {
            return Enterprise.Controls.Globals.GetSerialNumbers(stock, serialNumbers, itemQty, out itemCount,toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, IsEdit: IsEdit);
        }

        private void repositoryItemMcSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            //  StockInventory stockInventory = new StockInventory();
            //   stockInventory=stockInventory.Load(Convert.ToInt32(lok.EditValue ));
            //Package package = new Package() ;
            if (lok.EditValue != null)
            {
                Stock stock = new Stock();
                stock = stock.Load(Convert.ToInt32(lok.EditValue));
                Package pack = new Package();
                // pack = pack.GetByUnitOfMeasure(stock.UnitOfMeasure, 1);
                pack = pack.Load(Convert.ToInt32(stock.PackageId));
                if (pack != null)
                {
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], pack.PackageId);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockPackageType"], pack.StockPackageType);
                }

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], stock.UnitOfMeasure);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], 0);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stock.StockId);

                if (stock.IsItemTracked && IsGetSerials)
                {
                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    if (serialNumbers != string.Empty && serialNumbers != null)
                    {
                        var serialNumber = serialNumbers.Split(',');
                        itemCount = serialNumber.Length;
                    }
                    string[] toBeSeparateSerialNumbers;
                    var serialnumbers = GetSerialNumbers(stock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialnumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                }

                if (stock.IsExpiry)
                {
                    GetExpiryDate(stock);
                }
            }

        }



        private void GetExpiryDate(Stock focusedStock, object expiryDate = null)
        {
            if (focusedStock != null)
            {
                Dialogs.xdlgAskForDate whatDate = new Dialogs.xdlgAskForDate();
                whatDate.dateNavigator1.ShowTodayButton = false;
                if (expiryDate != null)
                    if (!Convert.IsDBNull(expiryDate))
                        if (Convert.ToDateTime(expiryDate) != DateTime.MinValue)
                            whatDate.dateNavigator1.EditValue = Convert.ToDateTime(expiryDate);
                whatDate.layoutControlItemRef.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                whatDate.dateNavigator1.EditValue = expiryDate;
                whatDate.Text = "Expiry Date of " + Convert.ToString(focusedStock.Description);
                whatDate.ShowDialog();
                if (whatDate.DialogResult == System.Windows.Forms.DialogResult.OK)
                {
                    if (whatDate.TargetDate.Day == DateTime.DaysInMonth(whatDate.TargetDate.Year, whatDate.TargetDate.Month))
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TagName"], "Expiry: " + whatDate.TargetDate.DateAsMonthYearPart());
                    else
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TagName"], "Expiry: " + whatDate.TargetDate.ToShortDateString());

                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["ExpiryDate"], whatDate.TargetDate);
                }
            }
        }


    }
}
