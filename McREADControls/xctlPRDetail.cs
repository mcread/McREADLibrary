using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data;
using DevExpress.Xpo.DB ;
using DevExpress.Xpo ;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors;
using xp = Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraGrid;
using DevExpress.Utils.Menu;
using System.Xml;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using DevExpress.Data.Filtering;
using DevExpress.XtraSplashScreen;
using Enterprise.Controls.DerivedClasses;
using System.Drawing;
using System.Collections;
using DevExpress.XtraEditors.Repository;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Enterprise.Controls
{
    public partial class xctlPRDetail : DevExpress.XtraEditors.XtraUserControl
    {
        private Session _Session;
        xp.PurchaseRequestDetail prDetail;
        //VoucherDetail voucherDetail;
        xp.SalesOrderDetail soDetail;
        private int _TransactionId;
        public string SourceXPOobjectName
        {
            get; set;
        }

        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }



        public Session Session
        {
            get { return _Session; }
            set
            {
                _Session = value;
            }
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPRItemUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPRItemUpdatedEventHandler OnPRItemUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPRItemUpdatedEvent()
        {
            // Raise the event by using the () operator.
            OnPRItemUpdatedEvent(this, new EventArgs());
        }
        private double _TotalCost;
        public double TotalCost
        {
            get { return _TotalCost; }
            set
            {
                _TotalCost = value;
            }
        }

        private double _TotalPrice;
        public double TotalPrice
        {
            get { return _TotalPrice; }
            set
            {
                _TotalPrice = value;
            }
        }

        private int _TotalItems;
        public int TotalItems
        {
            get { return _TotalItems; }
            set
            {
                _TotalItems = value;
            }
        }
        public DataRow AppendStock(int? stockId = null, int? stockGenericDescriptionId = null, int? stockInventoryId = null)
        {
            DataRow dr;
            Stock stock = null;
            if (stockId != null)
                stock = Stock.GetByStockId(Convert.ToInt32(stockId));
            //if (stockInventoryId != null)
            //{
            //    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            //    this.gridView1.MoveLast();
            //    SetStockInventoryId((int)stockInventoryId);
            //}
            //else
            //{
            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            if (stock != null)
            {
                dr["StockId"] = stockId;

                dr["Description"] = stock.Description;
                dr["UnitOfMeasure"] = stock.UnitOfMeasure;
            }

            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            this.gridView1.MoveLast();
            this.colQuantity.OptionsColumn.AllowEdit = true;

            // stock = Stock.GetByStockId(stockId);

            //if (stock.IsItemTracked)
            //{
            //    int itemCount = 0;
            //    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

            //    var serialnumbers = GetSerialNumbers(stock, serialNumbers, out itemCount);
            //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialnumbers);
            //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
            //    this.colQuantity.OptionsColumn.AllowEdit = false;
            //}

            // }

            return dr;
        }

        public DataRow AppendStock(DataViewRecord drStock)
        {
            DataRow dr;
            Stock stock = null;

            if (!Convert.IsDBNull(drStock["StockId"]))
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));

            //if (stockInventoryId != null)
            //{
            //    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            //    this.gridView1.MoveLast();
            //    SetStockInventoryId((int)stockInventoryId);
            //}
            //else
            //{

            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

            if (stock != null)
            {
                dr["StockId"] = stock.StockId;
                dr["Specs"] = stock.Specs;

                dr["Description"] = stock.Description;
                dr["UnitOfMeasure"] = stock.UnitOfMeasure;
            }

            //if (!Convert.IsDBNull(drStock["Quantity"]))
            //    prDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);

            if (!Convert.IsDBNull(drStock["UnitCost"]))
                dr["UnitCost"] = Convert.ToDecimal(drStock["UnitCost"]);
            if (!Convert.IsDBNull(drStock["TotalCost"]))
                dr["TotalCost"] = Convert.ToDecimal(drStock["TotalCost"]);
            if (!Convert.IsDBNull(drStock["UnitPrice"]))
                dr["UnitPrice"] = Convert.ToDecimal(drStock["UnitPrice"]);
            if (!Convert.IsDBNull(drStock["TotalPrice"]))
                dr["TotalPrice"] = Convert.ToDecimal(drStock["TotalPrice"]);
            if (!Convert.IsDBNull(drStock["Margin"]))
                dr["Margin"] = Convert.ToDecimal(drStock["Margin"]);

            //if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
            //    prDetail.IsVAT = Convert.ToBoolean(drStock["IsTaxIncluded"]);
            //if (!Convert.IsDBNull(drStock["UnitCostIsTaxIncluded"]))
            //    prDetail.UnitCostIsTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
            //if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
            //    prDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);

            //if (!Convert.IsDBNull(drStock["UnitCostTax"]))
            //    prDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);


            //if (!Convert.IsDBNull(drStock["DeliveryLeadTime"]))
            //    prDetail.DeliveryLeadTime = Convert.ToInt32(drStock["DeliveryLeadTime"]);
            //if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
            //    prDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
            //if (!Convert.IsDBNull(drStock["PurchasePaymentTerms"]))
            //    prDetail.PurchasePaymentTerms = Convert.ToInt32(drStock["PurchasePaymentTerms"]);
            //if (!Convert.IsDBNull(drStock["CustomerReferenceDoc"]))
            //    prDetail.CustomerReferenceDoc = Convert.ToString(drStock["CustomerReferenceDoc"]);
            //if (!Convert.IsDBNull(drStock["CustomerDocReceiptDate"]))
            //    prDetail.CustomerDocReceiptDate = Convert.ToDateTime(drStock["CustomerDocReceiptDate"]);

            ////prDetail.StockId= Convert.ToInt32(drStock["StockId"]);
            //if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
            //    if (Convert.ToInt32(drStock["StockGenericDescriptionId"]) > 0)
            //        dr["StockGenericDescriptionId"] = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
            //    else
            //                dr["StockGenericDescriptionId"] = DBNull.Value;

            /*
            if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
            {
                if (Convert.ToInt32(drStock["StockGenericDescriptionId"]) > 0)
                {
                    xp.StockGenericDescription genStock = xp.StockGenericDescription.GetByStockGenericId(Convert.ToInt32(drStock["StockGenericDescriptionId"]));//genStockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                    if (genStock != null)
                    {
                        //drTrans["UnitOfMeasure"] = Convert.ToString(genStock.UnitOfMeasure);
                        dr["Description"] = Convert.ToString(genStock.Description);
                        dr["Specs"] = Convert.ToString(genStock.Specs);
                        dr["PartNumber"] = Convert.ToString(genStock.PartNumber);
                        dr["UnitOfMeasure"] = genStock.UnitOfMeasure;
                       // dr["genStockId"] = DBNull.Value;
                        
                    }
                    dr["StockGenericDescriptionId"] = Convert.ToInt32(drStock["StockGenericDescriptionId"]);

                    //if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
                    //    dr["Description"] = Convert.ToString(drStock["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
                    //else
                    //{
                    //    if (!Convert.IsDBNull(drStock["Description"]))
                    //        dr["Description"] = Convert.ToString(drStock["Description"]);
                    //    else
                    //        dr["Description"] = Convert.ToString(drStock["StockGenericDescription"]);
                    //}
                }
            }

            */

            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            this.gridControl1.RefreshDataSource();
            // this.gridView1.MoveLast();
            this.colQuantity.OptionsColumn.AllowEdit = true;

            // stock = Stock.GetByStockId(stockId);

            //if (stock.IsItemTracked)
            //{
            //    int itemCount = 0;
            //    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

            //    var serialnumbers = GetSerialNumbers(stock, serialNumbers, out itemCount);
            //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialnumbers);
            //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
            //    this.colQuantity.OptionsColumn.AllowEdit = false;
            //}

            // }

            return dr;

        }



        private double _Discount;
        public double Discount
        {
            get { return _Discount; }
            set
            {
                _Discount = value;

            }
        }
        public string WhereClause
        {
            get;
            set;
        }

        public xctlPRDetail()
        {
            InitializeComponent();
        }

        public void LoadRef()
        {
            this.WhereClause = " WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId;

            //string serverName = Enterprise.Controls.Properties.Settings.Default.ServerName;
            //string dbName = Enterprise.Controls.Properties.Settings.Default.dbName;
            //string dbUserName = Enterprise.Controls.Properties.Settings.Default.dbUserName;
            //string dbPassword = Enterprise.Controls.Properties.Settings.Default.dbPassword;
            //string sqlConn = MSSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
            //XpoDefault.DataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.DatabaseAndSchema);

            this.stockInventoryLookUpTableAdapter.Connection = Globals.DefaultSqlConnection;
            this.stockViewByDescriptionTableAdapter.Connection = Globals.DefaultSqlConnection;
            this.stockGenericDescriptionViewTableAdapter.Connection = Globals.DefaultSqlConnection;
            this.measurementUnitTableAdapter.Connection = Globals.DefaultSqlConnection;


            this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
            this.stockViewByDescriptionTableAdapter.Fill(this.enterpriseDataset.StockViewByDescription);
            this.stockGenericDescriptionViewTableAdapter.Fill(this.enterpriseDataset.StockGenericDescriptionView);
            this.measurementUnitTableAdapter.Fill(this.enterpriseDataset.MeasurementUnit);
            Session = new DevExpress.Xpo.Session();

            LoadGenericStocks();

            string strSQL = "SELECT " +
      McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription ";
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockViewbyDescription.LoadData(viewData);
            viewData = null;

            strSQL = "SELECT " +
     McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup ";
            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;
            viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockInventoryLookup.LoadData(viewData);
            viewData = null;

            //       this.xpDataViewPackage1.LoadData();
            //       this.xpDataViewPackageType1.LoadData();


        }

        private void LoadGenericStocks()
        {
            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewGenericStocks) + " FROM StockGenericDescriptionView ";
            if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
            {
                //strSQL += " ORDER BY StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim();
                this.repositoryItemSearchLookUpEditGenericDescription.DisplayMember = "StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim();
            }
            //      else
            //          strSQL += "ORDER BY StockGenericDescription ";

            SelectedData result = Session.ExecuteQuery(strSQL);
            this.xpDataViewGenericStocks.LoadData(result);
        }

        public void GetPRStockDetails(Int32 purchaseRequestId)
        {
            this.AddKeyColumn();
            this.SourceXPOobjectName = "PurchaseRequestDetail";

            // this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            //  this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //  int num = 0;
            //foreach (DataRow dr in this.enterpriseDataset.PRStockDetailsByGenericDescriptionView)
            //{
            //    num++;
            //    DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
            //    //dr["Primary_Key"] = item.FormulationDetailId;
            //    xp.Stock stock = null;
            //    if (!Convert.IsDBNull(dr["StockId"]))
            //    {
            //        stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
            //        drs["StockId"] = Convert.ToInt32(dr["StockId"]);
            //        if (stock != null)
            //            drs["Description"] = Convert.ToString(stock.Description);
            //    }
            //    else
            //    {
            //        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
            //        if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
            //            drs["Description"] = Convert.ToString(dr["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
            //        else
            //            drs["Description"] = Convert.ToString(dr["StockGenericDescription"]);
            //    }
            //    drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
            //    drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);
            //    drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];
            //    drs["Primary_Key"] = dr["PurchaseRequestDetailId"];
            //    drs["OrderNumber"] = num;
            //    this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            //}

            this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            int num = 0;

            foreach (DataRow dr in this.enterpriseDataset.PRStockDetailsByGenericDescriptionView)

            {
                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
                drs["Primary_Key"] = dr["PurchaseRequestDetailId"];
                drs["IsModified"] = false;
                xp.Stock stock = null;
                if (!Convert.IsDBNull(dr["StockId"]))
                {
                    stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    if (stock != null)
                    {
                        drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                        drs["Description"] = Convert.ToString(stock.Description);
                        drs["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                    }
                }
                else
                    drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);

                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                    {
                        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);

                        if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
                            drs["Description"] = Convert.ToString(dr["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
                        else
                        {
                            if (!Convert.IsDBNull(dr["Description"]))
                                drs["Description"] = Convert.ToString(dr["Description"]);
                            else
                                drs["Description"] = Convert.ToString(dr["StockGenericDescription"]);
                        }
                    }
                }

                drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];
                drs["OrderNumber"] = num;


                if (!Convert.IsDBNull(dr["Quantity"]))
                    drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);

                if (!Convert.IsDBNull(dr["UnitCost"]))
                    drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);

                if (!Convert.IsDBNull(dr["TotalCost"]))
                    drs["TotalCost"] = Convert.ToDecimal(dr["TotalCost"]);

                if (!Convert.IsDBNull(dr["UnitPrice"]))
                    drs["UnitPrice"] = Convert.ToDecimal(dr["UnitPrice"]);

                if (!Convert.IsDBNull(dr["TotalPrice"]))
                    drs["TotalPrice"] = Convert.ToDecimal(dr["TotalPrice"]);

                if (!Convert.IsDBNull(dr["Margin"]))
                    drs["Margin"] = Convert.ToDecimal(dr["Margin"]);

                if (!Convert.IsDBNull(dr["IsVAt"]))
                    drs["IsTaxIncluded"] = Convert.ToBoolean(dr["IsVAT"]);

                if (!Convert.IsDBNull(dr["UnitCostTax"]))
                    drs["UnitCostTax"] = Convert.ToDecimal(dr["UnitCostTax"]);

                if (!Convert.IsDBNull(dr["DeliveryLeadTime"]))
                    drs["DeliveryLeadTime"] = Convert.ToInt32(dr["DeliveryLeadTime"]);

                if (!Convert.IsDBNull(dr["DeliveryPlace"]))
                    drs["DeliveryPlace"] = Convert.ToString(dr["DeliveryPlace"]);

                if (!Convert.IsDBNull(dr["PurchasePaymentTerms"]))
                    drs["PurchasePaymentTerms"] = Convert.ToInt32(dr["PurchasePaymentTerms"]);

                if (!Convert.IsDBNull(dr["CustomerReferenceDoc"]))
                    drs["CustomerReferenceDoc"] = Convert.ToString(dr["CustomerReferenceDoc"]);

                if (!Convert.IsDBNull(dr["CustomerDocReceiptDate"]))
                    drs["CustomerDocReceiptDate"] = Convert.ToDateTime(dr["CustomerDocReceiptDate"]);

                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                    drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);

                if (!Convert.IsDBNull(dr["CustomerId"]))
                    drs["CustomerId"] = Convert.ToInt32(dr["CustomerId"]);
                if (!Convert.IsDBNull(dr["ProviderId"]))
                    drs["ProviderId"] = Convert.ToInt32(dr["ProviderId"]);

                if (!Convert.IsDBNull(dr["CostCenterId"]))
                    drs["CostCenterId"] = Convert.ToInt32(dr["CostCenterId"]);

                if (!Convert.IsDBNull(dr["Remarks"]))
                    drs["Remarks"] = Convert.ToString(dr["Remarks"]);


                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            }


        }

        private List<xp.Package> _PackageList;
        public List<xp.Package> PackageList
        {
            get { return _PackageList; }
            set { _PackageList = value; }
        }

        public bool HasItems
        {
            get
            {
                return this.stockTransactionDetailBindingSource.Count > 0;
            }
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;

            if (currentRow != null)
            {
                currentRow["IsModified"] = true;

                switch (e.Column.FieldName)
                {
                    //case "StockId":
                    //    {
                    //       xp.Stock stock = Globals.GetStockByStockId(Convert.ToInt32(e.Value)) ;//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                    //        if (stock != null)
                    //        {
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], Convert.ToString(stock.Description));
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Specs"], Convert.ToString(stock.Specs));

                    //        }
                    //    }

                    //    break;
                    case "Quantity":
                        {
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                            if (!IsNull)
                            {
                                Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                            }
                            else

                                if (Convert.ToDecimal(e.Value) > 0)
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"])) / Convert.ToDecimal(Convert.ToDecimal(e.Value)));

                            Globals.ComputeCost(this.gridView1, e);
                            Globals.ComputePrice(this.gridView1, e);
                        }
                        break;
                    case "InventoryId":
                        {
                            xp.StockInventory inv = xp.StockInventory.GetByInventoryId(Convert.ToInt32(e.Value));
                            if (inv != null)
                            {
                                xp.Stock stock = Globals.GetStockByStockId(Convert.ToInt32(inv.StockId));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                                if (stock != null)
                                {
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], Convert.ToString(stock.Description));
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], Convert.ToString(stock.StockId));
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Specs"], Convert.ToString(stock.Specs));

                                }

                                if (inv.PackageId > 0)
                                {
                                    xp.Package itemType = xp.Package.GetByPackageId((int)(inv.PackageId));

                                    if (itemType != null)
                                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(itemType.UnitOfMeasure));
                                    else
                                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                                }
                                else
                                {
                                    if (stock != null)
                                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                                }
                            }

                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(inv.UnitOfMeasure));
                            // stockInvDr = this.repositoryItemLookUpEditInvLookUp.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                            //stockInvDr = this.stockInventoryLookUpBindingSource.Current as DataRow;
                            //  stockInvDr = this.repositoryItemSearchLookUpEdit1View.GetFocusedRow()  as DataRowView;

                            // MessageBox.Show(Convert.ToString(e.Value));
                            //if (itemType != null)
                            //    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(itemType.UnitOfMeasure));
                            //else
                            //    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));

                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], stockInventory.UnitCost);
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], stockInventory.RetailPrice);
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], stockInventory.StockId);
                            ////if (package != null)
                            ////{
                            ////    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"], stockInventory.PackageId);
                            ////    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockPackageType"], package.StockPackageType);
                            ////}

                            //  xp.Stock thisStock = new xp.Stock();
                            //  thisStock = thisStock.Load(stockInventory.StockId);
                            //// this.ARSalesAccountId = Convert.ToInt32(thisStock.ARSalesAccountId);
                            //  thisStock = null;
                        }

                        break;

                    case "UnitCost":
                        {
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            bool IsTax = false;

                            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                                IsTax = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));
                            if (!IsNull)
                            {
                                Decimal qtyValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                                var lineTotalCost = Convert.ToDouble(Convert.ToDecimal(e.Value) * qtyValue);


                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(lineTotalCost));
                                if (IsTax)
                                {
                                    decimal unitCostTax = Math.Round(Convert.ToDecimal(e.Value) * (decimal)Globals.VAT_InputRate / 100, 2);
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTax"], Convert.ToDecimal(unitCostTax));
                                    decimal totalCostTaxIncluded = Math.Round((Convert.ToDecimal(e.Value) + unitCostTax) * qtyValue, 2);
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxIncluded"], Convert.ToDecimal(totalCostTaxIncluded));
                                }
                                Globals.ComputeCost(this.gridView1, e);
                                Globals.ComputePrice(this.gridView1, e);
                            }
                        }
                        break;
                    case "StockPackageType":
                        {
                            List<xp.Package> packList = new List<xp.Package>();
                            //LookUpEdit view = sender as LookUpEdit;
                            if (this.PackageList != null)
                            {
                                foreach (xp.Package item in this.PackageList)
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
                    case "UnitPrice":
                        {

                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            if (!IsNull)
                            {
                                var lineTotalCost = Convert.ToDouble(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])));
                                var lineTotalPrice = Convert.ToDouble(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], lineTotalPrice);
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], lineTotalCost);
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]))) - Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"])));
                                Globals.ComputeCost(this.gridView1, e);
                                Globals.ComputePrice(this.gridView1, e);
                            }


                        }
                        break;
                    //case "UnitPrice":
                    //    {
                    //        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                    //        if (!IsNull)
                    //        {
                    //            var lineTotalCost = Convert.ToDouble(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])));
                    //            var lineTotalPrice = Convert.ToDouble(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])));
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], lineTotalPrice);
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], lineTotalCost);
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                    //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]))) - Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"])));
                    //            Globals.ComputeCost(this.gridView1, e);
                    //            Globals.ComputePrice(this.gridView1, e);
                    //        }


                    //    }
                    //    break;
                    case "Discount":
                        {

                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            if (!IsNull)
                            {
                                // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(e.Value));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]))) - Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"])));
                                Globals.ComputeCost(this.gridView1, e);
                                Globals.ComputePrice(this.gridView1, e);
                            }


                        }
                        break;
                    case "IsTaxIncluded":
                        {
                            Globals.ComputeCost(this.gridView1, e);
                            Globals.ComputePrice(this.gridView1, e);
                        }
                        break;
                    case "IsUnitCostTaxIncluded":
                        {
                            Globals.ComputeCost(this.gridView1, e);
                            Globals.ComputePrice(this.gridView1, e);

                        }
                        break;
                    case "UnitPriceIsTaxIncluded":
                        {
                            Globals.ComputeCost(this.gridView1, e);
                            Globals.ComputePrice(this.gridView1, e);

                        }
                        break;
                }

            }
        }


        //private void ComputePrices(DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        //{
        //    Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
        //    Boolean IsNullUnitPrice = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailPrice"]));
        //    if (!IsNullQty && !IsNullUnitPrice)
        //    {
        //        var unitPriceIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));
        //        var unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailPrice"]));
        //        var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

        //        decimal unitPriceTaxExcluded = 0;
        //        decimal unitPriceTaxIncluded = 0;
        //        decimal VAT_OutputAmount = 0;
        //        decimal TotalSalesTaxAmount = 0;

        //        if (unitPrice > 0 && qty > 0)
        //        {
        //            if (!unitPriceIsTaxIncluded)
        //            {
        //                VAT_OutputAmount = Math.Round((decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate, 2);
        //                unitPriceTaxExcluded = (decimal)unitPrice;
        //                unitPriceTaxIncluded = Math.Round((decimal)unitPrice + (decimal)VAT_OutputAmount, 2);
        //            }
        //            else
        //            {
        //                VAT_OutputAmount = Math.Round((decimal)unitPrice - ((decimal)unitPrice * ((decimal)1 + (decimal)Enterprise.Controls.Globals.VAT_OutputRate)), 2);
        //                unitPriceTaxExcluded = (decimal)unitPrice - VAT_OutputAmount;
        //                unitPriceTaxIncluded = Convert.ToDecimal(unitPrice);
        //                TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);
        //            }

        //            var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
        //            var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxExcluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxIncluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxIncluded)));

        //            var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
        //            var lineTotalPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalPrice) - Convert.ToDecimal(lineTotalCost));


        //        }


        //    }
        //}


        //private void ComputeCosts(DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        //{
        //    Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
        //    Boolean IsNullUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));

        //    Boolean IsNullPackedQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
        //    Boolean IsNullPackedUnitCost = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

        //    bool IsTaxIncluded = false;

        //    if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
        //        IsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));

        //    bool unitCostIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostIsTaxIncluded"]));

        //    if (!IsNullQty && !IsNullUnitCost)
        //    {
        //        var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
        //        var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

        //        decimal unitCostTaxExcluded = 0;
        //        decimal unitCostTax = 0;
        //        decimal unitCostTaxIncluded = 0;
        //        decimal VAT_InputAmount = 0;
        //        decimal TotalSalesTaxAmount = 0;

        //        if (unitCost > 0 && qty > 0)
        //        {
        //            if (!unitCostIsTaxIncluded)
        //            {
        //                VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
        //                unitCostTaxExcluded = (decimal)unitCost;
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
        //            }
        //            else
        //            {
        //                unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost, 2);

        //            }

        //            TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

        //            var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
        //            var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTax"], Convert.ToDecimal(unitCostTax));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

        //            var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));
        //            // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

        //            // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


        //        }


        //    }

        //    if (!IsNullPackedQty && !IsNullPackedUnitCost)
        //    {
        //        var unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
        //        var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));

        //        decimal unitCostTaxExcluded = 0;
        //        decimal unitCostTax = 0;
        //        decimal unitCostTaxIncluded = 0;
        //        decimal VAT_InputAmount = 0;
        //        decimal TotalSalesTaxAmount = 0;

        //        if (unitCost > 0 && qty > 0)
        //        {
        //            if (!unitCostIsTaxIncluded)
        //            {
        //                VAT_InputAmount = Math.Round((decimal)unitCost * (decimal)Enterprise.Controls.Globals.VAT_InputRate, 2);
        //                unitCostTaxExcluded = (decimal)unitCost;
        //                unitCostTaxIncluded = Math.Round((decimal)unitCost + (decimal)VAT_InputAmount, 2);
        //            }
        //            else
        //            {

        //                unitCostTaxExcluded = ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                unitCostTax = (decimal)unitCost - ((decimal)unitCost / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

        //                VAT_InputAmount = Math.Round((decimal)unitCost - unitCostTaxExcluded, 2);
        //            }

        //            TotalSalesTaxAmount = Math.Round(VAT_InputAmount * qty, 2);

        //            var TotalCostTaxExcluded = Math.Round((decimal)qty * (decimal)unitCostTaxExcluded, 2);
        //            var TotalCostTaxIncluded = Math.Round((decimal)qty * (decimal)unitCostTaxIncluded, 2);

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTax"], Convert.ToDecimal(unitCostTax));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxExcluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitCostTaxIncluded)));
        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCostTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxIncluded)));


        //            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["VAT_InputAmount"], Convert.ToDecimal(Convert.ToDecimal(TotalSalesTaxAmount)));

        //            var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackeddTotalCost"]));
        //            // var lineTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"]));

        //            // gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Margin"], Convert.ToDecimal(lineTotalCost) - Convert.ToDecimal(lineTotalCost));


        //        }


        //    }

        //}





        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            // OnPRItemUpdatedEvent(this, new EventArgs());

        }

        private void xctlPRDetail_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.repositoryItemSearchLookUpEditCustomer.DataSource = Globals.CustomerLookUp;
                this.repositoryItemSearchLookUpEditProvider.DataSource = Globals.ProviderLookUp;
                AddIsModifiedColumn();
                LoadCostCenter();

                measurementUnitTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                packageTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pRStockDetailsViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockGenericDescriptionViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockInventoryLookUpTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockViewByDescriptionTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pRStockDetailsByGenericDescriptionViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            }
            //this.RestoreLayout();
            // LoadRef();


        }
        private List<int> deletedRows = new List<int>();

        public void SavePRDetails(Int32 purchaseRequestId, Session session)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockItem originalPRDetailEntry = null;
                PurchaseRequestDetail differencePRDetailEntry = new PurchaseRequestDetail(session);

                if (drStock != null)
                {
                    if (IsPrimaryKeyInserted)
                    {
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            if ((int)drStock["Primary_key"] > 0)
                            {
                                //originalPRDetailEntry = originalStockReceiptDetailEntry.Load(Convert.ToInt32(drStock["Primary_Key"]));
                                //if (originalStockReceiptDetailEntry.StockMovementId != null)
                                //{
                                //    var movement = StockMovementLedger.GetByStockMovementId((int)originalStockReceiptDetailEntry.StockMovementId);
                                //    nOrigInventoryId = (int)movement.StockInventoryId;
                                //    // var nOrigInv = StockInventory.GetByInventoryId();
                                //}
                                prDetail = xp.PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                //if (prDetail != null)
                                //{
                                //    originalPRDetailEntry = new stockItem();
                                //    originalPRDetailEntry.UnitCost = Convert.ToDecimal(prDetail.UnitCost);
                                //    originalPRDetailEntry.TotalCost = Convert.ToDecimal(prDetail.TotalCost);
                                //    originalPRDetailEntry.Quantity = prDetail.Quantity;                                       //  nOrigStockId = (int)originalPRDetailEntry.StockId;

                                //   // originalPRDetailEntry.PackageId = prDetail.PackageId;
                                //    //originalPRDetailEntry.StockMovementId = prDetail.StockMovementId;
                                //   // originalPRDetailEntry.InventoryId = prDetail.InventoryId;
                                //    originalPRDetailEntry.StockId = (int)prDetail.StockId;
                                //}
                            }
                        }
                    }
                    else
                    {
                        //Get stock definition details 
                        prDetail = new xp.PurchaseRequestDetail(session);
                        prDetail.PurchaseRequestId = purchaseRequestId;
                    }

                    if (prDetail == null)
                    {
                        prDetail = new xp.PurchaseRequestDetail(session);
                        prDetail.PurchaseRequestId = purchaseRequestId;
                    }

                    if (!Convert.IsDBNull(drStock["Quantity"]))
                        prDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    if (!Convert.IsDBNull(drStock["UnitCost"]))
                        prDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    if (!Convert.IsDBNull(drStock["TotalCost"]))
                        prDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    if (!Convert.IsDBNull(drStock["UnitPrice"]))
                        prDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                    if (!Convert.IsDBNull(drStock["TotalPrice"]))
                        prDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                    if (!Convert.IsDBNull(drStock["Margin"]))
                        prDetail.Margin = Convert.ToDecimal(drStock["Margin"]);

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        prDetail.IsVAT = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitCostIsTaxIncluded"]))
                        prDetail.UnitCostIsTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                        prDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);

                    if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                        prDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                    if (!Convert.IsDBNull(drStock["DeliveryLeadTime"]))
                        prDetail.DeliveryLeadTime = Convert.ToInt32(drStock["DeliveryLeadTime"]);
                    if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                        prDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    if (!Convert.IsDBNull(drStock["PurchasePaymentTerms"]))
                        prDetail.PurchasePaymentTerms = Convert.ToInt32(drStock["PurchasePaymentTerms"]);
                    if (!Convert.IsDBNull(drStock["CustomerReferenceDoc"]))
                        prDetail.CustomerReferenceDoc = Convert.ToString(drStock["CustomerReferenceDoc"]);
                    if (!Convert.IsDBNull(drStock["CustomerDocReceiptDate"]))
                        prDetail.CustomerDocReceiptDate = Convert.ToDateTime(drStock["CustomerDocReceiptDate"]);

                    //prDetail.StockId= Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                        if (Convert.ToInt32(drStock["StockGenericDescriptionId"]) > 0)
                            prDetail.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                        else
                            prDetail.StockGenericDescriptionId = null;

                    if (!Convert.IsDBNull(drStock["StockId"]))
                    {
                        if (Convert.ToInt32(drStock["StockId"]) > 0)
                            prDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                        else
                            prDetail.StockId = null;
                    }
                    else
                        prDetail.StockId = null;

                    prDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);

                    if (!Convert.IsDBNull(drStock["CustomerId"]))
                        prDetail.CustomerId = Convert.ToInt32(drStock["CustomerId"]);
                    if (!Convert.IsDBNull(drStock["ProviderId"]))
                        prDetail.ProviderId = Convert.ToInt32(drStock["ProviderId"]);

                    if (!Convert.IsDBNull(drStock["CostCenterId"]))
                        prDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);

                    if (!Convert.IsDBNull(drStock["Remarks"]))
                        prDetail.Remarks = Convert.ToString(drStock["Remarks"]);

                    prDetail.Save();
                    prDetail.Reload();

                    prDetail = null;
                }
            }
            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    session = new Session();
                    foreach (int item in deletedRows)
                    {
                        switch (this.SourceXPOobjectName)
                        {
                            case "FormulationDetail":
                                {
                                    FormulationDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = FormulationDetail.GetByFormulationDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }

                            case " StockBeginningBalanceDetail":
                                {
                                    StockBeginningBalanceDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = StockBeginningBalanceDetail.GetByStockBeginningBalanceDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                            case "PurchaseOrderDetailForStock":
                                {
                                    PurchaseOrderDetailForStock fd = new PurchaseOrderDetailForStock(session); ;
                                    if (!Convert.IsDBNull(item))
                                        fd = fd.Load(Convert.ToInt32(item));
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }

                            case "PurchaseRequestDetail":
                                {
                                    PurchaseRequestDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                            case "DeliveryDetail":
                                {
                                    Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                        }
                    }
                    session.PurgeDeletedObjects();
                }
        }


        public void SaveSODetails(int salesOrderId, Session session)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockItem originalPRDetailEntry = null;
                SalesOrderDetail differencePRDetailEntry = new SalesOrderDetail(session);

                if (drStock != null)
                {
                    if (IsPrimaryKeyInserted)
                    {
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            if ((int)drStock["Primary_key"] > 0)
                            {
                                //originalPRDetailEntry = originalStockReceiptDetailEntry.Load(Convert.ToInt32(drStock["Primary_Key"]));
                                //if (originalStockReceiptDetailEntry.StockMovementId != null)
                                //{
                                //    var movement = StockMovementLedger.GetByStockMovementId((int)originalStockReceiptDetailEntry.StockMovementId);
                                //    nOrigInventoryId = (int)movement.StockInventoryId;
                                //    // var nOrigInv = StockInventory.GetByInventoryId();
                                //}
                                soDetail = xp.SalesOrderDetail.GetBySalesOrderDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                //if (prDetail != null)
                                //{
                                //    originalPRDetailEntry = new stockItem();
                                //    originalPRDetailEntry.UnitCost = Convert.ToDecimal(prDetail.UnitCost);
                                //    originalPRDetailEntry.TotalCost = Convert.ToDecimal(prDetail.TotalCost);
                                //    originalPRDetailEntry.Quantity = prDetail.Quantity;                                       //  nOrigStockId = (int)originalPRDetailEntry.StockId;

                                //   // originalPRDetailEntry.PackageId = prDetail.PackageId;
                                //    //originalPRDetailEntry.StockMovementId = prDetail.StockMovementId;
                                //   // originalPRDetailEntry.InventoryId = prDetail.InventoryId;
                                //    originalPRDetailEntry.StockId = (int)prDetail.StockId;
                                //}
                            }
                        }
                    }
                    else
                    {
                        //Get stock definition details 
                        soDetail = new xp.SalesOrderDetail(session);
                        soDetail.SalesOrderId = SalesOrder.GetBySalesOrderId(salesOrderId);
                    }

                    if (soDetail == null)
                    {
                        soDetail = new xp.SalesOrderDetail(session);
                        soDetail.SalesOrderId = SalesOrder.GetBySalesOrderId(salesOrderId);
                    }

                    if (!Convert.IsDBNull(drStock["Quantity"]))
                        soDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    if (!Convert.IsDBNull(drStock["UnitCost"]))
                        soDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    if (!Convert.IsDBNull(drStock["TotalCost"]))
                        soDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    if (!Convert.IsDBNull(drStock["UnitPrice"]))
                        soDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                    if (!Convert.IsDBNull(drStock["TotalPrice"]))
                        soDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                    if (!Convert.IsDBNull(drStock["Margin"]))
                        soDetail.Margin = Convert.ToDecimal(drStock["Margin"]);

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        soDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitCostIsTaxIncluded"]))
                        soDetail.UnitCostIsTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                        soDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);

                    if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                        soDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                    //if (!Convert.IsDBNull(drStock["DeliveryLeadTime"]))
                    //    soDetail.DeliveryLeadTime = Convert.ToInt32(drStock["DeliveryLeadTime"]);
                    //if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                    //    soDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    //if (!Convert.IsDBNull(drStock["PurchasePaymentTerms"]))
                    //    soDetail.PurchasePaymentTerms = Convert.ToInt32(drStock["PurchasePaymentTerms"]);
                    //if (!Convert.IsDBNull(drStock["CustomerReferenceDoc"]))
                    //    soDetail.CustomerReferenceDoc = Convert.ToString(drStock["CustomerReferenceDoc"]);
                    //if (!Convert.IsDBNull(drStock["CustomerDocReceiptDate"]))
                    //    soDetail.CustomerDocReceiptDate = Convert.ToDateTime(drStock["CustomerDocReceiptDate"]);

                    //prDetail.StockId= Convert.ToInt32(drStock["StockId"]);
                    //if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                    //    soDetail.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                    if (!Convert.IsDBNull(drStock["StockId"]))
                        soDetail.StockId = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                    soDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);

                    //   if (!Convert.IsDBNull(drStock["CustomerId"]))
                    //      soDetail.CustomerId = Convert.ToInt32(drStock["CustomerId"]);
                    //if (!Convert.IsDBNull(drStock["ProviderId"]))
                    //    soDetail.ProviderId = Convert.ToInt32(drStock["ProviderId"]);

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        soDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                        soDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                        soDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                    if (!Convert.IsDBNull(drStock["CostCenterId"]))
                        soDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);



                    soDetail.Save();
                    soDetail.Reload();

                    soDetail = null;
                }
            }
            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        switch (this.SourceXPOobjectName)
                        {
                            case "FormulationDetail":
                                {
                                    FormulationDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = FormulationDetail.GetByFormulationDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }

                            case " StockBeginningBalanceDetail":
                                {
                                    StockBeginningBalanceDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = StockBeginningBalanceDetail.GetByStockBeginningBalanceDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                            case "PurchaseOrderDetailForStock":
                                {
                                    PurchaseOrderDetailForStock fd = new PurchaseOrderDetailForStock(session); ;
                                    if (!Convert.IsDBNull(item))
                                        fd = fd.Load(Convert.ToInt32(item));
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }

                            case "SalesOrderDetail":
                                {
                                    SalesOrderDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = SalesOrderDetail.GetBySalesOrderDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                            case "DeliveryDetail":
                                {
                                    Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                        fd.Delete();
                                    break;
                                }
                        }
                    }
                    session.PurgeDeletedObjects();
                }


        }


        public void SavePRDetails(Int32 purchaseRequestId, ref Dictionary<int, XPCustomObject> prDict)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (drStock != null)
                {
                    if (IsPrimaryKeyInserted)
                    {
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            if ((int)drStock["Primary_key"] > 0)
                            {
                                //originalStockReceiptDetailEntry = originalStockReceiptDetailEntry.Load(Convert.ToInt32(drStock["Primary_Key"]));
                                //if (originalStockReceiptDetailEntry.StockMovementId != null)
                                //{
                                //    var movement = StockMovementLedger.GetByStockMovementId((int)originalStockReceiptDetailEntry.StockMovementId);
                                //    nOrigInventoryId = (int)movement.StockInventoryId;
                                //    // var nOrigInv = StockInventory.GetByInventoryId();
                                //}
                                prDetail = xp.PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                                if (prDetail != null)
                                {
                                    //originalPRDetailEntry = new stockItem();
                                    //originalPRDetailEntry.UnitCost = prDetail.UnitCost;
                                    //originalPRDetailEntry.TotalCost = prDetail.TotalCost;
                                    //originalPRDetailEntry.Quantity = prDetail.QuantityIn;                                       //  nOrigStockId = (int)originalPRDetailEntry.StockId;

                                    //originalPRDetailEntry.PackageId = prDetail.PackageId;
                                    //originalPRDetailEntry.StockMovementId = prDetail.StockMovementId;
                                    //originalPRDetailEntry.InventoryId = prDetail.InventoryId;
                                    //originalPRDetailEntry.StockId = (int)prDetail.StockId;
                                }
                            }
                        }
                    }
                    else
                    {
                        //Get stock definition details 
                        prDetail = new xp.PurchaseRequestDetail();
                        prDetail.PurchaseRequestId = purchaseRequestId;
                    }
                    if (prDetail == null)
                    {
                        prDetail = new xp.PurchaseRequestDetail();
                        prDetail.PurchaseRequestId = purchaseRequestId;
                    }
                    if (!Convert.IsDBNull(drStock["Quantity"]))
                        prDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    if (!Convert.IsDBNull(drStock["UnitCost"]))
                        prDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    if (!Convert.IsDBNull(drStock["TotalCost"]))
                        prDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    if (!Convert.IsDBNull(drStock["UnitPrice"]))
                        prDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                    if (!Convert.IsDBNull(drStock["TotalPrice"]))
                        prDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                    if (!Convert.IsDBNull(drStock["Margin"]))
                        prDetail.Margin = Convert.ToDecimal(drStock["Margin"]);

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        prDetail.IsVAT = Convert.ToBoolean(drStock["IsTaxIncluded"]);

                    if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                        prDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                    if (!Convert.IsDBNull(drStock["DeliveryLeadTime"]))
                        prDetail.DeliveryLeadTime = Convert.ToInt32(drStock["DeliveryLeadTime"]);
                    if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                        prDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    if (!Convert.IsDBNull(drStock["PurchasePaymentTerms"]))
                        prDetail.PurchasePaymentTerms = Convert.ToInt32(drStock["PurchasePaymentTerms"]);
                    if (!Convert.IsDBNull(drStock["CustomerReferenceDoc"]))
                        prDetail.CustomerReferenceDoc = Convert.ToString(drStock["CustomerReferenceDoc"]);
                    if (!Convert.IsDBNull(drStock["CustomerDocReceiptDate"]))
                        prDetail.CustomerDocReceiptDate = Convert.ToDateTime(drStock["CustomerDocReceiptDate"]);

                    //prDetail.StockId= Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                        prDetail.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                    if (!Convert.IsDBNull(drStock["StockId"]))
                        prDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    prDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);

                    if (!Convert.IsDBNull(drStock["CustomerId"]))
                        prDetail.CustomerId = Convert.ToInt32(drStock["CustomerId"]);
                    if (!Convert.IsDBNull(drStock["ProviderId"]))
                        prDetail.ProviderId = Convert.ToInt32(drStock["ProviderId"]);

                    if (!Convert.IsDBNull(drStock["CostCenterId"]))
                        prDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);

                    if (!Convert.IsDBNull(drStock["Remarks"]))
                        prDetail.Remarks = Convert.ToString(drStock["Remarks"]);

                    prDetail.Save();
                    prDetail.Reload();

                    prDict.Add(prDetail.PurchaseRequestDetailId, prDetail);

                    prDetail = null;
                }
            }
            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    ////foreach (int item in deletedRows)
                    ////{
                    ////    switch (this.SourceXPOobjectName)
                    ////    {
                    ////        case "FormulationDetail":
                    ////            {
                    ////                FormulationDetail fd = null;
                    ////                if (!Convert.IsDBNull(item))
                    ////                    fd = FormulationDetail.GetByFormulationDetailId(Convert.ToInt32(item));
                    ////                if (fd != null)
                    ////                    fd.Delete();
                    ////                break;
                    ////            }
                    ////        case "StockReceiptDetail":
                    ////            {
                    ////                StockReceiptDetail fd = null;
                    ////                if (!Convert.IsDBNull(item))
                    ////                    fd = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(item));
                    ////                if (fd != null)
                    ////                {
                    ////                    stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                    ////                    if (stockInventory != null)
                    ////                    {
                    ////                        var origRcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(fd.StockReceiptDetailId);
                    ////                        stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId), StockReceipt.GetByStockReceiptId(Convert.ToInt32(fd.StockReceiptId)), null, transactionId);
                    ////                    }


                    ////                    fd.Delete();
                    ////                }
                    ////                break;
                    ////            }

                    ////        case " StockBeginningBalanceDetail":
                    ////            {
                    ////                StockBeginningBalanceDetail fd = null;
                    ////                if (!Convert.IsDBNull(item))
                    ////                    fd = StockBeginningBalanceDetail.GetByStockBeginningBalanceDetailId(Convert.ToInt32(item));
                    ////                if (fd != null)
                    ////                    fd.Delete();
                    ////                break;
                    ////            }
                    ////        case "PurchaseOrderDetailForStock":
                    ////            {
                    ////                PurchaseOrderDetailForStock fd = new PurchaseOrderDetailForStock(); ;
                    ////                if (!Convert.IsDBNull(item))
                    ////                    fd = fd.Load(Convert.ToInt32(item));
                    ////                if (fd != null)
                    ////                    fd.Delete();
                    ////                break;
                    ////            }
                    ////        case "DeliveryDetail":
                    ////            {
                    ////                Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail fd = null;
                    ////                if (!Convert.IsDBNull(item))
                    ////                    fd = Enterprise.Types.GeneratedTypes.XPO.DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(item));
                    ////                if (fd != null)
                    ////                    fd.Delete();
                    ////                break;
                    ////            }
                    ////    }
                    ////}
                    new Session().PurgeDeletedObjects();
                }


        }



        private void repositoryItemSearchLookUpEdit1_ButtonPressed(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            var test = "";
            test = e.ToString();
        }

        private void repositoryItemSearchLookUpEditStock_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {

            xdlgStock xdlgStock = new Enterprise.Controls.xdlgStock();
            xdlgStock.IsDefineGenericDescriptionOnly = true;
            xdlgStock.ShowDialog();
            if (xdlgStock.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xdlgStock.GenericStock != null)
                {
                    LoadGenericStocks();
                    e.NewValue = xdlgStock.GenericStock.StockGenericDescriptionId;
                    DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                    if (drTrans == null)
                    {
                        this.stockTransactionDetailBindingSource.AddNew();
                        // this.stockTransactionDetailBindingSource.MoveLast();
                        drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                    }
                    if (drTrans != null)
                    {
                        //   xp.StockGenericDescription stock = xp.StockGenericDescription.GetByStockGenericId(Convert.ToInt32(lokup.EditValue));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;

                        drTrans["StockGenericDescriptionId"] = Convert.ToInt32(xdlgStock.GenericStock.StockGenericDescriptionId);
                        drTrans["Description"] = Convert.ToString(xdlgStock.GenericStock.Description);
                        drTrans["Specs"] = Convert.ToString(xdlgStock.GenericStock.Specs);
                        drTrans["PartNumber"] = Convert.ToString(xdlgStock.GenericStock.PartNumber);
                        drTrans["UnitOfMeasure"] = xdlgStock.GenericStock.UnitOfMeasure;
                        //  gridView1.GetFocusedRow();
                        // ((GridView)this.gridControl1.FocusedView).SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockGenericDescriptionId"], xdlgStock.GenericStock.StockGenericDescriptionId);
                        // ((GridView)this.gridControl1.FocusedView).SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], xdlgStock.GenericStock.Description);
                        //  ((GridView)this.gridControl1.FocusedView).SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Specs"], xdlgStock.GenericStock.Specs);
                        //  ((GridView)this.gridControl1.FocusedView).SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], xdlgStock.GenericStock.UnitOfMeasure);
                        // gridView1.PostEditor();

                        this.gridView1.PostEditor();

                    }
                    // e.NewValue = xdlgStock.GenericStock.StockGenericDescriptionId;
                    e.Cancel = false;
                }
                //else if (xdlgStock.stock != null)


                //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCostTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalCostTaxExcluded)));

                this.stockGenericDescriptionViewTableAdapter.Fill(this.enterpriseDataset.StockGenericDescriptionView);

            }
            else
                e.Cancel = true;
        }

        private void repositoryItemLookUpEditUoM_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {

        }

        private void repositoryItemLookUpEditUoM_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the Unit of Measurements list ", "Update UoM List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //stockBrand = new Brand();
                xp.MeasurementUnit packType = new xp.MeasurementUnit();

                packType.Abbrevation = e.DisplayValue.ToString();
                packType.UnitOfMeasure = e.DisplayValue.ToString();
                packType.Save();
                //brandBindingSource.DataSource = brand.ToList();
                this.measurementUnitTableAdapter.Fill(this.enterpriseDataset.MeasurementUnit);
                e.Handled = true;
            }
        }

        private void repositoryItemSearchLookUpEditGenericDescription_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemSearchLookUpEditGenericDescription.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void repositoryItemSearchLookUpEditGenericDescription_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {

                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemSearchLookUpEditGenericDescription.Name, view, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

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

        private bool IsPrimaryKeyInserted = false;

        private void AddKeyColumn()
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
        }

        private void AddIsModifiedColumn()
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
        }

        private void repositoryItemSearchLookUpEditInventory_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemSearchLookUpEditInventory.Name, view);
            }
        }

        private void repositoryItemSearchLookUpEditInventory_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemSearchLookUpEditInventory.Name, view);
        }

        private void repositoryItemSearchLookUpEditStockId_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemSearchLookUpEditStockId.Name, view);
            }
        }

        private void repositoryItemSearchLookUpEditStockId_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemSearchLookUpEditStockId.Name, view);
        }

        private void gridView1_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEditStockId_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lokup = sender as SearchLookUpEdit;

            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!IsNewGenericStockAdded)
                {
                    xp.Stock stock = Globals.GetStockByStockId(Convert.ToInt32(lokup.EditValue));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                    if (stock != null)
                    {
                        if (stock.StockGenericDescriptionId > 0)
                            drTrans["StockGenericDescriptionId"] = Convert.ToInt32(stock.StockGenericDescriptionId);
                        else
                            drTrans["StockGenericDescriptionId"] = DBNull.Value;

                        drTrans["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                        drTrans["Description"] = Convert.ToString(stock.Description);
                        drTrans["Specs"] = Convert.ToString(stock.Specs);
                    }
                }
                else
                {
                    xp.StockGenericDescription stock = xp.StockGenericDescription.GetByStockGenericId(Convert.ToInt32(lokup.EditValue));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                    if (stock != null)
                    {
                        //drTrans["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                        drTrans["StockGenericDescriptionId"] = Convert.ToInt32(lokup.EditValue);
                        drTrans["Description"] = Convert.ToString(stock.Description);
                        drTrans["Specs"] = Convert.ToString(stock.Specs);
                        drTrans["PartNumber"] = Convert.ToString(stock.PartNumber);
                        drTrans["UnitOfMeasure"] = stock.UnitOfMeasure;
                        drTrans["StockId"] = DBNull.Value;
                        this.LoadRef();
                        this.gridView1.PostEditor();
                    }
                }

            }
        }

        private void repositoryItemSearchLookUpEditGenericDescription_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lokup = sender as SearchLookUpEdit;

            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                xp.StockGenericDescription stock = xp.StockGenericDescription.GetByStockGenericId(Convert.ToInt32(lokup.EditValue));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                if (stock != null)
                {
                    //drTrans["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                    drTrans["Description"] = Convert.ToString(stock.Description);
                    drTrans["Specs"] = Convert.ToString(stock.Specs);
                    drTrans["PartNumber"] = Convert.ToString(stock.PartNumber);
                    drTrans["UnitOfMeasure"] = stock.UnitOfMeasure;
                    drTrans["StockId"] = DBNull.Value;

                    this.gridView1.PostEditor();
                }
            }
        }
        public void EnableEdit(bool isEnable)
        {
            this.gridView1.OptionsBehavior.Editable = isEnable;
        }

        private void repositoryItemLookUpEditUoM_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (this.enterpriseDataset.Package.Rows.Count == 1)
            {
                DataRow dr = this.enterpriseDataset.Package.Rows[0];
                if (Convert.IsDBNull(drTrans["UnitOfMeasure"]))
                    drTrans["UnitOfMeasure"] = Convert.ToString(lokup.EditValue);
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == drTrans["UnitOfMeasure"].ToString().Trim())
                    drTrans["PackageId"] = dr["PackageId"];
            }
        }
        private string strSQL;

        bool IsNewGenericStockAdded = false;
        private void repositoryItemSearchLookUpEditStockId_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            IsNewGenericStockAdded = false;
            xdlgStock dlg = new xdlgStock();
            dlg.IsDefineGenericDescriptionOnly = true;
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                LoadGenericStocks();
                //strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription ";
                //SelectedData viewData = new Session().ExecuteQuery(strSQL);
                //this.xpDataViewStockViewbyDescription.LoadData(viewData);
                //viewData = null;

                // SelectedData result = Session.ExecuteQuery("Select Description,StockId from Stock");
                // this.xpDataViewStock.LoadData(result);
                //SelectedData result2 = Session.ExecuteQuery("Select StockGenericDescription,StockGenericDescriptionId from StockGenericDescriptionView order by StockGenericDescription");
                //this.xpDataViewGenericDescription.LoadData(result2);
                e.NewValue = dlg.GenericStock.StockGenericDescriptionId;
                IsNewGenericStockAdded = true;

            }

        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = sender as McGridView;

            if (e.Menu != null)
            {
                DXMenuItem dx;
                //if (!IsBundleMode)
                //    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode ON", toolStripToggleBundleModeItem_Click));
                //else
                //    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode OFF", toolStripToggleBundleModeItem_Click));


                if (e.HitInfo.InDataRow)
                {
                    dx = new DXMenuItem("Remove Selected Item/s", removeFromListToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Delete From Source Selected Item/s", removeFromSourceToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Clear All Items", clearItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;

                    e.Menu.Items.Add(dx);


                    //dx = new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click);
                    //dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    //e.Menu.Items.Add(dx);

                    //dx = new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click);
                    //dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    //e.Menu.Items.Add(dx);


                }

                dx = new DXMenuItem("Refresh Reference Stock Items List", refreshReferenceStockItemsListToolStripMenuItem_Click);
                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                e.Menu.Items.Add(dx);

            }



        }

        private void refreshReferenceStockItemsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to Refresh Stock Reference List", "Refresh Stock Items List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                this.LoadRef();
        }
        private void removeFromListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;


            if (dView.SelectedRowsCount > 0)
            {
                var selectedRows = dView.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = dView.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRow dr = drs[i] as DataRow;
                    if (deletedRows == null)
                        deletedRows = new List<int>();
                    dr.Delete();
                }
                IsRowValidated = true;
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }

        }


        private void removeFromSourceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;


            if (dView.SelectedRowsCount > 0)
            {
                var selectedRows = dView.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = dView.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRow dr = drs[i] as DataRow;
                    if (deletedRows == null)
                        deletedRows = new List<int>();
                    if (this.enterpriseDataset.StockTransactionDetail.Columns.Contains("Primary_Key"))
                        if (!Convert.IsDBNull(dr["Primary_Key"]))
                            deletedRows.Add(Convert.ToInt32(dr["Primary_Key"]));
                    dr.Delete();
                }
                IsRowValidated = true;
                enterpriseDataset.StockTransactionDetail.AcceptChanges();

                drs = null;
                selectedRows = null;
            }

        }

        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
            {
                //dView = this.gridControl1.DefaultView as GridView;

                deletedRows = new List<int>();
                enterpriseDataset.StockTransactionDetail.Rows.Clear();
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
            }
            else
            {
                enterpriseDataset.StockTransactionDetail1.Rows.Clear();
                enterpriseDataset.StockTransactionDetail1.AcceptChanges();


            }

        }



        public DataRowView CurrentRowSelected;
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            // GridView view = sender as GridView;
            GridView view = ((GridView)this.gridControl1.FocusedView);
            //view = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (view == null)
                view = this.gridControl1.DefaultView as GridView;

            CurrentRowSelected = view.GetFocusedRow() as DataRowView;

        }

        private void repositoryItemSearchLookUpEditCustomer_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xfrmCustomer xfrm = new xfrmCustomer();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Customer != null)
                {
                    e.NewValue = xfrm.Customer.CustomerId;
                    ((SearchLookUpEdit)(sender)).Properties.DataSource = Globals.CustomerLookUpRefresh();
                    //this.lookUpEditCustomer.Properties.DataSource = null;
                    //this.xpDataViewCustomer1.LoadData();
                    //this.lookUpEditCustomer.Properties.DataSource = this.xpDataViewCustomer1;
                    //this.lookUpEditCustomer.EditValue = xfrm.Customer.CustomerId;
                }
            }
        }

        public bool IsValid()
        {
            bool isValid = true;

            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail)
                {
                    //if (Convert.IsDBNull(dr["StockClassId"]))
                    //{
                    //    MessageBox.Show(" No Stock Class Specified for " + Convert.ToString(dr["Description"]));
                    //    isValid = false;
                    //}
                    //else
                    //{
                    if (Convert.IsDBNull(dr["UnitOfMeasure"]))
                    {
                        MessageBox.Show(" No Unit Of Measure Supplied for " + Convert.ToString(dr["Description"]));
                        isValid = false;
                    }
                    //}

                    if (Convert.IsDBNull(dr["Quantity"]))
                        dr["Quantity"] = 0;

                    if (Convert.ToInt32(dr["Quantity"]) == 0)
                    {
                        // if (IsNotify)
                        MessageBox.Show(" No Quantity specified in " + Convert.ToString(dr["Description"]));
                        isValid = false;
                    }
                }

            if (!IsRowValidated)
            {
                isValid = false;
                MessageBox.Show("Last Row Interacted Not Validated.");
            }

            return isValid;
        }

        private void repositoryItemCheckEdit1_CheckStateChanged(object sender, EventArgs e)
        {

        }

        private void repositoryItemCheckEditIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedrow["IsTaxIncluded"] = chk.Checked;
            //  gridView1.PostEditor();
            //  gridView1.UpdateCurrentRow();
            Globals.ComputePrice(ref focusedrow);//, IsBundleMode: IsBundleMode);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();

        }

        private void repositoryItemCheckEditIsZeroRate_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedrow["IsZeroRated"] = chk.Checked;
            //  gridView1.PostEditor();
            //  gridView1.UpdateCurrentRow();
            Globals.ComputePrice(ref focusedrow);//, IsBundleMode: IsBundleMode);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();

        }

        private void repositoryItemCheckEditUnitPriceIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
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

        public string SelectedHostBranchIds
        { get; set; }
        public bool HasSerializedItems { get; private set; }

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
            this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;
        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            if (e.Row != null)
            {
                if (CurrentRowSelected != null)
                {
                    if (!Convert.IsDBNull(CurrentRowSelected["StockId"]))
                    {
                        if (oldStock != null)
                        {
                            if (!Convert.ToInt32(CurrentRowSelected["StockId"]).Equals(oldStock.StockId))
                            {
                                if (MessageBox.Show($"About to change stock from {oldStock.Description}  to {newStock.Description} Allow?", "Change Stock", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    e.Valid = true;
                                    IsRowValidated = true;
                                }
                                else
                                    e.Valid = false;
                            }
                        }
                        else
                            IsRowValidated = true;
                    }

                    if (!Convert.IsDBNull(CurrentRowSelected["StockGenericDescriptionId"]))
                    {
                        if (oldGenStock != null)
                        {
                            if (!Convert.ToInt32(CurrentRowSelected["StockGenericDescriptionId"]).Equals(oldGenStock.StockGenericDescriptionId))
                            {
                                if (MessageBox.Show($"About to change generic description from {oldGenStock.Description}  to {newGenStock.Description} Allow?", "Change Stock", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    e.Valid = true;
                                    IsRowValidated = true;
                                }
                                else
                                    e.Valid = false;
                            }
                        }
                        else
                            IsRowValidated = true;
                    }
                }
                else
                    IsRowValidated = true;
            }
        }

        Stock oldStock = null;
        Stock newStock = null;
        StockGenericDescription oldGenStock = null;
        StockGenericDescription newGenStock = null;

        bool IsRowValidated = false;

        private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            McGridView view = sender as McGridView;

            if (e.Value != null)
                switch (e.Column.FieldName)
                {
                    case "StockId":
                        {
                            IsRowValidated = false;

                            if (e.OldValue != null)
                            {
                                if (!Convert.IsDBNull(e.OldValue))
                                    oldStock = Stock.GetByStockId((int)e.OldValue);
                                else
                                    oldStock = null;
                                newStock = Stock.GetByStockId(Convert.ToInt32(e.Value));
                            }

                            //DataViewRecord sdr = this.repositoryItemSearchLookUpEditStockId.GetRowByKeyValue(Convert.ToInt32(e.Value)) as DataViewRecord;
                            //if (sdr != null)
                            //{
                            //    if (e.OldValue != null)
                            //    {
                            //        if (MessageBox.Show($"About to change stock from {sdr["Description"]}  to {oldStock["Description"]} Allow?", "Change Stock", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            //        {
                            //            // e.e.Value = e.OldValue;
                            //        }
                            //    }
                            //}
                            break;
                        }

                    case "StockGenericDescriptionId":
                        {
                            IsRowValidated = false;

                            if (e.OldValue != null)
                            {
                                if (!Convert.IsDBNull(e.OldValue))
                                    oldGenStock = StockGenericDescription.GetByStockGenericId((int)e.OldValue);
                                else
                                    oldGenStock = null;
                                newGenStock = StockGenericDescription.GetByStockGenericId(Convert.ToInt32(e.Value));
                            }

                            //DataViewRecord sdr = this.repositoryItemSearchLookUpEditStockId.GetRowByKeyValue(Convert.ToInt32(e.Value)) as DataViewRecord;
                            //if (sdr != null)
                            //{
                            //    if (e.OldValue != null)
                            //    {
                            //        if (MessageBox.Show($"About to change stock from {sdr["Description"]}  to {oldStock["Description"]} Allow?", "Change Stock", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            //        {
                            //            // e.e.Value = e.OldValue;
                            //        }
                            //    }
                            //}
                            break;
                        }

                }
        }

        private void gridView1_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
         
        }

        private void gridView1_RowDeleted(object sender, DevExpress.Data.RowDeletedEventArgs e)
        {
            IsRowValidated = true;
        }

        /*
                public bool IsValid(bool IsNotify = true)
                {
                    bool IsValid = true;
                   // PurchaseOrder po = null;
                    foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail)
                    {
                        /*
                        Stock stock = null;
                        if (Convert.IsDBNull(dr["StockId"]))
                        {
                            if (IsNotify)
                                MessageBox.Show(" No Stock Id specified in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]));
                            IsValid = false;
                        }
                        else
                        {
                            stock = Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                            if (stock.IsExpiry)
                            {
                                if (Convert.IsDBNull(dr["TagName"]))
                                {
                                    if (IsNotify)
                                        MessageBox.Show(" No Expiry Date specified in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]));
                                    IsValid = false;
                                }
                                else
                                {
                                    if (!Convert.ToString(dr["TagName"]).Contains("Expiry"))
                                    {
                                        if (IsNotify)
                                            MessageBox.Show(" No Expiry Date specified in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]));
                                        IsValid = false;
                                    }
                                }
                            }
                        }



                        if (Convert.IsDBNull(dr["Quantity"]))
                            dr["Quantity"] = 0;

                        if (Convert.ToInt32(dr["Quantity"])==0)
                        {
                            if (IsNotify)
                                MessageBox.Show(" No Quantity specified in " + Convert.ToString(dr["Description"]) );
                            IsValid = false;

                        }


                                        if (Convert.ToBoolean(dr["IsSerialized"]))
                                        {
                                            //if (!Convert.IsDBNull(dr["IsDerivedStock"]))
                                            //{
                                            //    if (Convert.ToBoolean(dr["IsDerivedStock"]))
                                            //    {


                                            //    }
                                            //    else
                                            //    {

                                            //    }
                                            //}
                                            //else
                                            //{
                                            if (Convert.IsDBNull(dr["SerialNumbers"]))
                                            {
                                                if (IsNotify)
                                                {
                                                    string str = Convert.ToDecimal(dr["Quantity"]) > 1 ? "/s" : string.Empty;
                                                    MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]));
                                                }
                                                IsValid = false;
                                            }
                                            else
                                            {
                                                HasSerializedItems = true;
                                                string test1 = Convert.ToString(dr["SerialNumbers"]);
                                                if (test1.Trim().Length <= 3)
                                                {
                                                    if (IsNotify)
                                                    {
                                                        string str = Convert.ToDecimal(dr["Quantity"]) > 1 ? "/s" : string.Empty;
                                                        MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]));
                                                    }
                                                    IsValid = false;
                                                }
                                                else
                                                {
                                                    string[] serialNumbers = Convert.ToString(dr["SerialNumbers"]).Split(',');
                                                    if (serialNumbers.Length != Convert.ToInt32(dr["Quantity"]))
                                                    {
                                                        if (IsNotify)
                                                            MessageBox.Show(" Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString());
                                                        IsValid = false;
                                                    }
                                                }
                                            }
                                            // }
                                        }

                                        if (!Convert.IsDBNull(dr["PurchaseOrderId"]))
                                        {
                                            var poId = Convert.ToInt32(dr["PurchaseOrderId"]);
                                            if (po != null)
                                            {
                                                if (po.PurchaseOrderId != poId)
                                                    po = PurchaseOrder.GetByPurchaseOrderId(poId);
                                                if (po.ProviderId == providerId)
                                                {
                                                }
                                                else
                                                {
                                                    if (IsNotify)
                                                        MessageBox.Show("Supplier does not match with this entry");
                                                    IsValid = false;
                                                }
                                            }
                                            else
                                            {
                                                po = PurchaseOrder.GetByPurchaseOrderId(poId);
                                                if (po.ProviderId == providerId)
                                                {
                                                }
                                                else
                                                {
                                                    if (IsNotify)
                                                        MessageBox.Show("Supplier does not match with this entry");
                                                    IsValid = false;
                                                }
                                            }

                                        }

                    }


                    if (this.enterpriseDataset.StockTransactionDetail1.Rows.Count > 0)
                        foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail1)
                        {
                            if (dr.RowState == DataRowState.Deleted)
                            { }
                            else
                            {
                                if (Convert.IsDBNull(dr["StockId"]))
                                {
                                    MessageBox.Show(" No Stock Id specified in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]));
                                    IsValid = false;
                                }

                                if (Convert.ToBoolean(dr["IsSerialized"]))
                                {
                                    if (!Convert.IsDBNull(dr["IsDerivedStock"]))
                                    {
                                        if (Convert.ToBoolean(dr["IsDerivedStock"]))
                                        {
                                            if (!Convert.IsDBNull(dr["UnitCost"]))
                                                if (Convert.ToDecimal(dr["UnitCost"]) == 0)
                                                {
                                                    var result = MessageBox.Show(" No Cost specified in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + ", Allow this?", "No Cost Detected", MessageBoxButtons.YesNo);
                                                    if (result == DialogResult.Yes)
                                                        IsValid = true;
                                                    else
                                                        IsValid = false;
                                                }

                                        }
                                        else
                                        {

                                        }
                                    }
                                    else
                                    {
                                        if (Convert.IsDBNull(dr["SerialNumbers"]))
                                        {
                                            string str = Convert.ToDecimal(dr["Quantity"]) > 1 ? "/s" : string.Empty;
                                            MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]));
                                            IsValid = false;
                                        }
                                        else
                                        {
                                            string[] serialNumbers = Convert.ToString(dr["SerialNumbers"]).Split(',');
                                            if (serialNumbers.Length != Convert.ToInt32(dr["Quantity"]))
                                            {
                                                MessageBox.Show(" Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString());
                                                IsValid = false;
                                            }
                                        }
                                    }
                                }

                                if (!Convert.IsDBNull(dr["PurchaseOrderId"]))
                                {
                                    var poId = Convert.ToInt32(dr["PurchaseOrderId"]);
                                    if (po != null)
                                    {
                                        if (po.PurchaseOrderId != poId)
                                            po = PurchaseOrder.GetByPurchaseOrderId(poId);
                                        if (po.ProviderId == providerId)
                                        {

                                        }
                                        else
                                        {
                                            MessageBox.Show("Supplier does not match with this entry");
                                            IsValid = false;
                                        }
                                    }
                                    else
                                    {
                                        po = PurchaseOrder.GetByPurchaseOrderId(poId);
                                        if (po.ProviderId == providerId)
                                        {
                                        }
                                        else
                                        {
                                            MessageBox.Show("Supplier does not match with this entry");
                                            IsValid = false;
                                        }
                                    }



                                }


                            }
                        }


                    return IsValid;

                }
        */





    }
}
