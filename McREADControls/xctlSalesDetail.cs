using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.Xpo ;
using DevExpress.Utils.Menu;
using Enterprise.Types.GeneratedTypes.XPO ;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.Xpo.DB;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Controls.DerivedClasses;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
//using Enterprise.Controls.InheritedControls;

namespace Enterprise.Controls
{

    public partial class xctlSalesDetail : DevExpress.XtraEditors.XtraUserControl
    {
        double totalVAT_OutputAmount;
        double totalPriceTaxExcluded;
        double totalPriceTaxIncluded;
        bool isTaxInclude;

        private bool _IsEditMode;
        private ICollection _SalesDetailList;
        private int _ARSalesAccountId;
        private int _CompanyId;
        SalesDetail salesDetail;
        StockConversionOutDetail stockConversionOutDetail;
        JobOrderDetail jobOrderDetail;
        SalesOrderDetail salesOrderDetail;
        StockInventory stockInventory;
        Package package;
        //StockIssuanceDetail stockIssuanceDetail;
        Stock stock;

        #region "Buyer Info"

        Provider currentProvider;
        Personnel currentPersonnel;
        Contact currentContact;
        Branch currentBranch;
        Member currentMember;
        Customer currentCustomer;

        public Customer CurrentCustomer
        {
            get { return currentCustomer; }
            set
            {
                currentCustomer = value;
            }
        }


        public Member CurrentMember
        {
            get { return currentMember; }
            set
            {
                currentMember = value;
            }
        }


        public Branch CurrentBranch
        {
            get { return currentBranch; }
            set
            {
                currentBranch = value;
            }
        }


        public Contact CurrentContact
        {
            get { return currentContact; }
            set
            {
                currentContact = value;
            }
        }

        public Personnel CurrentPersonnel
        {
            get { return currentPersonnel; }
            set
            {
                currentPersonnel = value;
            }
        }

        public Client CurrentClient
        {
            get;
            set;
        }
        public Provider CurrentProvider
        {
            get { return currentProvider; }
            set
            {
                currentProvider = value;
            }
        }

        public bool IsTaxInclude
        {
            get { return isTaxInclude; }
            set
            {
                isTaxInclude = value;
            }
        }


        public Session Session
        {
            get;
            set;
        }
        #endregion




        //VoucherDetail voucherDetail;
        //private DataRow stockInvDr;

        public string ParentName
        {
            get;
            set;
        }

        public bool IsIgnoreCost
        {
            get;
            set;
        }
        public bool IsEditMode
        {
            get { return _IsEditMode; }
            set
            {
                _IsEditMode = value;
            }
        }

        public bool HasSerializedItems
        {
            get;
            set;
        }


        public ICollection SalesDetailList
        {
            get { return _SalesDetailList; }
            set
            {
                _SalesDetailList = value;
            }
        }


        public int ARSalesAccountId
        {
            get { return _ARSalesAccountId; }
            set
            {
                _ARSalesAccountId = value;
            }
        }

        public int CompanyId
        {
            get { return _CompanyId; }
            set
            {
                _CompanyId = value;
            }
        }

        public int WarehouseId
        {
            get;
            set;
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

        public bool IsGiveDiscount
        {
            get;
            set;
        }

        public bool IsCashPurchaseWithReceipt
        {
            get;
            set;
        }

        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }

        public DateTime TransactionDate
        {
            get;
            set;
        }

        public bool IsDoNotUpdateInventory
        { get; set; }

        SalesItemUpdatedEventArgs salesItemUpdatedEventArgs = new SalesItemUpdatedEventArgs();
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSalesItemUpdatedEventHandler(object sender, SalesItemUpdatedEventArgs e);

        // Declare the event.
        public event OnSalesItemUpdatedEventHandler OnSalesItemUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesItemUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesItemUpdatedEvent != null)
                OnSalesItemUpdatedEvent(this, salesItemUpdatedEventArgs);
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSalesItemSavedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSalesItemSavedEventHandler OnSalesItemSavedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSalesItemSavedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSalesItemSavedEvent != null)
                OnSalesItemSavedEvent(this, new EventArgs());
        }
        private double _TotalCost;
        public double TotalCost
        {
            get { return Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue); }
            //set
            //{
            //    _TotalCost = value;
            //}
        }

        private double _TotalPrice;
        public double TotalPrice
        {
            get { return Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue); }
            //set
            //{
            //    _TotalPrice = value;
            //}
        }


        public double TotalPriceTaxIncluded
        {
            get { return Convert.ToDouble(colTotalPriceTaxIncluded.SummaryItem.SummaryValue); }
            //set
            //{
            //    totalPriceTaxIncluded = value;
            //}
        }


        public double TotalPriceTaxExcluded
        {
            get { return Convert.ToDouble(colTotalPriceTaxExcluded.SummaryItem.SummaryValue);  }
            //set
            //{
            //    totalPriceTaxExcluded = value;
            //}
        }

        public double TotalVAT_OutputAmount
        {
            get { return Convert.ToDouble(colVAT_OutputAmount.SummaryItem.SummaryValue); }
            //set
            //{
            //    totalVAT_OutputAmount = value;
            //}
        }



        private int _TotalItems;
        public  int TotalItems
        {
            get { return Convert.ToInt32(colQuantity.SummaryItem.SummaryValue);  }
            //set
            //{
            //    _TotalItems = value;
            //}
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

        public xctlSalesDetail()
        {
            InitializeComponent();
            if (!this.IsInDesignMode())
            {
                //  this.gridView1.ParentName = this.ParentForm.Name + "." + this.Name;

                stockInventory = new StockInventory();
                package = new Package();
                if (Enterprise.Controls.Globals.CompanyAccountSetup.SalesDiscountsId == 0)
                    this.colDiscount.Visible = false;
            }
            this.Session = new Session();
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.colQuantity.DisplayFormat.FormatString = Globals.QuantityDisplayFormatString;
            StockCount = this.stockTransactionDetailBindingSource.Count;
        }

        public void LoadRef()
        {
            string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup WHERE WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            var viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockInventoryLookup.LoadData(viewData);

            //  this.stockInventoryLookUpTableAdapter.Fill(sthis.enterpriseDataset.StockInventoryLookUp); 
            strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStock) + " FROM StockViewByDescription WHERE StockId NOT in (SELECT Distinct StockId FROM StockInventory INNER JOIN Branch ON Branch.WarehouseId=StockInventory.WarehouseId WHERE StockInventory.WarehouseId=" + WarehouseId + " AND StockInventory.OnHand > 0)";
            viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStock.LoadData(viewData);

            this.xpDataViewJob.LoadData();

        }

        public void LoadStocks()
        {
            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStock) + " FROM StockViewByDescription WHERE StockId NOT in (SELECT Distinct StockId FROM StockInventory INNER JOIN Branch ON Branch.WarehouseId=StockInventory.WarehouseId)";
            var viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStock.LoadData(viewData);
        }

        private bool isVariableUnitPrice = false;

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
            // if (e.Column.Name == "colIsVarUnitPrice")

            var isVariable = gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsUnitPriceVariable"]);

            if (!Convert.IsDBNull(isVariable))
                isVariableUnitPrice = Convert.ToBoolean(isVariable);
            else
                isVariableUnitPrice = false;

            switch (e.Column.FieldName)
            {
                case "InventoryId":
                    {

                        var sellingPrice = SellingPrice.GetSpecialPrice(StockInventoryId: Convert.ToInt32(e.Value), hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, Customer: CurrentCustomer, Member: CurrentMember, Branch: CurrentBranch, Contact: CurrentContact, Personnel: CurrentPersonnel, Provider: CurrentProvider, Client: CurrentClient);

                        if (stock == null)
                        {
                            stock = Stock.GetByStockId(stockInventory.StockId);
                        }
                        // stockInvDr = this.repositoryItemLookUpEditInvLookUp.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                        //stockInvDr = this.stockInventoryLookUpBindingSource.Current as DataRow;
                        //  stockInvDr = this.repositoryItemSearchLookUpEdit1View.GetFocusedRow()  as DataRowView;

                        // MessageBox.Show(Convert.ToString(e.Value));

                        if (package != null)
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(package.UnitOfMeasure));
                        else
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));


                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"], sellingPrice != null ? !sellingPrice.IsNotVATinclusive : false);

                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], stockInventory.UnitCost);
                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], sellingPrice != null ? sellingPrice.UnitPrice : stockInventory.RetailPrice);
                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], sellingPrice != null ? sellingPrice.UnitPrice : stockInventory.RetailPrice);

                        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], stockInventory.StockId);
                        if (package != null)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"], stockInventory.PackageId);
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockPackageType"], package.StockPackageType);
                        }

                        Stock thisStock = new Stock();
                        thisStock = thisStock.Load(stockInventory.StockId);
                        this.ARSalesAccountId = Convert.ToInt32(thisStock.ARSalesAccountId);
                        thisStock = null;



                    }

                    break;
                case "Quantity":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailCost"]));
                        if (!IsNull)
                        {
                            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"])))
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]))));
                            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])))
                            {
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                            }
                            Enterprise.Controls.Globals.ComputePrice(currentRow);
                        }
                    }
                    break;

                case "UnitCost":
                    {
                        if (currentRow != null)
                            if (!Convert.IsDBNull(currentRow["Quantity"]))
                            {
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            }
                    }
                    break;
                case "RetailPrice":
                    {
                        if (!isVariableUnitPrice)
                        {
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            if (!IsNull)
                            {
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                                Enterprise.Controls.Globals.ComputePrice(currentRow);
                            }

                        }
                    }
                    break;
                case "UnitPrice":
                    {
                        if (!isVariableUnitPrice)
                        {
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            if (!IsNull)
                            {
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                                Enterprise.Controls.Globals.ComputePrice(currentRow);
                            }

                        }
                    }
                    break;
                case "Discount":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        }

                        Enterprise.Controls.Globals.ComputePrice(currentRow);
                    }
                    break;
                case "TotalPrice":
                    {
                        if (isVariableUnitPrice)
                        {
                            Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            if (!IsNull)
                            {
                                var value = e.Value;
                                var qty = gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]);

                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(Convert.ToDecimal(value) / Convert.ToDecimal(qty)));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                            }
                        }
                    }
                    break;

                case "IsTaxIncluded":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));
                        Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            var value = e.Value;
                            var isTax = Convert.ToBoolean(value);

                        }
                        Enterprise.Controls.Globals.ComputePrice(currentRow);
                        if (!IsNullQty)
                        {
                            gridView1.PostEditor();
                            gridView1.UpdateCurrentRow();
                        }


                    }
                    break;
                case "UnitPriceIsTaxIncluded":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));
                        Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            var value = e.Value;
                            var isTax = Convert.ToBoolean(value);

                        }

                        Enterprise.Controls.Globals.ComputePrice(currentRow);
                        if (!IsNullQty)
                        {
                            gridView1.PostEditor();
                            gridView1.UpdateCurrentRow();
                        }

                    }
                    break;
                //case "JobId":
                //    {
                //        Job job = Job.GetByJobId(Convert.ToInt32(e.Value));
                //        gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], job.JobDescription);
                //        break;
                //    }
            }

            currentRow = gridView1.GetFocusedDataRow();
            Enterprise.Controls.Globals.ComputePrice(currentRow);

        }

        private void ComputePrices(DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            Boolean IsNullQty = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
            Boolean IsNullUnitPrice = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
            if (!IsNullQty && !IsNullUnitPrice)
            {

                var unitPriceIsTaxIncluded = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));
                var unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                var qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

                decimal unitPriceTaxExcluded = 0;
                decimal unitPriceTaxIncluded = 0;
                decimal VAT_OutputAmount = 0;
                decimal TotalSalesTaxAmount = 0;

                if (unitPrice > 0 && qty > 0)
                {
                    if (!unitPriceIsTaxIncluded)
                    {
                        VAT_OutputAmount = Math.Round((decimal)unitPrice * (decimal)Enterprise.Controls.Globals.VAT_OutputRate, 2);
                        unitPriceTaxExcluded = (decimal)unitPrice;
                        unitPriceTaxIncluded = Math.Round((decimal)unitPrice + (decimal)VAT_OutputAmount, 2);
                    }
                    else
                    {
                        VAT_OutputAmount = Math.Round((decimal)unitPrice - ((decimal)unitPrice * ((decimal)1 + (decimal)Enterprise.Controls.Globals.VAT_OutputRate)), 2);
                        unitPriceTaxExcluded = (decimal)unitPrice - VAT_OutputAmount;
                        unitPriceTaxIncluded = Convert.ToDecimal(unitPrice);
                        TotalSalesTaxAmount = Math.Round(VAT_OutputAmount * qty, 2);

                    }

                    var TotalPriceTaxExcluded = Math.Round((decimal)qty * (decimal)unitPriceTaxExcluded, 2);
                    var TotalPriceTaxIncluded = Math.Round((decimal)qty * (decimal)unitPriceTaxIncluded, 2);

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxExcluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxExcluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxExcluded)));

                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(unitPriceTaxIncluded)));
                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPriceTaxIncluded"], Convert.ToDecimal(Convert.ToDecimal(TotalPriceTaxIncluded)));
                }
            }
        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            UpdateTotals();
            //RaiseOnSalesItemUpdatedEvent();
        }

        private void UpdateTotals()
        {
            if (salesItemUpdatedEventArgs==null)
                salesItemUpdatedEventArgs = new SalesItemUpdatedEventArgs();

            this.gridView1.UpdateSummary();
            //this.TotalItems = Convert.ToInt32(colQuantity.SummaryItem.SummaryValue);
           // this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
           //this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            if (IsGiveDiscount)
            {
                this.Discount = ComputeDiscount((decimal)Enterprise.Controls.Globals.DiscountRate);

            }
           // this.TotalPriceTaxIncluded = Convert.ToDouble(colTotalPriceTaxIncluded.SummaryItem.SummaryValue);
           // this.TotalPriceTaxExcluded = Convert.ToDouble(colTotalPriceTaxExcluded.SummaryItem.SummaryValue);
           // this.TotalVAT_OutputAmount = Convert.ToDouble(colVAT_OutputAmount.SummaryItem.SummaryValue);

            this.VATExemptSales = GetVATExemptSales();
            salesItemUpdatedEventArgs.VATExemptSales = this.VATExemptSales;

            this.VATableSales = GetVATableSales();
            salesItemUpdatedEventArgs.VATableSales = this.VATableSales;

            this.ZeroRatedSales = GetZeroRatedSales();
            salesItemUpdatedEventArgs.ZeroRatedSales = this.ZeroRatedSales;

            salesItemUpdatedEventArgs.VATAmount = Convert.ToDecimal(this.colVAT_OutputAmount.SummaryItem.SummaryValue); 

            RaiseOnSalesItemUpdatedEvent();

        }

        public decimal GetVATExemptSales()
        {
            decimal totalVATExemptSales = 0;
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (dr.RowState != DataRowState.Deleted && dr.RowState != DataRowState.Detached)
                {
                    if (!Convert.IsDBNull(dr["InventoryId"]))
                    {
                        stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(dr["InventoryId"]));
                        if (stockInventory != null)
                            if (stockInventory.IsRetailPriceVATExclusive)
                            {
                                //if (!Convert.IsDBNull(dr["IsTaxIncluded"]))
                                //    if (!Convert.ToBoolean(dr["IsTaxIncluded"]))
                                //    {
                                totalVATExemptSales += Convert.ToDecimal(dr["TotalPrice"]);
                                // }
                            }
                    }
                }
            }




            return totalVATExemptSales;
        }

        public decimal GetZeroRatedSales()
        {
            decimal totalZeroRatedSales = 0;
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (dr.RowState != DataRowState.Deleted && dr.RowState != DataRowState.Detached)

                    if (!Convert.IsDBNull(dr["IsZeroRated"]))
                        if (Convert.ToBoolean(dr["IsZeroRated"]))
                        {
                            totalZeroRatedSales += Convert.ToDecimal(dr["TotalPrice"]);
                        }

            }




            return totalZeroRatedSales;
        }

        public decimal GetVATableSales()
        {
            decimal totalVATableSales = 0;
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (dr.RowState != DataRowState.Deleted && dr.RowState != DataRowState.Detached)
                    if (!Convert.IsDBNull(dr["IsTaxIncluded"]))
                        if (Convert.ToBoolean(dr["IsTaxIncluded"]))
                        {
                            totalVATableSales += Convert.ToDecimal(dr["TotalPriceTaxExcluded"]);
                        }
            }

            return totalVATableSales;
        }
        public double ComputeDiscount(decimal discountRate)
        {
            StockInventory stockInventory = null;
            decimal totalDiscount = 0;
            decimal totalVATExemptSales = 0;
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (drStock.RowState != DataRowState.Deleted && drStock.RowState != DataRowState.Detached)
                {
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        //Get stock definition details 
                        stockInventory = null;
                        stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));
                        if (stockInventory != null)
                            if (!stockInventory.IsGiveNoDiscount)
                            {
                                totalVATExemptSales += Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);
                            }
                    }
                }
            }

            totalDiscount = Math.Round(totalVATExemptSales * discountRate, 2);

            return Convert.ToDouble(totalDiscount);
        }


        public void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI)
        {

            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (drStock.RowState != DataRowState.Deleted && drStock.RowState != DataRowState.Detached)
                {
                    //Get stock definition details 
                    stockInventory = new StockInventory();
                    stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));
                    if (Convert.ToBoolean(stockInventory.IsConsigned))
                    {
                        int nStop = stockInventory.Tag.IndexOf("-");
                        string cRcptId = stockInventory.Tag.Substring(0, nStop);
                        StockReceiptDetail rcptDtl = new StockReceiptDetail();
                        rcptDtl = rcptDtl.Load(Convert.ToInt32(cRcptId));

                        if (rcptDtl != null)
                        {

                            StockReceipt rcptHdr = new StockReceipt();
                            Personnel seller = new Personnel();
                            rcptHdr = rcptHdr.Load(Convert.ToInt32(rcptDtl.StockReceiptId));
                            seller = seller.Load(Convert.ToInt32(sales.SaleTransactedBy));

                            DocumentLog docLog = new DocumentLog();
                            VoucherHeader voucherHeader = new VoucherHeader();
                            voucherHeader.DocumentId = docLog.GetNextDocNo("APV", Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(sales.TransactionDate), Convert.ToInt32(Globals.DefaultBranch.BranchId), lastDocReference: sales.ReferenceDoc);

                            voucherHeader.TransactionId = sales.TransactionId;
                            voucherHeader.TransactionDate = sales.TransactionDate;
                            voucherHeader.ProviderId = rcptHdr.ProviderId;
                            voucherHeader.DatePrepared = DateTime.Now;
                            voucherHeader.Particulars = "Stock Purchase On Account";
                            voucherHeader.IsValidated = true;
                            voucherHeader.IsCancelled = false;
                            voucherHeader.PreparedBy = seller.FirstName;
                            voucherHeader.Save();

                            CompanyAccountingSetup accSetup = Enterprise.Controls.Globals.CompanyAccountSetup;
                            // accSetup = accSetup.Load(Convert.ToInt32(CompanyId));

                            VoucherDetail voucherDetail = new VoucherDetail();
                            voucherDetail.VoucherId = voucherHeader.VoucherId;
                            voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                            voucherDetail.ProviderId = voucherHeader.ProviderId;
                            voucherDetail.IsCancelled = false;
                            voucherDetail.Debit = Convert.ToDecimal(rcptDtl.UnitCost);
                            voucherDetail.Credit = 0;
                            voucherDetail.AccountId = accSetup.PurchasesTradeId;
                            voucherDetail.Save();
                            //voucherDetail.Commit();


                            voucherDetail.VoucherDetailId = 0;
                            voucherDetail.Debit = 0;
                            voucherDetail.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                            // if (xctlSupplierHeader1.PurchaseIsCash)
                            // {
                            //    voucherDetail.ProviderId = accSetup.CashOnHandId;
                            // }
                            // else if ((xctlSupplierHeader1.PurchaseIsCredit))
                            // {
                            voucherDetail.AccountId = accSetup.AccountsPayableId;
                            // }

                            voucherDetail.Save();


                            //JournalHeader journalHeader = new JournalHeader();
                            //journalHeader.DocumentId = voucherHeader.DocumentId;
                            //journalHeader.TransactionId = voucherHeader.TransactionId;
                            //journalHeader.TransactionDate = voucherHeader.TransactionDate;
                            //journalHeader.VoucherId = voucherHeader.VoucherId;
                            //journalHeader.Particulars = "Purchases";
                            //journalHeader.IsCancelled = false;
                            //journalHeader.Save();

                            //voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
                            //voucherHeader.Save();

                            //JournalDetail journalDetail = new JournalDetail();
                            //journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
                            //journalDetail.ProviderId = voucherHeader.ProviderId;
                            //journalDetail.IsCancelled = false;
                            //journalDetail.Debit = Convert.ToDecimal(rcptDtl.UnitCost);
                            //journalDetail.Credit = 0;
                            //journalDetail.AccountId = Convert.ToInt32(accSetup.PurchasesTradeId);
                            //journalDetail.Save();

                            //journalDetail.JournalDetailId = 0;
                            //journalDetail.Debit = 0;
                            //journalDetail.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                            ////if (xctlSupplierHeader1.PurchaseIsCash)
                            ////{
                            ////    journalDetail.ProviderId = Convert.ToInt32(accSetup.CashOnHandId);
                            ////}
                            ////else if ((xctlSupplierHeader1.PurchaseIsCredit))
                            ////{
                            //journalDetail.AccountId = Convert.ToInt32(accSetup.AccountsPayableId);
                            ////}
                            //journalDetail.Save();

                            //Save to Accounts payable Register

                            AccountsPayable ap = new AccountsPayable();
                            ap.DocumentId = Convert.ToInt32(voucherHeader.DocumentId);
                            ap.Amount = rcptDtl.UnitCost;
                            ap.ProviderId = rcptHdr.ProviderId;
                            ap.Reference = "Sales#" + sales.SalesHeaderId.ToString();
                            ap.DueDate = sales.TransactionDate;
                            ap.TransactionDate = sales.TransactionDate;
                            ap.AmountPaid = 0;
                            ap.Balance = rcptDtl.UnitCost;
                            ap.Save();


                            ProviderLedger apl = new ProviderLedger();
                            apl.DocumentId = Convert.ToInt32(voucherHeader.DocumentId);
                            apl.DocReference = ap.Reference;
                            apl.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                            apl.CurrentBalance = Convert.ToDecimal(rcptDtl.UnitCost);
                            apl.Debit = 0;
                            apl.ProviderId = Convert.ToInt32(ap.ProviderId);
                            apl.Posted = DateTime.Now;
                            apl.PostedBy = sales.SaleTransactedBy;
                            apl.TransactionDate = Convert.ToDateTime(sales.TransactionDate);
                            apl.Save();

                        }

                        IsSaved = true;

                    }
                }
            }
        }

        public int StockCount
        { get; set; }


        public bool IsValid(DateTime TransactionDate)
        {
            bool IsValid = true;
            TimeSpan timeElapsed = DateTime.Now.Subtract(TransactionDate);
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail)
                {
                    

                    if ((Convert.IsDBNull(dr["StockId"]) && Convert.IsDBNull(dr["InventoryId"])) && Convert.IsDBNull(dr["JobId"]))
                    {
                        MessageBox.Show(" Stock ID is missing " + Convert.ToString(dr["Description"]));
                        IsValid = false;
                    }
                    if (Convert.IsDBNull(dr["Quantity"]))
                    {
                        MessageBox.Show(" No Quantity Supplied for " + Convert.ToString(dr["Description"]));
                        IsValid = false;
                    }

                    if (!Convert.IsDBNull(dr["Quantity"]))
                    {
                        if (Convert.ToDecimal(dr["Quantity"]) == 0)
                        {
                            MessageBox.Show(" No Quantity Supplied for " + Convert.ToString(dr["Description"]));
                            IsValid = false;
                        }
                    }

                    if (Convert.ToBoolean(dr["IsSerialized"]))
                    {
                        if (Convert.IsDBNull(dr["SerialNumbers"]))
                        {
                            string str = Convert.ToDecimal(dr["Quantity"]) > 1 ? "/s" : string.Empty;
                            if (timeElapsed.TotalDays > Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal)
                            {
                                DialogResult result = MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]) + ", Allow this entry even if no serial number/s specified?", "Serial Number Problem", MessageBoxButtons.YesNo);
                                if (result == DialogResult.Yes)
                                    IsValid = true;
                                else
                                    IsValid = false;
                            }
                            else
                            {
                                MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]));
                                IsValid = false;
                            }
                        }
                        else
                        {
                            HasSerializedItems = true;
                            string[] serialNumbers = Convert.ToString(dr["SerialNumbers"]).Split(',');
                            int qty = Convert.ToInt32(dr["Quantity"]);
                            if (serialNumbers.Length != qty)
                            {
                                //string msg1 =  " Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString();
                                MessageBox.Show(" Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString());
                                IsValid = false;
                            }
                        }
                    }

                }
            else
            {
                MessageBox.Show(" No Item/s Encoded");
                IsValid = false;
            }

            return IsValid;
        }



        public decimal SaveToSales(SalesHeader salesHeader, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null)
        {
            // progressPanel1.Visible = true;
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCount = this.stockTransactionDetailBindingSource.Count;
            StockCategory stockCategory;
            decimal consignedAmount = 0;
            int count = 0;
            items = "";
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                //Get stock definition details 
                salesDetail = new SalesDetail();
                salesDetail.SalesHeaderId = salesHeader.SalesHeaderId;
                if (!Convert.IsDBNull(drStock["StockId"]))
                {
                    salesDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    stock = new Stock();
                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                }
                //  stockCategory = new StockCategory();
                // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                if (!Convert.IsDBNull(drStock["TransactionDate"]))
                    salesDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                if (!Convert.IsDBNull(drStock["Time"]))
                    salesDetail.Time = Convert.ToInt32(drStock["Time"]);
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    salesDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                if (!Convert.IsDBNull(drStock["JobId"]))
                    salesDetail.JobId = Convert.ToInt32(drStock["JobId"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    salesDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    salesDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                salesDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);


                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    salesDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    salesDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);


                salesDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                salesDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);
                salesDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);

                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    salesDetail.TotalSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                //if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                //{
                //    salesDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                //}

                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    salesDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    salesDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                salesDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                salesDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesDetail.Margin = salesDetail.TotalAmount - salesDetail.TotalCost;
                salesDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    salesDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                    salesDetail.StockDescription = Convert.ToString(drStock["Description"]);
                salesDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                salesDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;

                salesDetail.MachineName = Convert.ToString(drStock["MachineName"]);

                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                {
                    if (!Convert.IsDBNull(drStock["IsSelected"]))
                        salesDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    else
                        salesDetail.IsTakeOut = false;
                }

                if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    salesDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                    salesDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);

                if (!Convert.IsDBNull(drStock["JobOrderDetailId"]))
                    salesDetail.JobOrderDetailId = Convert.ToInt32(drStock["JobOrderDetailId"]);
               
                if (!Convert.IsDBNull(drStock["StockMovementId"]))
                    salesDetail.StockMovementId = Convert.ToInt32(drStock["StockMovementId"]);


                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    salesDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    salesDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    salesDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);


                salesDetail.Save();
                salesDetail.Reload();

                if (salesDetail.SalesOrderDetailId != null)
                {
                    var soDetail = SalesOrderDetail.GetBySalesOrderDetailId((int)salesDetail.SalesOrderDetailId);
                    if (soDetail != null)
                    {
                        soDetail.QuantityServed += salesDetail.Quantity;
                        if (soDetail.QuantityServed == soDetail.Quantity)
                        {
                            soDetail.IsServed = true;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                        }
                        else
                        {
                            soDetail.IsServed = false;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                        }

                        soDetail.Save();
                        soDetail.Reload();
                    }
                }

                if (salesDetail.JobOrderDetailId != null)
                {
                    var soDetail = JobOrderDetail.GetByJobOrderDetailId((int)salesDetail.JobOrderDetailId);
                    if (soDetail != null)
                    {
                        soDetail.QuantityServed += salesDetail.Quantity;
                        if (soDetail.QuantityServed == soDetail.Quantity)
                        {
                            soDetail.IsServed = true;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                        }
                        else
                        {
                            soDetail.IsServed = false;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                        }

                        soDetail.Save();
                        soDetail.Reload();
                    }
                }



                if (salesDetail.DeliveryDetailId != null)
                {
                    var drDetail = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(salesDetail.DeliveryDetailId));
                    if (drDetail != null)
                    {
                        var stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(drDetail.StockMovementId));
                        if (stockMovementLedger != null)
                        {
                            stockMovementLedger.Remarks = "DocNo: " + salesDocInfo.DocNo + ", Sales Doc#:" + salesDocInfo.DocumentId.ToString() + ", SalesDetail#:" + salesDetail.SalesDetailId.ToString();
                            stockMovementLedger.Save();
                            stockMovementLedger.Reload();

                            // salesDetail.StockMovementId = drDetail.StockMovementId;
                            // salesDetail.Save();
                            // salesDetail.Reload();

                            if (stock.IsItemTracked)
                            {
                                Enterprise.Controls.Globals.UpdateItemTracking(stock: stock, stockInventory: StockInventory.GetByInventoryId((int)stockMovementLedger.StockInventoryId), Convert.ToString(drStock["SerialNumbers"]), salesHeader, salesDetail, Enterprise.Controls.Globals.ItemStatus.Sold, stockMovementLedgerId: stockMovementLedger.StockMovementId);
                            }
                        }
                    }

                }


                if (IsAllowSpecialPrice)
                {
                    SellingPrice.SetSpecialPrice(StockInventoryId: salesDetail.InventoryId,
                        sellingPrice: salesDetail.UnitPrice,
                        IsNotVATinclusive: true, DocumentId: salesHeader.DocumentId,
                        hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId,
                         CustomerId: salesHeader.CustomerId, MemberId: salesHeader.MemberId,
                         BranchId: salesHeader.BranchId, ContactId: salesHeader.ContactId,
                         PersonnelId: salesHeader.PersonnelId, ProviderId: salesHeader.ProviderId);
                }


                if (count > 0)
                    items += ", (" + Convert.ToInt32(salesDetail.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(salesDetail.Quantity) + ") ";
                if (stock != null)
                    if (stock.ShortDescription != null)
                        items += stock.ShortDescription;
                    else
                        items += stock.Description;

                count++;

                if (salesDetail.InventoryId > 0 && salesDetail.DeliveryDetailId == null)
                {
                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry && Globals.IsUpdateInventoryOnSales)
                    {
                        //     if (stockCategory.IsActive && stock.IsActive)
                        if (stock.IsActive && !stock.IsDerivedStock)
                        {
                            //  stockInventory = new StockInventory();
                            if (stock.ParentStockCode != null)
                            {
                                stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                                stock = Stock.GetByStockCode(stock.ParentStockCode);
                                salesDetail.InventoryId = stockInventory.StockInventoryId;
                            }
                            else
                            {
                                if (!Convert.IsDBNull(drStock["InventoryId"]))
                                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));
                            }

                            if (stockInventory != null)
                                if (stockInventory.IsOnline)
                                {
                                    StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                    if (stockMovementLedger.LastStockMovementId != null)
                                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                    if (stockMovementLedger != null)
                                    {
                                        if (stockMovementLedger.TransactionDate.Date <= salesHeader.TransactionDate.Date)
                                            stockInventory.Update(salesDetail, stock, salesHeader);
                                    }
                                    else
                                        stockInventory.Update(salesDetail, stock, salesHeader);

                                    if (Convert.ToBoolean(drStock["IsConsigned"]))
                                        consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);

                                    if (stock.IsItemTracked)
                                    {
                                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: Convert.ToString(drStock["SerialNumbers"]), stockHeader: salesHeader, stockDetail: salesDetail, Enterprise.Controls.Globals.ItemStatus.Sold);
                                    }

                                }
                        }
                    }
                }

                stockInventory = null;
                stock = null;
                StockCount--;
                RaiseOnSalesItemSavedEvent();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            progressBarControl1.Visible = false;
            IsSaved = true;

            return consignedAmount;
            // progressPanel1.Visible = false;
        }


        public decimal SaveToStockConversionOutDetail(StockConversion StockConversion, DataRowView mergeIntoStockRow,  Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null)
        {
            // progressPanel1.Visible = true;
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCount = this.stockTransactionDetailBindingSource.Count;
            StockCategory stockCategory;
            decimal consignedAmount = 0;
            int count = 0;
            items = "";
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                //Get stock definition details 
                stockConversionOutDetail = new StockConversionOutDetail();
                stockConversionOutDetail.StockConversionId = StockConversion.StockConversionId;
                if (!Convert.IsDBNull(drStock["StockId"]))
                {
                    stockConversionOutDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    stock = new Stock();
                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                }
                //  stockCategory = new StockCategory();
                // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                if (!Convert.IsDBNull(drStock["TransactionDate"]))
                    stockConversionOutDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                if (!Convert.IsDBNull(drStock["Time"]))
                    stockConversionOutDetail.Time = Convert.ToInt32(drStock["Time"]);
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    stockConversionOutDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                if (!Convert.IsDBNull(drStock["JobId"]))
                    stockConversionOutDetail.JobId = Convert.ToInt32(drStock["JobId"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    stockConversionOutDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    stockConversionOutDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                stockConversionOutDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                stockConversionOutDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                stockConversionOutDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);


                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    stockConversionOutDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    stockConversionOutDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);


                stockConversionOutDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                stockConversionOutDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);
                stockConversionOutDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);

                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    stockConversionOutDetail.TotalSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                //if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                //{
                //    stockConversionOutDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                //}

                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    stockConversionOutDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    stockConversionOutDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                stockConversionOutDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                stockConversionOutDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                stockConversionOutDetail.Margin = stockConversionOutDetail.TotalAmount - stockConversionOutDetail.TotalCost;
                stockConversionOutDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    stockConversionOutDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                    stockConversionOutDetail.StockDescription = Convert.ToString(drStock["Description"]);
                stockConversionOutDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                stockConversionOutDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;

                stockConversionOutDetail.MachineName = Convert.ToString(drStock["MachineName"]);

                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                {
                    if (!Convert.IsDBNull(drStock["IsSelected"]))
                        stockConversionOutDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    else
                        stockConversionOutDetail.IsTakeOut = false;
                }

                if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    stockConversionOutDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                    stockConversionOutDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);

                if (!Convert.IsDBNull(drStock["JobOrderDetailId"]))
                    stockConversionOutDetail.JobOrderDetailId = Convert.ToInt32(drStock["JobOrderDetailId"]);

                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    stockConversionOutDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    stockConversionOutDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    stockConversionOutDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);


                stockConversionOutDetail.Save();
                stockConversionOutDetail.Reload();

                if (stockConversionOutDetail.SalesOrderDetailId != null)
                {
                    var soDetail = SalesOrderDetail.GetBySalesOrderDetailId((int)stockConversionOutDetail.SalesOrderDetailId);
                    if (soDetail != null)
                    {
                        soDetail.QuantityServed += stockConversionOutDetail.Quantity;
                        if (soDetail.QuantityServed == soDetail.Quantity)
                        {
                            soDetail.IsServed = true;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                        }
                        else
                        {
                            soDetail.IsServed = false;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                        }

                        soDetail.Save();
                        soDetail.Reload();
                    }
                }

                if (stockConversionOutDetail.JobOrderDetailId != null)
                {
                    var soDetail = JobOrderDetail.GetByJobOrderDetailId((int)stockConversionOutDetail.JobOrderDetailId);
                    if (soDetail != null)
                    {
                        soDetail.QuantityServed += stockConversionOutDetail.Quantity;
                        if (soDetail.QuantityServed == soDetail.Quantity)
                        {
                            soDetail.IsServed = true;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                        }
                        else
                        {
                            soDetail.IsServed = false;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                        }

                        soDetail.Save();
                        soDetail.Reload();
                    }
                }



                if (stockConversionOutDetail.DeliveryDetailId != null)
                {
                    var drDetail = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(stockConversionOutDetail.DeliveryDetailId));
                    if (drDetail != null)
                    {
                        var stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(drDetail.StockMovementId));
                        if (stockMovementLedger != null)
                        {
                            stockMovementLedger.Remarks = "DocNo: " + salesDocInfo.DocNo + ", Sales Doc#:" + salesDocInfo.DocumentId.ToString() + ", StockConversionOutDetail#:" + stockConversionOutDetail.StockConversionOutDetailId.ToString();
                            stockMovementLedger.Save();
                            stockMovementLedger.Reload();

                             stockConversionOutDetail.StockMovementId = drDetail.StockMovementId;
                             stockConversionOutDetail.Save();
                             stockConversionOutDetail.Reload();

                            if (stock.IsItemTracked)
                            {
                                Enterprise.Controls.Globals.UpdateItemTracking(stock: stock, stockInventory: StockInventory.GetByInventoryId((int)stockMovementLedger.StockInventoryId), Convert.ToString(drStock["SerialNumbers"]), stockHeader: StockConversion, stockDetail: stockConversionOutDetail, Enterprise.Controls.Globals.ItemStatus.Sold, MergeIntoStockRow: mergeIntoStockRow, stockMovementLedgerId: stockMovementLedger.StockMovementId);
                            }
                        }
                    }

                }


                //if (IsAllowSpecialPrice)
                //{
                //    SellingPrice.SetSpecialPrice(StockInventoryId: stockConversionOutDetail.InventoryId,
                //        sellingPrice: stockConversionOutDetail.UnitPrice,
                //        IsNotVATinclusive: true, DocumentId: StockConversion.DocumentId,
                //        hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId,
                //         CustomerId: StockConversion.CustomerId, MemberId: StockConversion.MemberId,
                //         BranchId: StockConversion.BranchId, ContactId: StockConversion.ContactId,
                //         PersonnelId: StockConversion.PersonnelId, ProviderId: StockConversion.ProviderId);
                //}


                if (count > 0)
                    items += ", (" + Convert.ToInt32(stockConversionOutDetail.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(stockConversionOutDetail.Quantity) + ") ";
                if (stock != null)
                    if (stock.ShortDescription != null)
                        items += stock.ShortDescription;
                    else
                        items += stock.Description;

               // stockConversionOutDetail.Reload();
                if (stockConversionOutDetail.SerialNumbers!=null)
                items += (stockConversionOutDetail.Quantity > 1 ?  " (SNs: ":" (SN: ") + stockConversionOutDetail.SerialNumbers.Trim()+")";

                count++;

                if (stockConversionOutDetail.InventoryId > 0)
                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry && Globals.IsUpdateInventoryOnSales)
                        //     if (stockCategory.IsActive && stock.IsActive)
                        if (stock.IsActive) // && !stock.IsDerivedStock)
                        {
                            //  stockInventory = new StockInventory();
                            if (stock.ParentStockCode != null)
                            {
                                stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                                stock = Stock.GetByStockCode(stock.ParentStockCode);
                                stockConversionOutDetail.InventoryId = stockInventory.StockInventoryId;
                            }
                            else
                            {
                                if (!Convert.IsDBNull(drStock["InventoryId"]))
                                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));
                            }

                            if (stockInventory != null)
                                if (stockInventory.IsOnline)
                                {
                                    StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                    if (stockMovementLedger.LastStockMovementId != null)
                                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                    if (stockMovementLedger != null)
                                    {
                                        if (stockMovementLedger.TransactionDate.Date <= StockConversion.TransactionDate.Date)
                                            stockInventory.Update(stockConversionOutDetail, stock, StockConversion);
                                    }
                                    else
                                        stockInventory.Update(stockConversionOutDetail, stock, StockConversion);

                                    if (Convert.ToBoolean(drStock["IsConsigned"]))
                                        consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);

                                    if (stock.IsItemTracked)
                                    {
                                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), StockConversion, stockConversionOutDetail, Enterprise.Controls.Globals.ItemStatus.Sold, MergeIntoStockRow: mergeIntoStockRow);
                                    }

                                }
                        }

                stockInventory = null;
                stock = null;
                StockCount--;
                RaiseOnSalesItemSavedEvent();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            progressBarControl1.Visible = false;
            IsSaved = true;

            return consignedAmount;
            // progressPanel1.Visible = false;
        }

        public decimal SaveToSalesXtra(SalesHeader sales, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false)
        {
            // progressPanel1.Visible = true;
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCount = this.stockTransactionDetailBindingSource.Count;
            StockCategory stockCategory;
            decimal consignedAmount = 0;
            int count = 0;
            items = "";
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail1.Rows)
            {
                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                //  stockCategory = new StockCategory();
                // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                var salesDetailXtra = new OrderExInclusion();

                salesDetailXtra.SalesHeaderId = sales.SalesHeaderId;
                //if (!Convert.IsDBNull(drStock["TransactionDate"]))
                //    salesDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                //if (!Convert.IsDBNull(drStock["Time"]))
                //    salesDetail.Time = Convert.ToInt32(drStock["Time"]);
                salesDetailXtra.StockInventoryId = Convert.ToInt32(drStock["InventoryId"]);
                salesDetailXtra.StockId = Convert.ToInt32(drStock["StockId"]);
                //if (!Convert.IsDBNull(drStock["PackageId"]))
                //    salesDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                salesDetailXtra.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesDetailXtra.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesDetailXtra.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                salesDetailXtra.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                salesDetailXtra.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                salesDetailXtra.Discount = Convert.ToDecimal(drStock["Discount"]);
                //salesDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesDetailXtra.Margin = salesDetailXtra.TotalPrice - salesDetailXtra.TotalCost;
                salesDetailXtra.ItemIsCancelled = false;
                salesDetailXtra.Description = stock.Description;
                //salesDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                //.MachineName = Convert.ToString(drStock["MachineName"]);
                //if (!Convert.IsDBNull(drStock["IsSelected"]))
                //    salesDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                //else
                //    salesDetail.IsTakeOut = false;

                if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    salesDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                    salesDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);

                salesDetailXtra.Save();

                if (count > 0)
                    items += ", (" + Convert.ToInt32(salesDetailXtra.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(salesDetailXtra.Quantity) + ") ";
                if (stock.ShortDescription != null)
                    items += stock.ShortDescription;
                else
                    items += stock.Description;

                count++;

                //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry)
                    //     if (stockCategory.IsActive && stock.IsActive)
                    if (stock.IsActive && !stock.IsDerivedStock)
                    {
                        //  stockInventory = new StockInventory();
                        if (stock.ParentStockCode != null)
                        {
                            stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                            stock = Stock.GetByStockCode(stock.ParentStockCode);
                            salesDetailXtra.StockInventoryId = stockInventory.StockInventoryId;
                        }
                        else
                            stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));

                        if (stockInventory.IsOnline)
                        {
                            StockMovementLedger stockMovementLedger = new StockMovementLedger();
                            if (stockMovementLedger.LastStockMovementId != null)
                                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            if (stockMovementLedger != null)
                            {
                                if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                                    stockInventory.Update(salesDetailXtra, stock, sales);
                            }
                            else
                                stockInventory.Update(salesDetailXtra, stock, sales);

                            if (Convert.ToBoolean(drStock["IsConsigned"]))
                                consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                        }
                    }

                stockInventory = null;
                stock = null;
                StockCount--;
                RaiseOnSalesItemSavedEvent();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            progressBarControl1.Visible = false;
            IsSaved = true;

            return consignedAmount;
            // progressPanel1.Visible = false;
        }


        public string GetItemsAsString()
        {
            int count = 0;
            string items = "";
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                if (count > 0)
                    items += ", (" + Convert.ToInt32(drStock["Quantity"]) + ") ";
                else
                    items += "(" + Convert.ToInt32(drStock["Quantity"]) + ") ";
                if (stock.ShortDescription != null)
                    items += stock.ShortDescription;
                else
                    items += stock.Description;

                count++;
            }
            return items;
        }
        /*
                public decimal SaveToSales(SalesHeader sales, SalesOrder order, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false)
                {

                    XPCollection orderDetails = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(order.SalesOrderId);


                    // progressPanel1.Visible = true;
                    progressBarControl1.Visible = true;
                    progressBarControl1.Reset();
                    progressBarControl1.Properties.Step = 1;
                    progressBarControl1.Properties.PercentView = true;
                    progressBarControl1.Properties.Maximum = orderDetails.Count;
                    progressBarControl1.Properties.Minimum = 0;

                    StockCount = orderDetails.Count;
                    // StockCategory stockCategory;
                    decimal consignedAmount = 0;
                    int count = 0;
                    items = "";
                    foreach (SalesOrderDetail salesOrderDetail in orderDetails)
                    {
                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(salesOrderDetail.StockId));
                        //  stockCategory = new StockCategory();
                        // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                        salesDetail = new SalesDetail();
                        salesDetail.SalesHeaderId = sales.SalesHeaderId;
                        if (!Convert.IsDBNull(sales.TransactionDate))
                            salesDetail.TransactionDate = Convert.ToDateTime(sales.TransactionDate);
                        if (!Convert.IsDBNull(salesOrderDetail.Time))
                            salesDetail.Time = Convert.ToInt32(salesOrderDetail.Time);
                        salesDetail.InventoryId = Convert.ToInt32(salesOrderDetail.InventoryId);
                        salesDetail.StockId = Convert.ToInt32(salesOrderDetail.StockId);
                        if (!Convert.IsDBNull(salesOrderDetail.PackageId))
                            salesDetail.PackageId = Convert.ToInt32(salesOrderDetail.PackageId);
                        salesDetail.Quantity = Convert.ToDecimal(salesOrderDetail.Quantity);
                        salesDetail.UnitCost = Convert.ToDecimal(salesOrderDetail.UnitCost);
                        salesDetail.TotalCost = Convert.ToDecimal(salesOrderDetail.TotalCost);
                        salesDetail.UnitPrice = Convert.ToDecimal(salesOrderDetail.UnitPrice);
                        salesDetail.TotalSalesTax = Convert.ToDecimal(salesOrderDetail.SalesTax);
                        //salesDetail.VATAmount = Convert.ToDecimal(drStock.SalesTax);

                        salesDetail.TotalAmount = Convert.ToDecimal(salesOrderDetail.TotalAmount);
                        salesDetail.Discount = Convert.ToDecimal(salesOrderDetail.Discount);
                        salesDetail.UnitOfMeasure = Convert.ToString(salesOrderDetail.UnitOfMeasure);
                        salesDetail.Margin = salesDetail.TotalAmount - salesDetail.TotalCost;
                        salesDetail.ItemIsCancelled = false;
                        salesDetail.StockDescription = stock.Description;
                        salesDetail.IP_Address = Convert.ToString(salesOrderDetail.IP_Address);
                        salesDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;
                        salesDetail.MachineName = Convert.ToString(salesOrderDetail.MachineName);
                        if (!Convert.IsDBNull(salesOrderDetail.IsTakeOut))
                            salesDetail.IsTakeOut = Convert.ToBoolean(salesOrderDetail.IsTakeOut);
                        else
                            salesDetail.IsTakeOut = false;

                        salesDetail.SalesOrderDetailId = Convert.ToInt32(salesOrderDetail.SalesOrderDetailId);
                        salesDetail.Save();

                        if (count > 0)
                            items += ", (" + Convert.ToInt32(salesDetail.Quantity) + ") ";
                        else
                            items += "(" + Convert.ToInt32(salesDetail.Quantity) + ") ";
                        if (stock.ShortDescription != null)
                            items += stock.ShortDescription;
                        else
                            items += stock.Description;

                        count++;

                        //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                        if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry)
                            //     if (stockCategory.IsActive && stock.IsActive)
                            if (stock.IsActive && !stock.IsDerivedStock)
                            {
                                //  stockInventory = new StockInventory();
                                if (stock.ParentStockCode != null)
                                {
                                    stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                                    stock = Stock.GetByStockCode(stock.ParentStockCode);
                                    salesDetail.InventoryId = stockInventory.StockInventoryId;
                                }
                                else
                                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(salesOrderDetail.InventoryId));

                                if (stockInventory.IsOnline)
                                {
                                    StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                    if (stockMovementLedger.LastStockMovementId != null)
                                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                    if (stockMovementLedger != null)
                                    {
                                        if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                                            stockInventory.Update(salesDetail, stock, sales);
                                    }
                                    else
                                        stockInventory.Update(salesDetail, stock, sales);

                                    if (stock.IsItemTracked)
                                    {
                                        //Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock.["SerialNumbers"]), salesHeader, salesDetail);
                                    }
                                    //if (Convert.ToBoolean(drStock.IsConsigned))
                                    //    consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                                }
                            }

                        stockInventory = null;
                        stock = null;
                        StockCount--;
                        RaiseOnSalesItemSavedEvent();
                        progressBarControl1.PerformStep();
                        progressBarControl1.Update();
                    }
                    progressBarControl1.Visible = false;
                    IsSaved = true;

                    return consignedAmount;
                    // progressPanel1.Visible = false;
                }
        */
        public decimal SaveToOrders(SalesOrder sales, Int32 transactionId, bool isDoNotUpdateInventory, Session session, out string items, bool IsOffLineEntry = false)
        {
            // progressPanel1.Visible = true;
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCount = this.stockTransactionDetailBindingSource.Count;

            StockCategory stockCategory;
            decimal consignedAmount = 0;
            int count = 0;
            items = "";

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                //Get stock definition details 
                stock = new Stock(session);
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                //  stockCategory = new StockCategory();
                // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                SalesOrderDetail salesOrderDetail = new SalesOrderDetail(session);
                salesOrderDetail.SalesOrderId = sales;//.SalesOrderId;
                if (!Convert.IsDBNull(drStock["TransactionDate"]))
                    salesOrderDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                if (!Convert.IsDBNull(drStock["Time"]))
                    salesOrderDetail.Time = Convert.ToInt32(drStock["Time"]);
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    salesOrderDetail.InventoryId = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                salesOrderDetail.StockId = stock;// Convert.ToInt32(drStock["StockId"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    salesOrderDetail.PackageId = Package.GetByPackageId(Convert.ToInt32(drStock["PackageId"]), session: session);
                salesOrderDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesOrderDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesOrderDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);

                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    salesOrderDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    salesOrderDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);
                if (!Convert.IsDBNull(drStock["UnitPrice"]))
                    salesOrderDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);

                if (!Convert.IsDBNull(drStock["UnitPriceTaxExcluded"]))
                    salesOrderDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);


                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    salesOrderDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    salesOrderDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);




                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    salesOrderDetail.SalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                salesOrderDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                salesOrderDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                salesOrderDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesOrderDetail.Margin = salesOrderDetail.TotalAmount - salesOrderDetail.TotalCost;
                salesOrderDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    salesOrderDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                    salesOrderDetail.StockDescription = stock.Description;
                salesOrderDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                salesOrderDetail.MachineName = Convert.ToString(drStock["MachineName"]);
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    salesOrderDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                else
                    salesOrderDetail.IsTakeOut = false;

                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    salesOrderDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    salesOrderDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    salesOrderDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    salesOrderDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);


                salesOrderDetail.Save();
                salesOrderDetail.Reload();

                if (count > 0)
                    items += ", (" + Convert.ToInt32(salesOrderDetail.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(salesOrderDetail.Quantity) + ") ";
                if (stock.ShortDescription != null)
                    items += stock.ShortDescription;
                else
                    items += stock.Description;

                count++;

                //stockInventory.Load(Convert.ToInt32(salesOrderDetail.InventoryId));
                //if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry)
                //    //     if (stockCategory.IsActive && stock.IsActive)
                //    if (stock.IsActive && !stock.IsDerivedStock)
                //    {
                //        //  stockInventory = new StockInventory();
                //        if (stock.ParentStockCode != null)
                //        {
                //            stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                //            stock = Stock.GetByItemCode(stock.ParentStockCode);
                //            salesOrderDetail.InventoryId = stockInventory.StockInventoryId;
                //        }
                //        else
                //            stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));

                //        if (stockInventory.IsOnline)
                //        {
                //            StockMovementLedger stockMovementLedger = new StockMovementLedger();
                //            if (stockMovementLedger.LastStockMovementId != null)
                //                stockMovementLedger = stockMovementLedger.Load(stockInventory.LastStockMovementId);
                //            if (stockMovementLedger != null)
                //            {
                //                if (stockMovementLedger.TransactionDate.Date <= sales.TransactionDate.Date)
                //                    stockInventory.Update(salesOrderDetail, stock, sales);
                //            }
                //            else
                //                stockInventory.Update(salesOrderDetail, stock, sales);

                //            if (Convert.ToBoolean(drStock["IsConsigned"]))
                //                consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                //        }
                //    }

                stockInventory = null;
                stock = null;
                StockCount--;
                RaiseOnSalesItemSavedEvent();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            progressBarControl1.Visible = false;
            IsSaved = true;
            return consignedAmount;
            // progressPanel1.Visible = false;
        }

        public decimal SaveEditedToSales(SalesHeader salesHeader, Int32 transactionId, bool isDoNotUpdateInventory, DocumentInfoView salesDocInfo, Session session)
        {
            decimal nconsignedAmount = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                SalesDetail originalSalesDetailEntry = null;
                SalesDetail differenceSalesDetailEntry;


                if (!Convert.IsDBNull(drStock["InventoryId"]))
                {
                    stockInventory = new StockInventory(session);

                    stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));
                    stock = new Stock();
                    drStock["StockId"] = (Convert.ToInt32(stockInventory.StockId));
                }
                else
                {
                    stockInventory = null;
                    stock = null;
                }

                if (!Convert.IsDBNull(drStock["StockId"]))
                {
                    stock = new Stock();
                   // stockInventory = new StockInventory(session);
                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                   
                }
                else
                {
                    stock = null;
                    
                }
       
                if (!Convert.IsDBNull(drStock["RecordId"]))
                    salesDetail = SalesDetail.GetBySalesDetailId(Convert.ToInt32(drStock["RecordId"]), session: session);
                else
                {
                    //if new additions
                    salesDetail = new SalesDetail(session);
                    salesDetail.SalesHeaderId = salesHeader.SalesHeaderId;
                }
                if (salesDetail == null)
                    salesDetail = new SalesDetail(session);

                //originalSalesDetailEntry = new SalesDetail(session);
                if (!Convert.IsDBNull(drStock["RecordId"]))
                    originalSalesDetailEntry = SalesDetail.GetBySalesDetailId(Convert.ToInt32(drStock["RecordId"]), session: session);

                differenceSalesDetailEntry = new SalesDetail(session);
                //differenceSalesDetailEntry = differenceSalesDetailEntry.Load(Convert.ToInt32(drStock["RecordId"]));

                //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);

                if (!Convert.IsDBNull(drStock["TransactionDate"]))
                    salesDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                if (!Convert.IsDBNull(drStock["Time"]))
                    salesDetail.Time = Convert.ToInt32(drStock["Time"]);
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    salesDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                salesDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    salesDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    salesDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                salesDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);


                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    salesDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    salesDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);


                salesDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                salesDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);
                salesDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);

                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    salesDetail.TotalSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);
                //if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                //{
                //    salesDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                //}
                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    salesDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    salesDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                salesDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                salesDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesDetail.Margin = salesDetail.TotalAmount - salesDetail.TotalCost;
                salesDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    salesDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                    salesDetail.StockDescription = stock.Description;
                salesDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                salesDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;
                salesDetail.MachineName = Convert.ToString(drStock["MachineName"]);

                if (Globals.IsFrontEndForFood)
                {
                    if (!Convert.IsDBNull(drStock["IsSelected"]))
                        salesDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    else
                        salesDetail.IsTakeOut = false;
                }

                if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    salesDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                    salesDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);


                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    salesDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    salesDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    salesDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);



                //salesDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                //salesDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                //salesDetail.PackageId = null;
                //salesDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                //salesDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                //salesDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                //salesDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                //salesDetail.UnitSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);
                //salesDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                //salesDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                //salesDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                //salesDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                //salesDetail.Margin = salesDetail.TotalAmount - salesDetail.TotalCost;
                //salesDetail.ItemIsCancelled = false;
                //salesDetail.StockDescription = stock.Description;
                //salesDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                //salesDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;

                //salesDetail.MachineName = Convert.ToString(drStock["MachineName"]);

                //if (!Convert.IsDBNull(drStock["IsSelected"]))
                //    salesDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                //else
                //    salesDetail.IsTakeOut = false;

                //if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                //    salesDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                //if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                //    salesDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);

                salesDetail.Save();
                salesDetail.Reload();

                if (originalSalesDetailEntry != null)
                {
                    differenceSalesDetailEntry.StockId = salesDetail.StockId;
                    differenceSalesDetailEntry.InventoryId = salesDetail.InventoryId;
                    differenceSalesDetailEntry.Quantity = salesDetail.Quantity - originalSalesDetailEntry.Quantity;
                    differenceSalesDetailEntry.UnitCost = salesDetail.UnitCost - originalSalesDetailEntry.UnitCost;
                    differenceSalesDetailEntry.TotalCost = salesDetail.TotalCost - originalSalesDetailEntry.TotalCost;
                    differenceSalesDetailEntry.UnitPrice = salesDetail.UnitPrice - originalSalesDetailEntry.UnitPrice;
                    differenceSalesDetailEntry.UnitSalesTax = salesDetail.UnitSalesTax - originalSalesDetailEntry.UnitSalesTax;
                    differenceSalesDetailEntry.TotalSalesTax = salesDetail.TotalSalesTax - originalSalesDetailEntry.TotalSalesTax;
                    differenceSalesDetailEntry.TotalAmount = salesDetail.TotalAmount - originalSalesDetailEntry.TotalAmount;
                    differenceSalesDetailEntry.Discount = salesDetail.Discount - originalSalesDetailEntry.Discount;
                    differenceSalesDetailEntry.Margin = salesDetail.Margin - originalSalesDetailEntry.Margin;
                    differenceSalesDetailEntry.StockMovementId = salesDetail.StockMovementId;

                    if (salesDetail.SalesOrderDetailId != null)
                    {
                        var soDetail = SalesOrderDetail.GetBySalesOrderDetailId((int)salesDetail.SalesOrderDetailId);
                        if (soDetail != null)
                        {
                            soDetail.QuantityServed += differenceSalesDetailEntry.Quantity;
                            if (soDetail.QuantityOrdered == soDetail.QuantityServed)
                            {
                                soDetail.IsServed = true;
                                soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                            }
                            else
                            {
                                soDetail.IsServed = false;
                                soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                            }

                            soDetail.Save();
                            soDetail.Reload();
                        }
                    }


                }

                if (salesDetail.DeliveryDetailId != null)
                {
                    var drDetail = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(salesDetail.DeliveryDetailId));
                    if (drDetail != null)
                    {
                        var stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(drDetail.StockMovementId));
                        if (stockMovementLedger != null)
                        {
                            //var salesDocInfo = DocumentInfoView.GetByDocumentId(salesHeader.DocumentId);
                            stockMovementLedger.Remarks = "DocNo: " + salesDocInfo.DocNo + ", Sales Doc#:" + salesDocInfo.DocumentId.ToString() + ", SalesDetail#:" + salesDetail.SalesDetailId.ToString();
                            stockMovementLedger.Save();
                            stockMovementLedger.Reload();

                            salesDetail.StockMovementId = drDetail.StockMovementId;
                            salesDetail.Save();
                            salesDetail.Reload();

                            if (stock.IsItemTracked)
                            {
                                Enterprise.Controls.Globals.UpdateItemTracking(stock: stock, stockInventory: StockInventory.GetByInventoryId((int)stockMovementLedger.StockInventoryId), Convert.ToString(drStock["SerialNumbers"]), salesHeader, salesDetail, Enterprise.Controls.Globals.ItemStatus.Sold, stockMovementLedgerId: stockMovementLedger.StockMovementId);
                            }
                        }
                    }
                }

                //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                if (!isDoNotUpdateInventory && Globals.IsEnableInventory)
                    if (stockInventory != null)
                        if (stockInventory.IsOnline)
                            if (originalSalesDetailEntry != null)
                                stockInventory.Change(differenceSalesDetailEntry, stock, salesHeader, salesDetail, session: session);
                            else
                            {
                                StockMovementLedger stockMovementLedger = new StockMovementLedger(session);
                                if (stockMovementLedger.LastStockMovementId != null)
                                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                if (stockMovementLedger != null)
                                {
                                    if (stockMovementLedger.TransactionDate.Date <= salesHeader.TransactionDate.Date)
                                        stockInventory.Update(salesDetail, stock, salesHeader);
                                }
                                else
                                    stockInventory.Update(salesDetail, stock, salesHeader);

                                if (Convert.ToBoolean(drStock["IsConsigned"]))
                                    nconsignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                            }
                stockInventory = null;
                stock = null;
            }

            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        SalesDetail fd = null;
                        if (!Convert.IsDBNull(item))
                            fd = SalesDetail.GetBySalesDetailId(Convert.ToInt32(item));
                        if (fd != null)
                            fd.Delete();
                    }
                    session.PurgeDeletedObjects();
                }
            IsSaved = true;
            return nconsignedAmount;

        }


        public decimal SaveEditedToSalesOrder(SalesOrder salesOrder, Int32 transactionId, bool isDoNotUpdateInventory)
        {
           
            decimal nconsignedAmount = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stock = new Stock();
                stockInventory = null;// new StockInventory();
                                      // salesOrder = SalesOrder.GetBySalesOrderId(salesOrder.SalesOrderId);
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session:salesOrder.Session);

                if (!Convert.IsDBNull(drStock["RecordId"]))
                    salesOrderDetail = SalesOrderDetail.GetBySalesOrderDetailId(Convert.ToInt32(drStock["RecordId"]), session: salesOrder.Session);
                else
                {
                    salesOrderDetail = new SalesOrderDetail();
                    salesOrderDetail.SalesOrderId = SalesOrder.GetBySalesOrderId(salesOrder.SalesOrderId, session: salesOrder.Session);
                }
                if (salesOrderDetail == null)
                    salesOrderDetail = new SalesOrderDetail(session: salesOrder.Session);

                if (stockInventory != null)
                    salesOrderDetail.InventoryId = stockInventory; // Convert.ToInt32(drStock["InventoryId"]);
                salesOrderDetail.StockId = Stock.GetByStockId(stock.StockId, session: salesOrder.Session); // Convert.ToInt32(drStock["StockId"]);
                salesOrderDetail.PackageId = null;
                salesOrderDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesOrderDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesOrderDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                salesOrderDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);


                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    salesOrderDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    salesOrderDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);
                salesDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                salesDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);


                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    salesDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    salesDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);




                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    salesOrderDetail.SalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);



                salesOrderDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                salesOrderDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                salesOrderDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesOrderDetail.Margin = salesOrderDetail.TotalAmount - salesOrderDetail.TotalCost;
                salesOrderDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    salesOrderDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                    salesOrderDetail.StockDescription = stock.Description;
                salesOrderDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                salesOrderDetail.MachineName = Convert.ToString(drStock["MachineName"]);
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    salesOrderDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                else
                    salesOrderDetail.IsTakeOut = false;

                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    salesDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);


                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    salesOrderDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    salesOrderDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    salesOrderDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);



                salesOrderDetail.Save();
                salesOrderDetail.Reload();

                //stockInventory.Load(Convert.ToInt32(salesOrderDetail.InventoryId));

                stockInventory = null;
                stock = null;
            }

            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        SalesOrderDetail fd = null;
                        if (!Convert.IsDBNull(item))
                            fd = SalesOrderDetail.GetBySalesOrderDetailId(Convert.ToInt32(item));
                        if (fd != null)
                            fd.Delete();
                    }
                    new Session().PurgeDeletedObjects();
                }

            IsSaved = true;
            return nconsignedAmount;

        }


        public decimal SaveToJobOrder(JobOrder jobOrder, Int32 transactionId, bool isDoNotUpdateInventory, out string items, bool IsOffLineEntry = false, bool IsAllowSpecialPrice = false, DocumentInfoView salesDocInfo = null)
        {
            // progressPanel1.Visible = true;
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCount = this.stockTransactionDetailBindingSource.Count;
            StockCategory stockCategory;
            decimal consignedAmount = 0;
            int count = 0;
            items = "";
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                //Get stock definition details 
                if (!Convert.IsDBNull(drStock["StockId"]))
                {
                    stock = new Stock();

                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                }
                else
                    stock = null;
                //  stockCategory = new StockCategory();
                // stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));

                jobOrderDetail = new JobOrderDetail();
                jobOrderDetail.JobOrderId = jobOrder.JobOrderId;
                //     if (!Convert.IsDBNull(drStock["TransactionDate"]))
                //         jobOrderDetail.TransactionDate = Convert.ToDateTime(drStock["TransactionDate"]);
                //     if (!Convert.IsDBNull(drStock["Time"]))
                //         jobOrderDetail.Time = Convert.ToInt32(drStock["Time"]);
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                    jobOrderDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                if (!Convert.IsDBNull(drStock["StockId"]))
                    jobOrderDetail.StockId = Convert.ToInt32(drStock["StockId"]);

                if (!Convert.IsDBNull(drStock["JobId"]))
                    jobOrderDetail.JobId = Convert.ToInt32(drStock["JobId"]);


                if (!Convert.IsDBNull(drStock["Specs"]))
                    jobOrderDetail.Specs = drStock["Specs"].ToString();
                if (!Convert.IsDBNull(drStock["StartSeries"]))
                    jobOrderDetail.StartSeries = Convert.ToInt32(drStock["StartSeries"]);
                if (!Convert.IsDBNull(drStock["EndSeries"]))
                    jobOrderDetail.EndSeries = Convert.ToInt32(drStock["EndSeries"]);
                if (!Convert.IsDBNull(drStock["Remarks"]))
                    jobOrderDetail.Remarks = drStock["Remarks"].ToString();

                jobOrderDetail.QuantityServed = 0;


                if (!Convert.IsDBNull(drStock["PackageId"]))
                    jobOrderDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                    jobOrderDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                jobOrderDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                jobOrderDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                jobOrderDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);


                if (!Convert.IsDBNull(drStock["RetailPrice"]))
                    jobOrderDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                    jobOrderDetail.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);

                if (!Convert.IsDBNull(drStock["UnitPrice"]))
                    jobOrderDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);

                if (!Convert.IsDBNull(drStock["UnitPriceTaxExcluded"]))
                    jobOrderDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);
                if (!Convert.IsDBNull(drStock["TotalPrice"]))
                    jobOrderDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);

                if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                    jobOrderDetail.TotalSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                {
                    jobOrderDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                }

                if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                    jobOrderDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                    jobOrderDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                jobOrderDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                jobOrderDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                jobOrderDetail.Margin = jobOrderDetail.TotalAmount - jobOrderDetail.TotalCost;
                jobOrderDetail.ItemIsCancelled = false;
                if (!Convert.IsDBNull(drStock["Description2"]))
                    jobOrderDetail.StockDescription = Convert.ToString(drStock["Description2"]);
                else
                {
                    if (stock != null)
                        jobOrderDetail.StockDescription = stock.Description;
                }
                jobOrderDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                jobOrderDetail.MAC_Address = Enterprise.Controls.Globals.System_MAC_Address;

                jobOrderDetail.MachineName = Convert.ToString(drStock["MachineName"]);

                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                {
                    if (!Convert.IsDBNull(drStock["IsSelected"]))
                        jobOrderDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    else
                        jobOrderDetail.IsTakeOut = false;
                }

                if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    jobOrderDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                if (!Convert.IsDBNull(drStock["SalesOrderDetailId"]))
                    jobOrderDetail.SalesOrderDetailId = Convert.ToInt32(drStock["SalesOrderDetailId"]);


                if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                    jobOrderDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                    jobOrderDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    jobOrderDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                jobOrderDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

                jobOrderDetail.Save();
                jobOrderDetail.Reload();

                if (jobOrderDetail.SalesOrderDetailId != null)
                {
                    var soDetail = SalesOrderDetail.GetBySalesOrderDetailId((int)jobOrderDetail.SalesOrderDetailId);
                    if (soDetail != null)
                    {
                        soDetail.QuantityServed += jobOrderDetail.Quantity;
                        if (soDetail.QuantityServed == soDetail.Quantity)
                        {
                            soDetail.IsServed = true;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                        }
                        else
                        {
                            soDetail.IsServed = false;
                            soDetail.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                        }

                        soDetail.Save();
                        soDetail.Reload();
                    }
                }


                if (jobOrderDetail.DeliveryDetailId != null)
                {
                    var drDetail = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(jobOrderDetail.DeliveryDetailId));
                    if (drDetail != null)
                    {
                        var stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(drDetail.StockMovementId));
                        if (stockMovementLedger != null)
                        {
                            stockMovementLedger.Remarks = "DocNo: " + salesDocInfo.DocNo + ", Sales Doc#:" + salesDocInfo.DocumentId.ToString() + ", jobOrderDetail#:" + jobOrderDetail.JobOrderDetailId.ToString();
                            stockMovementLedger.Save();
                            stockMovementLedger.Reload();

                            // jobOrderDetail.StockMovementId = drDetail.StockMovementId;
                            // jobOrderDetail.Save();
                            // jobOrderDetail.Reload();

                            if (stock.IsItemTracked)
                            {
                                Enterprise.Controls.Globals.UpdateItemTracking(stock: stock, stockInventory: StockInventory.GetByInventoryId((int)stockMovementLedger.StockInventoryId), Convert.ToString(drStock["SerialNumbers"]), jobOrder, jobOrderDetail, Enterprise.Controls.Globals.ItemStatus.Sold, stockMovementLedgerId: stockMovementLedger.StockMovementId);
                            }
                        }
                    }

                }


                if (IsAllowSpecialPrice && jobOrderDetail.InventoryId != null)
                {
                    SellingPrice.SetSpecialPrice(StockInventoryId: (int)jobOrderDetail.InventoryId,
                        sellingPrice: jobOrderDetail.UnitPrice,
                        IsNotVATinclusive: true, DocumentId: jobOrder.DocumentId,
                        hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId,
                         CustomerId: jobOrder.CustomerId, MemberId: jobOrder.MemberId,
                         BranchId: jobOrder.BranchId, ContactId: jobOrder.ContactId,
                         PersonnelId: jobOrder.PersonnelId, ProviderId: jobOrder.ProviderId);
                }


                if (count > 0)
                    items += ", (" + Convert.ToInt32(jobOrderDetail.Quantity) + ") ";
                else
                    items += "(" + Convert.ToInt32(jobOrderDetail.Quantity) + ") ";
                if (stock != null)
                {
                    if (stock.ShortDescription != null)
                        items += stock.ShortDescription;
                    else
                        items += stock.Description;
                }

                count++;

                //stockInventory.Load(Convert.ToInt32(jobOrderDetail.InventoryId));
                if (stock != null)
                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory && !IsOffLineEntry && Globals.IsUpdateInventoryOnSales)
                        //     if (stockCategory.IsActive && stock.IsActive)
                        if (stock.IsActive && !stock.IsDerivedStock)
                        {
                            //  stockInventory = new StockInventory();
                            if (stock.ParentStockCode != null)
                            {
                                stockInventory = StockInventory.GetByItemCode(stock.ParentStockCode, this.WarehouseId);
                                stock = Stock.GetByStockCode(stock.ParentStockCode);
                                jobOrderDetail.InventoryId = stockInventory.StockInventoryId;
                            }
                            else
                            {
                                if (!Convert.IsDBNull(drStock["InventoryId"]))
                                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]));
                            }

                            if (stockInventory != null)
                                if (stockInventory.IsOnline)
                                {
                                    StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                    if (stockMovementLedger.LastStockMovementId != null)
                                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                    if (stockMovementLedger != null)
                                    {
                                        if (stockMovementLedger.TransactionDate.Date <= jobOrder.TransactionDate.Date)
                                            stockInventory.Update(jobOrderDetail, stock, jobOrder);
                                    }
                                    else
                                        stockInventory.Update(jobOrderDetail, stock, jobOrder);

                                    if (Convert.ToBoolean(drStock["IsConsigned"]))
                                        consignedAmount += Convert.ToDecimal(drStock["UnitCost"]);

                                    if (stock.IsItemTracked)
                                    {
                                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), jobOrder, jobOrderDetail, Enterprise.Controls.Globals.ItemStatus.Sold);
                                    }

                                }
                        }

                stockInventory = null;
                stock = null;
                StockCount--;
                RaiseOnSalesItemSavedEvent();
                progressBarControl1.PerformStep();
                progressBarControl1.Update();
            }
            progressBarControl1.Visible = false;
            IsSaved = true;

            return consignedAmount;
            // progressPanel1.Visible = false;
        }



        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            McGridView view = sender as McGridView;

            if (!IsEditMode)
            {
                if (!Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["InventoryId"])))
                    if (!Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["OnHand"])) && !Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["Quantity"])))
                    {
                        if (!Enterprise.Controls.Globals.IsAllowNegativeInventory)
                            if (Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["DeliveryDetailId"])))
                                if (Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, view.Columns["OnHand"])) < Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, view.Columns["Quantity"])))
                                {
                                    MessageBox.Show("Quantity is more than what is available");
                                    e.Valid = false;
                                    return;
                                }
                    }

                if (!IsIgnoreCost)
                    if (stockInventory != null)
                    {
                        Decimal qty = 0;
                        if (!Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["Quantity"])))
                            qty = Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, view.Columns["Quantity"]));

                        if (qty > 0)
                        {
                            Decimal unitcost = Convert.ToDecimal(stockInventory.UnitCost);
                            var tst = view.GetRowCellValue(e.RowHandle, view.Columns["UnitPrice"]);
                            if (!Convert.IsDBNull(tst))
                            {
                                var isGiveAway = Convert.ToBoolean(view.GetRowCellValue(e.RowHandle, view.Columns["IsGiveAway"]));
                                Decimal unitPrice = Convert.ToDecimal(view.GetRowCellValue(e.RowHandle, view.Columns["UnitPrice"]));
                                if ((unitPrice <= unitcost) && !isGiveAway)
                                {
                                    MessageBox.Show("Unit Price Cannot be less than or equal to Unit Cost");
                                    e.Valid = false;
                                    return;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Quantity not yet supplied");
                            e.Valid = false;
                            return;
                        }

                    }
            }
            else
            {
                if (!Convert.IsDBNull(view.GetRowCellValue(e.RowHandle, view.Columns["RecordId"])))
                {
                    var invId = view.GetRowCellValue(e.RowHandle, view.Columns["InventoryId"]);
                    var id = view.GetRowCellValue(e.RowHandle, view.Columns["RecordId"]);
                    var saleDetail = SalesDetail.GetBySalesDetailId((int)id);

                    if (!Convert.IsDBNull(invId))
                        if (!saleDetail.InventoryId.Equals(Convert.ToInt32(invId)))
                        {
                            MessageBox.Show("Your tried to change this line item into another stock which is not allowed. Please delete this line item and insert a new stock if that is what you intend to accomplish.");
                            e.Valid = false;
                            return;
                        }
                }
            }
        }

        private void gridView1_Click(object sender, EventArgs e)
        {
        }

        public void CancelItems(SalesHeader sales, Int32 transactionId)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                salesDetail = new SalesDetail();
                stockInventory = new StockInventory();

                salesDetail.SalesHeaderId = sales.SalesHeaderId;
                //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                salesDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                salesDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                salesDetail.PackageId = null;
                salesDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                salesDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                salesDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                salesDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                salesDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                salesDetail.Margin = salesDetail.TotalAmount - salesDetail.TotalCost;
                salesDetail.ItemIsCancelled = false;
                salesDetail.StockDescription = stock.Description;
                salesDetail.Save();
                //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                stockInventory.Update(salesDetail, stock, sales);
                stockInventory = null;
                stock = null;


                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;

        }

        public string SourceXPOobjectName
        {
            get; set;
        }
        public void GetSaleItems(Int32 salesHeaderId, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "SalesDetail";

            this.salesDetail = new SalesDetail(session);
            this.SalesDetailList = this.salesDetail.GetBySalesHeaderId(salesHeaderId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();

            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = SalesDetailList.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockInventory stockInventory = null;
            foreach (SalesDetail salesDetail in SalesDetailList)
            {
                DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                // StockInventory stockInventory = StockInventory.GetByInventoryId((int)salesDetail.InventoryId);

                dr["Primary_Key"] = salesDetail.SalesDetailId;
                dr["SalesDetailId"] = salesDetail.SalesDetailId;
                dr["RecordId"] = salesDetail.SalesDetailId;

                //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                if (salesDetail.SalesOrderDetailId != null)
                    dr["SalesOrderDetailId"] = salesDetail.SalesOrderDetailId;
                if (salesDetail.JobOrderDetailId != null)
                    dr["JobOrderDetailId"] = salesDetail.JobOrderDetailId;
                if (salesDetail.DeliveryDetailId != null)
                    dr["DeliveryDetailId"] = salesDetail.DeliveryDetailId;
                if (salesDetail.InventoryId > 0)
                    dr["InventoryId"] = salesDetail.InventoryId;
                if (salesDetail.StockId != null)
                    dr["StockId"] = salesDetail.StockId;
                if (salesDetail.JobId != null)
                {
                    dr["JobId"] = Convert.ToInt32(salesDetail.JobId);
                    var job = Job.GetByJobId((int)salesDetail.JobId);
                    if (job != null)
                    {
                        dr["Description"] = job.JobDescription;
                        if (salesDetail.StockDescription != null)
                            if (!salesDetail.StockDescription.Trim().Equals(job.JobDescription.Trim()))
                                dr["Description2"] = salesDetail.StockDescription;
                    }
                }

                if (salesDetail.InventoryId > 0)
                    stockInventory = StockInventory.GetByInventoryId((int)salesDetail.InventoryId);

                if (salesDetail.StockId != null)
                    stock = Stock.GetByStockId((int)salesDetail.StockId);
                else
                    stock = null;

                if (stock != null)
                {
                    dr["Description"] = stock.Description;
                    if (salesDetail.StockDescription != null)
                        if (!salesDetail.StockDescription.Trim().Equals(stock.Description.Trim()))
                            dr["Description2"] = salesDetail.StockDescription;
                }


                dr["IsTaxIncluded"] = salesDetail.IsTaxIncluded;
                dr["UnitPriceIsTaxIncluded"] = salesDetail.UnitPriceIsTaxIncluded;

                if (salesDetail.PackageId != null)
                    dr["PackageId"] = salesDetail.PackageId;
                dr["Quantity"] = salesDetail.Quantity;
                dr["UnitCost"] = salesDetail.UnitCost;

                dr["TotalCost"] = salesDetail.TotalCost;
                dr["UnitPrice"] = salesDetail.UnitPrice;
                dr["VAT_OutputAmount"] = salesDetail.UnitSalesTax;
                dr["TotalSalesTaxAmount"] = salesDetail.TotalSalesTax;
                dr["UnitPriceTaxExcluded"] = salesDetail.UnitPriceTaxExcluded;
                dr["UnitPriceTaxExcluded"] = salesDetail.UnitPriceTaxExcluded;

                dr["TotalPrice"] = salesDetail.TotalAmount;
                dr["Discount"] = salesDetail.Discount;
                dr["UnitOfMeasure"] = salesDetail.UnitOfMeasure;
                dr["TotalPriceTaxIncluded"] = salesDetail.TotalPriceTaxIncluded;
                dr["TotalPriceTaxExcluded"] = salesDetail.TotalPriceTaxExcluded;
                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                {
                    dr["IsSelected"] = salesDetail.IsTakeOut;
                }

                dr["SalesDetailId"] = salesDetail.SalesDetailId;
                dr["SerialNumbers"] = salesDetail.SerialNumbers;
                if (salesDetail.UnitPriceDiscount != null)
                    dr["UnitPriceDiscount"] = salesDetail.UnitPriceDiscount;
                 
                if (salesDetail.StockMovementId != null)
                   dr["StockMovementId"] = salesDetail.StockMovementId;

                //   dr["StockId"] = stockInv.StockId;
                // dr["PackageId"] = stockInv.PackageId;
                //   dr["Quantity"] = qty;
                //   dr["UnitCost"] = stockInv.UnitCost;

                // dr["TotalCost"] = qty * stockInv.UnitCost;
                //  dr["UnitPriceIsTaxIncluded"]dr["UnitPriceIsTaxIncluded"] = stockInventory.IsRetailPriceVATExclusive;

                decimal vatAmount = 0;
                if (Convert.ToBoolean(dr["UnitPriceIsTaxIncluded"]))
                {
                    vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                                   //dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                    dr["UnitPrice"] = salesDetail.UnitPrice;
                    dr["VAT_OutputAmount"] = vatAmount;
                }
                else
                {
                    dr["UnitPrice"] = Math.Round(salesDetail.UnitPrice - vatAmount, 2);
                    dr["VAT_OutputAmount"] = vatAmount;
                }

                // dr["TotalPrice"] = qty * unitPrice;
                dr["Discount"] = 0; Enterprise.Controls.Globals.ComputeCost(ref dr);

                dr["IsTaxIncluded"] = salesDetail.IsTaxIncluded;
                dr["IsZeroRated"] = salesDetail.IsZeroRate;


                Enterprise.Controls.Globals.ComputePrice(dr);

                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                progressBarControl1.PerformStep();
                progressBarControl1.Update();
                UpdateTotals();
            }

            progressBarControl1.Visible = false;
            this.gridView1.MoveFirst();
            // UpdateTotals();
        }

        public void GetJobOrderItems(Int32 jobOrderId, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "JobOrderDetail";

            this.jobOrderDetail = new JobOrderDetail(session);
            var jobOrderDetailList = JobOrderDetail.GetByJobOrderId(jobOrderId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();

            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = jobOrderDetailList.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockInventory stockInventory = null;
            foreach (JobOrderDetail jobOrderDetail in jobOrderDetailList)
            {
                DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                // StockInventory stockInventory = StockInventory.GetByInventoryId((int)jobOrderDetail.InventoryId);

                dr["Primary_Key"] = jobOrderDetail.JobOrderDetailId;
                dr["JobOrderDetailId"] = jobOrderDetail.JobOrderDetailId;
                dr["RecordId"] = jobOrderDetail.JobOrderDetailId;
                //jobOrderDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                if (jobOrderDetail.InventoryId != null)
                    dr["InventoryId"] = (int)jobOrderDetail.InventoryId;
                if (jobOrderDetail.StockId != null)
                    dr["StockId"] = jobOrderDetail.StockId;
                if (jobOrderDetail.JobId != null)
                {
                    dr["JobId"] = Convert.ToInt32(jobOrderDetail.JobId);
                    var job = Job.GetByJobId((int)jobOrderDetail.JobId);
                    if (job != null)
                    {
                        dr["Description"] = job.JobDescription;
                        if (jobOrderDetail.StockDescription != null)
                            if (!jobOrderDetail.StockDescription.Trim().Equals(job.JobDescription.Trim()))
                                dr["Description2"] = jobOrderDetail.StockDescription;
                    }
                }

                if (jobOrderDetail.InventoryId > 0)
                    stockInventory = StockInventory.GetByInventoryId((int)jobOrderDetail.InventoryId);

                if (jobOrderDetail.StockId != null)
                    stock = Stock.GetByStockId((int)jobOrderDetail.StockId);
                else
                    stock = null;

                if (stock != null)
                {
                    dr["Description"] = stock.Description;
                    if (!jobOrderDetail.StockDescription.Trim().Equals(stock.Description.Trim()))
                        dr["Description2"] = jobOrderDetail.StockDescription;
                }

                dr["IsTaxIncluded"] = !(jobOrderDetail.TotalPriceTaxExcluded == jobOrderDetail.TotalPriceTaxIncluded);
                dr["UnitPriceIsTaxIncluded"] = (jobOrderDetail.TotalPriceTaxExcluded == jobOrderDetail.TotalPriceTaxIncluded);


                // dr["PackageId"] = jobOrderDetail.PackageId;
                dr["Quantity"] = jobOrderDetail.Quantity;
                dr["UnitCost"] = jobOrderDetail.UnitCost;

                dr["TotalCost"] = jobOrderDetail.TotalCost;
                dr["UnitPrice"] = jobOrderDetail.UnitPrice;
                dr["VAT_OutputAmount"] = jobOrderDetail.UnitSalesTax;
                dr["TotalSalesTaxAmount"] = jobOrderDetail.TotalSalesTax;
                dr["UnitPriceTaxExcluded"] = jobOrderDetail.UnitPriceTaxExcluded;

                dr["TotalPrice"] = jobOrderDetail.TotalAmount;
                dr["Discount"] = jobOrderDetail.Discount;
                dr["UnitOfMeasure"] = jobOrderDetail.UnitOfMeasure;
                dr["TotalPriceTaxIncluded"] = jobOrderDetail.TotalPriceTaxIncluded;
                dr["TotalPriceTaxExcluded"] = jobOrderDetail.TotalPriceTaxExcluded;
                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                {
                    dr["IsSelected"] = jobOrderDetail.IsTakeOut;
                }

                //dr["SalesDetailId"] = jobOrderDetail.JobOrderDetailId;
                dr["SerialNumbers"] = jobOrderDetail.SerialNumbers;
                if (jobOrderDetail.UnitPriceDiscount != null)
                    dr["UnitPriceDiscount"] = jobOrderDetail.UnitPriceDiscount;



                //dr["SalesDetailId"] = jobOrderDetail.jobOrderDetailId;

                //   dr["StockId"] = stockInv.StockId;
                // dr["PackageId"] = stockInv.PackageId;
                //   dr["Quantity"] = qty;
                //   dr["UnitCost"] = stockInv.UnitCost;

                // dr["TotalCost"] = qty * stockInv.UnitCost;
                //  dr["UnitPriceIsTaxIncluded"]dr["UnitPriceIsTaxIncluded"] = stockInventory.IsRetailPriceVATExclusive;

                decimal vatAmount = 0;
                if (Convert.ToBoolean(dr["UnitPriceIsTaxIncluded"]))
                {
                    vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                                   //dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                    dr["UnitPrice"] = jobOrderDetail.UnitPrice;
                    dr["VAT_OutputAmount"] = vatAmount;
                }
                else
                {
                    dr["UnitPrice"] = Math.Round(jobOrderDetail.UnitPrice - vatAmount, 2);
                    dr["VAT_OutputAmount"] = vatAmount;
                }

                // dr["TotalPrice"] = qty * unitPrice;
                dr["Discount"] = 0; Enterprise.Controls.Globals.ComputeCost(ref dr);

                dr["IsTaxIncluded"] = jobOrderDetail.IsTaxIncluded;
                dr["IsZeroRated"] = jobOrderDetail.IsZeroRate;


                Enterprise.Controls.Globals.ComputePrice(dr);

                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                progressBarControl1.PerformStep();
                progressBarControl1.Update();
                UpdateTotals();
            }

            progressBarControl1.Visible = false;
            this.gridView1.MoveFirst();
            // UpdateTotals();
        }


        public void GetSaleItems(SalesOrder salesOrder, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "SalesOrderDetail";

            this.salesDetail = new SalesDetail(session);
            // this.SalesDetailList = this.salesDetail.GetBySalesHeaderId(jobOrderId);
            XPCollection salesOrderDetails = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(salesOrder.SalesOrderId, session: session);
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                if (MessageBox.Show("Clear List?", "Clear Stock Item List", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();

            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = salesOrderDetails.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (SalesOrderDetail salesOrderDetail in salesOrderDetails)
            {
                if (!salesOrderDetail.ItemIsCancelled)
                {
                    if (salesOrderDetail.Quantity - salesOrderDetail.QuantityServed > 0)
                    {
                        DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                        dr["RecordId"] = salesOrderDetail.SalesOrderDetailId;
                        //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);

                        if (salesOrderDetail.InventoryId != null)
                        {
                            dr["InventoryId"] = salesOrderDetail.InventoryId.StockInventoryId;
                            if (!this.IsDoNotUpdateInventory)
                            {
                                dr["OnHand"] = StockInventory.GetByInventoryId((int)salesOrderDetail.InventoryId.StockInventoryId).OnHand; 
                            }
                        }
                        dr["StockId"] = salesOrderDetail.StockId.StockId;
                        stock = Stock.GetByStockId((int)salesOrderDetail.StockId.StockId);
                        if (stock != null)
                            dr["Description"] = stock.Description;
                        if (!salesOrderDetail.StockDescription.Trim().Equals(stock.Description.Trim()))
                            dr["Description2"] = salesOrderDetail.StockDescription;

                        dr["IsTaxIncluded"] = IsTaxInclude;
                        // dr["UnitPriceIsTaxIncluded"] = IsTaxInclude;

                        // dr["PackageId"] = salesDetail.PackageId;
                        dr["Quantity"] = salesOrderDetail.Quantity - salesOrderDetail.QuantityServed;
                        dr["UnitCost"] = salesOrderDetail.UnitCost;
                        dr["SerialNumbers"] = salesOrderDetail.SerialNumbers;

                        dr["TotalCost"] = salesOrderDetail.TotalCost;
                        dr["VAT_OutputAmount"] = salesOrderDetail.SalesTax;
                        dr["TotalPrice"] = salesOrderDetail.TotalAmount;
                        dr["Discount"] = salesOrderDetail.Discount;
                        dr["UnitOfMeasure"] = salesOrderDetail.UnitOfMeasure;
                        dr["IsSelected"] = salesOrderDetail.IsTakeOut;
                        dr["RetailPrice"] = salesOrderDetail.RetailPrice;
                        if (salesOrderDetail.UnitPriceDiscount != null)
                            dr["UnitPriceDiscount"] = salesOrderDetail.UnitPriceDiscount;


                        dr["SalesOrderDetailId"] = salesOrderDetail.SalesOrderDetailId;

                        //   dr["StockId"] = stockInv.StockId;
                        // dr["PackageId"] = stockInv.PackageId;
                        //   dr["Quantity"] = qty;
                        //   dr["UnitCost"] = stockInv.UnitCost;

                        // dr["TotalCost"] = qty * stockInv.UnitCost;
                        dr["UnitPrice"] = salesOrderDetail.UnitPrice;

                        dr["UnitPriceTaxExcluded"] = salesOrderDetail.UnitPriceTaxExcluded;
                        //dr["UnitPriceTaxIncluded"] = salesOrderDetail.UnitPriceTaxIncluded;
                        dr["UnitPriceIsTaxIncluded"] = salesOrderDetail.UnitPriceIsTaxIncluded;

                        decimal vatAmount = 0;
                        if (salesOrderDetail.InventoryId != null)
                        {
                            if (salesOrderDetail.InventoryId.IsRetailPriceVATExclusive)
                            {
                                vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                                               //dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                                dr["UnitPrice"] = salesOrderDetail.UnitPrice;
                                dr["VAT_OutputAmount"] = vatAmount;
                            }
                        }
                        else
                        {
                            dr["UnitPrice"] = Math.Round(salesOrderDetail.UnitPrice - vatAmount, 2);
                            dr["VAT_OutputAmount"] = vatAmount;
                        }

                        //    dr["TotalPrice"] = qty * unitPrice;
                        dr["Discount"] = 0;


                        dr["IsZeroRated"] = salesOrderDetail.IsZeroRate;
                        if (salesOrderDetail.IsZeroRate)
                            dr["IsTaxIncluded"] = false;
                        else
                            dr["IsTaxIncluded"] = salesOrderDetail.IsTaxIncluded;

                        //dr["UnitOfMeasure"] = uom;
                        //if (ip_address != "")
                        //    dr["IP_Address"] = ip_address;
                        //if (machineName != "")
                        //    dr["MachineName"] = machineName;
                        //dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
                        //if (TransDate != "")
                        //{
                        //    var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                        //    var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                        //    var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                        //    dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);
                        //    if (TransTime != "")
                        //    {
                        //        dr["Time"] = Convert.ToInt32(TransTime);
                        //        //int strHour = 0;
                        //        //int strMinutes = 0;
                        //        //if (TransTime.Length == 4)
                        //        //{
                        //        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                        //        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                        //        //}
                        //        //else
                        //        //{
                        //        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                        //        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                        //        //}
                        //        //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                        //        //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                        //    }

                        //}

                        //dr["Margin"]=salesDetail.Margin;
                        //dr["ItemIsCancelled"]=salesDetail.ItemIsCancelled;
                        //stock = new Stock();
                        //stock = stock.Load(Convert.ToInt32(dr["StockId"]));

                        // dr["StockDescription"]=salesDetail.StockDescription;

                        Enterprise.Controls.Globals.ComputeCost(ref dr);
                        Enterprise.Controls.Globals.ComputePrice(dr);

                        this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    }
                }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();


            }
            //this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            //this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            //this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);

            //  this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            gridView1.PostEditor(); //save the cell value to a data source 
            gridView1.UpdateCurrentRow(); //update the row and raise the RowUpdated event 

            progressBarControl1.Visible = false;

            UpdateTotals();
          
        }


        public void GetSaleItems(Delivery deliveryReceipt, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "DeliveryDetail";

            this.salesDetail = new SalesDetail(session);
            // this.SalesDetailList = this.salesDetail.GetBySalesHeaderId(jobOrderId);
            XPCollection DeliveryDetails = DeliveryDetail.GetByDeliveryId(deliveryReceipt.DeliveryId, session: session);
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                if (MessageBox.Show("Clear List?", "Clear Stock Item List", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();

            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = DeliveryDetails.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DeliveryDetail DeliveryDetail in DeliveryDetails)
            {
                if (!DeliveryDetail.IsItemCancelled)
                {
                    DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    dr["RecordId"] = DeliveryDetail.DeliveryDetailId;
                    StockInventory stockInventory = StockInventory.GetByInventoryId((int)DeliveryDetail.InventoryId);
                    //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                    dr["InventoryId"] = DeliveryDetail.InventoryId;
                    dr["StockId"] = DeliveryDetail.StockId;
                    stock = Stock.GetByStockId(DeliveryDetail.StockId);
                    if (stock != null)
                        dr["Description"] = stock.Description;
                    // dr["PackageId"] = salesDetail.PackageId;
                    if (deliveryReceipt.IssuanceTypeId == Convert.ToInt32(Globals.StockIssuanceType.CreditSale))
                        dr["IsTaxIncluded"] = true;
                    else
                        dr["IsTaxIncluded"] = IsTaxInclude;

                    dr["Quantity"] = DeliveryDetail.Quantity;
                    dr["UnitCost"] = DeliveryDetail.UnitCost;

                    dr["SerialNumbers"] = DeliveryDetail.SerialNumbers;

                    dr["TotalCost"] = DeliveryDetail.TotalCost;
                    // dr["VAT_OutputAmount"] = DeliveryDetail.SalesTax;
                    dr["TotalPrice"] = DeliveryDetail.TotalAmount;
                    // dr["Discount"] = DeliveryDetail.Discount;
                    dr["UnitOfMeasure"] = DeliveryDetail.UnitOfMeasure;
                    dr["IsSelected"] = true;

                    if (DeliveryDetail.SerialNumbers != null)
                        dr["SerialNumbers"] = DeliveryDetail.SerialNumbers;

                    dr["DeliveryDetailId"] = DeliveryDetail.DeliveryDetailId;
                    if (DeliveryDetail.StockMovementId != null)
                        dr["StockMovementId"] = DeliveryDetail.StockMovementId;


                    //   dr["StockId"] = stockInv.StockId;
                    // dr["PackageId"] = stockInv.PackageId;
                    //   dr["Quantity"] = qty;
                    //   dr["UnitCost"] = stockInv.UnitCost;

                    // dr["TotalCost"] = qty * stockInv.UnitCost;
                    //dr["UnitPriceIsTaxIncluded"] = !DeliveryDetail.InventoryId;

                    decimal vatAmount = 0;
                    if (stockInventory != null)
                    {
                        dr["UnitPriceIsTaxIncluded"] = !stockInventory.IsRetailPriceVATExclusive;
                        if (stockInventory.IsRetailPriceVATExclusive)
                        {
                            vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                                           //dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                            dr["UnitPrice"] = DeliveryDetail.UnitPrice;
                            dr["VAT_OutputAmount"] = vatAmount;
                        }
                        else
                        {
                            dr["UnitPrice"] = Math.Round(DeliveryDetail.UnitPrice - vatAmount, 2);
                            dr["VAT_OutputAmount"] = vatAmount;
                        }
                    }
                    else
                    {
                        dr["UnitPrice"] = Math.Round(DeliveryDetail.UnitPrice - vatAmount, 2);
                        dr["VAT_OutputAmount"] = vatAmount;
                    }



                    //    dr["TotalPrice"] = qty * unitPrice;
                    dr["Discount"] = 0;
                    //dr["UnitOfMeasure"] = uom;
                    //if (ip_address != "")
                    //    dr["IP_Address"] = ip_address;
                    //if (machineName != "")
                    //    dr["MachineName"] = machineName;
                    //dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
                    //if (TransDate != "")
                    //{
                    //    var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                    //    var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                    //    var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                    //    dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);
                    //    if (TransTime != "")
                    //    {
                    //        dr["Time"] = Convert.ToInt32(TransTime);
                    //        //int strHour = 0;
                    //        //int strMinutes = 0;
                    //        //if (TransTime.Length == 4)
                    //        //{
                    //        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //        //}
                    //        //else
                    //        //{
                    //        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //        //}
                    //        //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //        //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                    //    }

                    //}

                    //dr["Margin"]=salesDetail.Margin;
                    //dr["ItemIsCancelled"]=salesDetail.ItemIsCancelled;
                    //stock = new Stock();
                    //stock = stock.Load(Convert.ToInt32(dr["StockId"]));

                    // dr["StockDescription"]=salesDetail.StockDescription;

                    Enterprise.Controls.Globals.ComputeCost(ref dr);
                    Enterprise.Controls.Globals.ComputePrice(dr);

                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            //this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            //this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            //this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);

            //this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            gridView1.PostEditor(); //save the cell value to a data source 
            gridView1.UpdateCurrentRow(); //update the row and raise the RowUpdated event 

            progressBarControl1.Visible = false;

            UpdateTotals();
            //RaiseOnSalesItemUpdatedEvent();

        }


        public void AddSaleItem(StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0, string serialNumbers = null, decimal unitCost = 0, bool IsIgnoreCost=false)
        {
            // string strDate=TransDate.ToString();
            // string strTime=TransTime.ToString();
            DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //dr["RecordId"] =             //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);

            stockInventory = stockInv;

            var stock = Stock.GetByStockId(stockInv.StockId);

            dr["Description"] = stock.Description;
            dr["Discount"] = 0;
            dr["UnitPrice"] = unitPrice;
            dr["IsTaxIncluded"] = !IsNotVATable;
            dr["IsgiveAway"] = IsIgnoreCost;
            if (stock.IsItemTracked)
            {
                dr["IsSerialized"] = true;
                if (serialNumbers != null)
                    dr["serialNumbers"] = serialNumbers;
            }
            else
                dr["IsSerialized"] = false;

            if (stock.PartNumber != null)
            {
                dr["PartNumber"] = stock.PartNumber;
                dr["RetailPrice"] = stockInv.RetailPrice;
                dr["Discount"] = discount;
                dr["UnitPriceDiscount"] = unitPriceDiscount;
            }
            stock = null;


            dr["InventoryId"] = stockInv.StockInventoryId;

            dr["StockId"] = stockInv.StockId;
            if (stockInv.PackageId != null)
                dr["PackageId"] = stockInv.PackageId;
            dr["Quantity"] = qty;
            if (unitCost > 0)
                dr["UnitCost"] = unitCost;
            else
                dr["UnitCost"] = stockInv.UnitCost;

            dr["TotalCost"] = qty * stockInv.UnitCost;
            dr["UnitPriceIsTaxIncluded"] = !stockInv.IsRetailPriceVATExclusive;

            decimal vatAmount = 0;
            if (IsNotVATable)
            {
                vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }
            else
            {
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }

            dr["TotalPrice"] = qty * unitPrice;
            dr["UnitOfMeasure"] = uom;
            if (ip_address != "")
                dr["IP_Address"] = ip_address;
            if (machineName != "")
                dr["MachineName"] = machineName;
            dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
           
            if (TransDate != "")
            {
                var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);

                if (TransTime != "")
                {
                    dr["Time"] = Convert.ToInt32(TransTime);
                    //int strHour = 0;
                    //int strMinutes = 0;
                    //if (TransTime.Length == 4)
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //}
                    //else
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //}
                    //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                }

            }

            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);

            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            UpdateTotals();
       
            RaiseOnSalesItemUpdatedEvent();


        }

        public void AddSaleItem2(int orderNumber, StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = false, string serialNumbers = null)
        {
            // string strDate=TransDate.ToString();
            // string strTime=TransTime.ToString();
            DataRow dr = this.enterpriseDataset.StockTransactionDetail1.NewRow();
            //dr["RecordId"] =             //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
            dr["OrderNumber"] = orderNumber;
            dr["InventoryId"] = stockInv.StockInventoryId;
            dr["StockId"] = stockInv.StockId;
            var stock = Stock.GetByStockId(stockInv.StockId);

            if (stock.IsItemTracked)
            {
                dr["IsSerialized"] = true;
                if (serialNumbers != null)
                    dr["serialNumbers"] = serialNumbers;
            }
            else
                dr["IsSerialized"] = false;

            if (stock.ShortDescription != null)
                dr["Description"] = stock.ShortDescription;
            else
                dr["Description"] = stock.Description;

            stock = null;
            dr["PackageId"] = stockInv.PackageId;
            dr["Quantity"] = qty;
            dr["UnitCost"] = stockInv.UnitCost;

            dr["TotalCost"] = qty * stockInv.UnitCost;

            decimal vatAmount = 0;
            if (!IsNotVATable)
            {
                vatAmount = Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }
            else
            {
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }

            dr["TotalPrice"] = qty * unitPrice;
            dr["Discount"] = 0;
            dr["UnitOfMeasure"] = uom;

            if (ip_address != "")
                dr["IP_Address"] = ip_address;

            if (machineName != "")
                dr["MachineName"] = machineName;

            dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
            if (TransDate != "")
            {
                var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);
                if (TransTime != "")
                {
                    dr["Time"] = Convert.ToInt32(TransTime);
                    //int strHour = 0;
                    //int strMinutes = 0;
                    //if (TransTime.Length == 4)
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //}
                    //else
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //}
                    //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                }

            }

            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);

            this.enterpriseDataset.StockTransactionDetail1.Rows.Add(dr);

        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            // stockInvDr = this.repositoryItemLookUpEditInvLookUp.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;

        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            // stockInvDr = this.repositoryItemLookUpEditInvLookUp.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;
            if (e.Column.FieldName == "SerialNumbers" || e.Column.FieldName == "Quantity")
                if (stock != null)
                    if (stock.IsItemTracked)
                    {
                        TimeSpan timeElapsed = DateTime.Now.Subtract(this.TransactionDate);
                        if (timeElapsed.TotalDays < Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal)
                        {
                            var testValuePrice = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]);
                            var testValueCost = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]);
                            var testValueSN = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]);
                            decimal unitPrice = 0;
                            decimal unitCost = 0;
                            if (!Convert.IsDBNull(testValuePrice))
                                unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                            if (!Convert.IsDBNull(testValueCost))
                                unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                            int itemCount = 0;
                            string serialNumbers = string.Empty;
                            if (!Convert.IsDBNull(testValueSN))
                                serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                            decimal freightCost = 0;

                            serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                            if (this.currentBranch != null)
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);

                        }
                    }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
            //  UpdateTotals();
            //  RaiseOnSalesItemUpdatedEvent();

        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            GridView view = lok.Properties.View;
            DataViewRecord selectedItem = view.GetFocusedRow() as DataViewRecord;


            if (lok.EditValue != null)
            {
                stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(lok.EditValue));
                stock = Stock.GetByStockId(stockInventory.StockId);

                if (!Convert.IsDBNull(selectedItem["UnitCost"]))
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], selectedItem["UnitCost"]);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], stockInventory.StockInventoryId);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsSerialized"], stock.IsItemTracked);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], Convert.ToString(selectedItem["Description"]));

                if (stockInventory.PackageId != null)
                {
                    package = new Package();
                    package = package.Load(Convert.ToInt32(stockInventory.PackageId));
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stockInventory.PackageId);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                    package = null;
                }
                else
                {
                    if (stock != null)
                    {
                        package = new Package();
                        package = package.Load(Convert.ToInt32(stock.PackageId));

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stock.PackageId);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                        package = null;
                    }
                }

                if (stock == null)
                    stock = Stock.GetByStockId(stockInventory.StockId);

                if (stock.PartNumber != null)
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PartNumber"], stock.PartNumber);


                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stockInventory.StockId);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], (decimal)stockInventory.OnHand);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockInventory.UnitCost);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], (decimal)stockInventory.RetailPrice);

                if (stock.IsItemTracked)
                {
                    decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                    decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    decimal freightCost = 0;

                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);

                    //  if (this.currentBranch != null)
                    //  {
                    //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * itemCount, 2));
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                    //  }

                }

                if (IsTaxInclude)
                {
                    Boolean IsNullIsTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"]));
                    Boolean IsNullUnitPriceTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));

                    if (IsNullIsTax)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"], true);
                        //if (IsNullUnitPriceTax)
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsUnitPriceTaxIncluded"], true);
                    }
                }
            }


        }


        public void LoadStockList()
        {
            progressBarControl1.Visible = true;
            progressBarControl1.BackColor = Color.Aquamarine;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.xpDataViewStockInventoryLookup.Count;
            progressBarControl1.Properties.Minimum = 0;


            foreach (DataViewRecord dr in this.xpDataViewStockInventoryLookup)
            {
                if (!CheckIfExist("InventoryId", dr["StockInventoryId"].ToString()))
                {
                    Stock stock = new Stock();
                    DataRow row = enterpriseDataset.StockTransactionDetail.NewRow();
                    stock = stock.Load(Convert.ToInt32(dr["StockId"]));
                    if (stock.IsActive)
                    {
                        Package pack = new Package();
                        row["StockId"] = stock.StockId;
                        row["UnitOfMeasure"] = stock.UnitOfMeasure;
                        row["Description"] = stock.Description;
                        row["InventoryId"] = (int)dr["StockInventoryId"];
                        if (stock.PartNumber != null)
                            row["PartNumber"] = stock.PartNumber;
                        // pack = pack.GetByUnitOfMeasure(stock.UnitOfMeasure, 1);
                        pack = pack.Load(Convert.ToInt32(stock.PackageId));
                        if (pack != null)
                        {
                            row["PackageId"] = pack.PackageId;
                            row["StockPackageType"] = pack.StockPackageType;
                        }
                        enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                        stock = null;
                        pack = null;
                        row = null;
                    }
                }

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            enterpriseDataset.StockTransactionDetail.AcceptChanges();
            progressBarControl1.Visible = false;
        }

        public void RemoveEmptyStocks()
        {
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail.Rows)
            {

                if (Convert.IsDBNull(dr["PackedQty"]))
                    dr["PackedQty"] = 0;
                if (Convert.IsDBNull(dr["Quantity"]))
                    dr["Quantity"] = 0;

                if ((decimal)dr["Quantity"] == 0 && (decimal)dr["PackedQty"] == 0)
                    dr.Delete();
            }
            enterpriseDataset.StockTransactionDetail.AcceptChanges();

        }



        private void toolStripDeleteItem_Click(object sender, EventArgs e)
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
                    DataRow dr = drs[i] as DataRow;
                    if (deletedRows == null)
                        deletedRows = new List<int>();
                    if (!Convert.IsDBNull(dr["RecordId"]))
                        deletedRows.Add(Convert.ToInt32(dr["RecordId"]));
                    dr.Delete();
                }
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }
        }

        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.ClearItems();
        }
        private List<int> deletedRows = null;

        public void ClearItems()
        {
            foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
            {
                // DataRow dr = drs[i] as DataRow;
                if (deletedRows == null)
                    deletedRows = new List<int>();
                if (!Convert.IsDBNull(dr["RecordId"]))
                    deletedRows.Add(Convert.ToInt32(dr["RecordId"]));
            }

            enterpriseDataset.StockTransactionDetail.Rows.Clear();
            enterpriseDataset.StockTransactionDetail.AcceptChanges();
            IsSaved = false;
        }

        private bool CheckIfExist(string ColumnName, string searchKey)
        {
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                foreach (DataRow row in this.enterpriseDataset.StockTransactionDetail.Rows)
                {
                    if (row[ColumnName].ToString() == searchKey)
                        return true;

                }
            return false;

        }

        private void reloadStockItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadStockList();
        }

        private void removeEmptyItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveEmptyStocks();
        }

        public void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false)
        {
            this.ParentName = nameSpace;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + this.Name.ToString(), this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void SaveLayout(string nameSpace, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name.ToString(), this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }

        public void ChangeGridViewEmptyBackColor(Color color, Color color2)
        {
            this.gridView1.Appearance.Empty.BackColor = color;
            if (color2 != Color.Empty)
                this.gridView1.Appearance.Empty.BackColor2 = color2;
        }

        public bool IsAllTakeOUT()
        {
            bool retValue = true;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    retValue = Convert.ToBoolean(drStock["IsSelected"]);
                else
                    retValue = false;
                if (!retValue)
                    return false;

            }
            return true;
        }
        public void AppendStock(int stockId, int? stockInventoryId = null)
        {
            DataRow dr;
            stock = Stock.GetByStockId(stockId);
            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //if (item.PackageId != null)
            //{
            //    Package pack = new Package();
            //    pack = pack.Load(Convert.ToInt32(item.PackageId));
            //    if (pack != null)
            //    {
            //        dr["StockPackageType"] = pack.StockPackageType;

            //        dr["PackageId"] = pack.PackageId;
            //    }
            //}
            // dr["InventoryId"] = item.StockId;
            //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
            //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
            //else
            //    dr["Description"] = drSource["Description"];


            dr["StockId"] = stockId;
            //   dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
            dr["Description"] = stock.Description;
            dr["UnitOfMeasure"] = stock.UnitOfMeasure;

            //dr["PackedQty"] = drSource["PackedQty"];
            //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
            //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
        }


        public bool IsSaved
        {
            get;
            set;
        }
        public bool HasItems
        {
            get
            {
                return this.stockTransactionDetailBindingSource.Count > 0;
            }

        }

        public decimal VATExemptSales
        {
            get;
            set;
        }
        public decimal ZeroRatedSales
        {
            get;
            set;
        }
        public decimal VATableSales
        {
            get;
            set;
        }
        public bool IsDecreaseUnitPriceIfNoReceiptRequired { get; set; }

        private void stockTransactionDetailBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            StockCount = this.stockTransactionDetailBindingSource.Count;
        }

        DataRowView focusedRow;
        private void addExcludeSpecificsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            focusedRow = gridView1.GetFocusedRow() as DataRowView;
            var invId = Convert.ToInt32(focusedRow["InventoryId"]);
            var invStock = StockInventory.GetByInventoryId(invId);
            var exIncl = ExInclusion.GetById(Convert.ToInt32(invStock.ExInclusionId));
            GetInventorySaleItem(Convert.ToInt32(focusedRow["OrderNumber"]), exIncl.StockClassId, exIncl.StockCategoryId);
        }


        public SimpleButton ActiveButton;

        private void GetInventorySaleItem(int orderNumber, int? stockClassId = null, int? stockCategoryId = null, int? stockFamilyId = null)
        {
            xdlgStockInventory dlg = new Enterprise.Controls.xdlgStockInventory();
            dlg.WarehouseId = Globals.DefaultBranch.WarehouseId;
            if (stockClassId != null)
                dlg.StockClassId = stockClassId;
            if (stockCategoryId != null)
                dlg.StockCategoryId = stockCategoryId;
            if (stockFamilyId != null)
                dlg.StockFamilyId = stockFamilyId;
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                ActiveButton = new SimpleButton();
                ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                //this.StockInventoryId = (int)ActiveButton.StockInventoryId;
                ActiveButton.StockInventory = StockInventory.GetByInventoryId((int)dlg.StockInventoryId);
                ActiveButton.Stock = Stock.GetByStockId(Convert.ToInt32(ActiveButton.StockInventory.StockId));
                this.Text = ActiveButton.Stock.ShortDescription;
                if (ActiveButton.Stock != null)
                    if (ActiveButton.Stock.IsItemTracked)
                    {
                        decimal unitPrice = 0;
                        decimal unitCost = 0;

                        int itemCount = 0;
                        var serialNumbers = ""; // gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                        decimal freightCost = 0;

                        ActiveButton.SerialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(ActiveButton.Stock, ActiveButton.StockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                        //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                        ActiveButton.Quantity = itemCount;
                        ActiveButton.UnitPrice = unitPrice;

                        //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                        //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                        //if (this.currentBranch != null)
                        //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                    }
                //ActiveButton.IsOther = true;
                //this.ToolTip = stock.Description;
                // stock = null;
                // if (btn.Image != null)
                //     this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(btn.Image);
                //if (btn.HotKey != 0)
                //    this.HotKey = btn.HotKey;
                GetQtyOrWeight(orderNumber);
            }
        }


        private void GetQtyOrWeight(int orderNumber)
        {
            if (ActiveButton.StockInventoryId > 0)
            {
                xDlgCount dlg = new xDlgCount();
                if (ActiveButton.Stock.IsItemTracked)
                    dlg.QtyOrWeight = ActiveButton.Quantity;

                dlg.IsAllowNoPrice = false;

                dlg.Text += " - " + ActiveButton.Stock.Description;
                dlg.StockInventoryId = ActiveButton.StockInventoryId;
                dlg.StockClassId = ActiveButton.StockClassId;

                if (ActiveButton.StockInventory.RetailPrice == 0)
                    dlg.IsGetUnitPrice = true;

                dlg.ShowDialog();
                if (dlg.DialogResult == DialogResult.OK)
                {
                    this.ActiveButton.IsTakeOUT = dlg.IsTakeOUT;
                    this.ActiveButton.Quantity = (decimal)dlg.QtyOrWeight;
                    if (dlg.IsGetUnitPrice)
                    {
                        this.ActiveButton.UnitPrice = dlg.UnitPrice;
                        this.ActiveButton.StockInventory.RetailPrice = Convert.ToDecimal(dlg.UnitPrice);
                    }
                    var othrInvStock = StockInventory.GetByInventoryId(Convert.ToInt32(dlg.StockInventoryId));
                    AddSaleItem2(Convert.ToInt32(orderNumber), othrInvStock, Convert.ToDecimal(dlg.UnitPrice), (decimal)dlg.QtyOrWeight, Package.GetByPackageId(Convert.ToInt32(othrInvStock.PackageId)).UnitOfMeasure, serialNumbers: ActiveButton.SerialNumbers);
                    //RaiseOnStockConfirmedUpdatedEvent();
                }
                //if (ActiveButton.IsOther)
                //{
                //    ActiveButton.IsOther = false;
                //    ActiveButton.StockInventoryId = 0;
                //    ActiveButton.StockInventory = null;
                //    ActiveButton.Stock = null;
                //}
            }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            GridView view = sender as GridView;
            focusedRow = view.GetFocusedRow() as DataRowView;
            if (focusedRow != null)
            {
                var stockId = focusedRow["StockId"];
                if (!Convert.IsDBNull(stockId))
                    if (Convert.ToInt32(stockId) > 0)
                        stock = Stock.GetByStockId((int)stockId);
            }

            UpdateTotals();
            //  var fcd = view.GetFocusedRow();
        }

        private void gridControl1_ViewRegistered(object sender, ViewOperationEventArgs e)
        {
            GridControl grid = sender as GridControl;
            if (e.View.Name != grid.MainView.Name)
            {
                // GridView view = e.View
            }
        }

        private void gridControl1_ViewRemoved(object sender, ViewOperationEventArgs e)
        {
            GridControl grid = sender as GridControl;
            if (e.View.Name != grid.MainView.Name)
            {

            }
        }
        bool initialized1 = false;
        bool initialized2 = false;
        bool lSaved = false;
        private void gridView1_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            //if (initialized1 && e.RelationIndex == 0 || initialized2 && e.RelationIndex == 1)
            //    return;

            GridView gvDetail = (GridView)gridView1.GetDetailView(e.RowHandle, e.RelationIndex);
            //  if (!initialized1)
            {
                lSaved = McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.ParentName + this.Name.ToString() + "1", gvDetail);
                // initialized1 = true;
            }
        }

        private void gridView1_MasterRowExpanding(object sender, MasterRowCanExpandEventArgs e)
        {

        }

        private void gridView1_MasterRowCollapsing(object sender, MasterRowCanExpandEventArgs e)
        {
            //if (initialized1 && e.RelationIndex == 0 || initialized2 && e.RelationIndex == 1)
            //    return;

            GridView gvDetail = (GridView)gridView1.GetDetailView(e.RowHandle, e.RelationIndex);
            //if (initialized1)
            //{
            if (!lSaved)
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.ParentName + this.Name.ToString() + "1", gvDetail);
            // initialized1 = false;
            // lSaved = true;
            // }
        }

        private void gridView1_MasterRowCollapsed(object sender, CustomMasterRowEventArgs e)
        {

        }

        private void gridView1_Layout(object sender, EventArgs e)
        {
            lSaved = false;
        }

        private void xctlSalesDetail_Load(object sender, EventArgs e)
        {

            if (!this.IsInDesignMode())
            {
                Globals.AddColumn(ref this.enterpriseDataset, "JobOrderDetailId", typeof(int));
                LoadCostCenter();

                this.gridControl1.SetDefaultOptions(this, this.gridView1);
                if (Enterprise.Controls.Globals.IsFrontEndForFood)
                    this.colIsSelected.Visible = true;
                else
                    this.colIsSelected.Visible = false;
            }
        }

        public void SetBuyer(Customer customer = null, Member member = null, Branch branch = null, Contact contact = null, Personnel personnel = null, Provider provider = null)
        {
            this.CurrentCustomer = customer;
            this.CurrentPersonnel = personnel;
            this.CurrentProvider = provider;
            this.CurrentMember = member;
            this.CurrentBranch = branch;
            this.CurrentContact = contact;
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            Enterprise.Controls.DerivedClasses.McGridView view = sender as Enterprise.Controls.DerivedClasses.McGridView;
            //if (e.HitInfo.InDataRow)
            // {
            if (e.Menu != null)
            {
                e.Menu.Items.Add(new DXMenuItem("Delete Selected Item/s", toolStripDeleteItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear Items", clearItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Reload Stock Items", reloadStockItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Add/Exclude Items", addExcludeSpecificsToolStripMenuItem_Click));
                // e.Menu.Items.Add(new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click));
            }
            //view.GridView_PopupMenuShowing(sender, e);
        }

        private void repositoryItemSearchLookUpEdit1_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit grd = sender as SearchLookUpEdit;
            //if (Enterprise.Controls.Globals.IsConfigure)
            grd.SaveGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEdit1_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit grd = sender as SearchLookUpEdit;
            grd.RestoreGridLayout(this.Name);
        }

        public void ShowFooter(bool IsShowFooter)
        {
            this.gridView1.OptionsView.ShowFooter = IsShowFooter;
        }

        private void repositoryItemSearchLookUpEdit1View_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);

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

        private void repositoryItemCalcEditQty_Click(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            if (stock != null)
                if (stock.IsItemTracked)
                {
                    TimeSpan timeElapsed = DateTime.Now.Subtract(this.TransactionDate);
                    if (timeElapsed.TotalDays < Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal)
                    {
                        if (!Convert.IsDBNull(calc.EditValue))
                            if (Convert.ToDecimal(calc.EditValue) == 0)
                            {
                                decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                                decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));

                                int itemCount = 0;
                                string serialNumbers = string.Empty;
                                var testValue = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]);
                                if (!Convert.IsDBNull(testValue))
                                    serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                                decimal freightCost = 0;
                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                                if (this.currentBranch != null)
                                {
                                    // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * itemCount, 2));
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                                }

                            }
                    }
                }
        }

        private void repositoryItemCalcEditQty_EditValueChanged(object sender, EventArgs e)
        {

            CalcEdit calc = sender as CalcEdit;

            if (Convert.ToDecimal(calc.EditValue) == 0)
            {
                DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
                Enterprise.Controls.Globals.ComputePrice(currentRow);

            }
        }

        private void repositoryItemCalcEditQty_DoubleClick(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            if (stock != null)
                if (stock.IsItemTracked)
                    if (Convert.ToDecimal(calc.EditValue) == 0)
                    {
                        decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                        decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));

                        int itemCount = 0;
                        var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                        decimal freightCost = 0;
                        serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                        if (this.currentBranch != null)
                        {
                            // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * itemCount, 2));
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                        }


                    }
        }

        private void repositoryItemLookUpEditInvLookUp_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

        }

        private void repositoryItemLookUpEditInvLookUp_Popup(object sender, EventArgs e)
        {

        }

        private void repositoryItemCheckEditIsTaxIncluded_CheckedChanged(object sender, EventArgs e)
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

        private void repositoryItemCheckEditIssUnitPriceTaxExcluded_CheckStateChanged(object sender, EventArgs e)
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

        public void RecomputeTax()
        {
            StockInventory invStock = null;
            for (int i = 0; i < gridView1.DataRowCount; i++)
            {
                if (!Convert.IsDBNull(gridView1.GetRowCellValue(i, "InventoryId")))
                    {
                    var invId = gridView1.GetRowCellValue(i, "InventoryId");
                    invStock = StockInventory.GetByInventoryId(Convert.ToInt32(invId));
                }
                gridView1.SetRowCellValue(i, "IsTaxIncluded", this.IsTaxInclude);
                gridView1.SetRowCellValue(i, "UnitPriceIsTaxIncluded", this.IsTaxInclude);
                //  if (!this.IsTaxInclude)
                decimal unitPrice = 0;
                if (!Convert.IsDBNull(gridView1.GetRowCellValue(i, "RetailPrice")))
                    unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(i, "RetailPrice"));
                if (unitPrice == 0)
                    unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(i, "UnitPrice"));

                if (this.IsTaxInclude)
                {
                    gridView1.SetRowCellValue(i, "UnitPrice", unitPrice);
                }
                else
                {
                    if (invStock != null)
                        if (!invStock.IsRetailPriceVATExclusive)
                        {
                            if (IsDecreaseUnitPriceIfNoReceiptRequired)
                            {
                                var isUnitPriceWithTax = gridView1.GetRowCellValue(i, "UnitPriceIsTaxIncluded");
                                var unitPriceTaxExcluded = ((decimal)unitPrice / (1 + ((decimal)Enterprise.Controls.Globals.VAT_OutputRate)));
                                gridView1.SetRowCellValue(i, "IsTaxIncluded", this.IsTaxInclude);
                                gridView1.SetRowCellValue(i, "UnitPriceTaxIncluded", false);
                                gridView1.SetRowCellValue(i, "RetailPrice", unitPrice);
                                gridView1.SetRowCellValue(i, "UnitPrice", unitPriceTaxExcluded);
                            }
                        }
                }
                // var row = gridView1.GetDataRow(i);
                // Globals.ComputePrice(ref row);
            }
        }

        private void gridView1_ColumnWidthChanged(object sender, DevExpress.XtraGrid.Views.Base.ColumnEventArgs e)
        {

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

        private void repositoryItemSearchLookUpEditStock_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit grd = sender as SearchLookUpEdit;
            // if (Enterprise.Controls.Globals.IsConfigure)
            grd.SaveGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEditStock_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit grd = sender as SearchLookUpEdit;
            grd.RestoreGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEditStock_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xdlgStock dlg = new xdlgStock();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                LoadStocks();
                this.repositoryItemSearchLookUpEditStock.DataSource = this.xpDataViewStock;

                //  strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewGenericDescription) + " FROM StockGenericDescriptionView order by StockGenericDescription";
                //   SelectedData result2 = Session.ExecuteQuery(strSQL);
                //   this.xpDataViewGenericDescription.LoadData(result2);
                e.NewValue = dlg.StockId;
            }

        }

        private void repositoryItemSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            GridView view = lok.Properties.View;
            DataViewRecord selectedItem = view.GetFocusedRow() as DataViewRecord;


            if (lok.EditValue != null)
            {
                stockInventory = null;// StockInventory.GetByInventoryId(Convert.ToInt32(lok.EditValue));
                stock = Stock.GetByStockId(Convert.ToInt32(lok.EditValue));


                //                if (!Convert.IsDBNull(selectedItem["UnitCost"]))
                //                  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], selectedItem["UnitCost"]);
                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], stockInventory.StockInventoryId);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsSerialized"], stock.IsItemTracked);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);

                if (stockInventory != null)
                {
                    if (stockInventory.PackageId != null)
                    {
                        package = new Package();
                        package = package.Load(Convert.ToInt32(stockInventory.PackageId));
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stockInventory.PackageId);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                        package = null;
                    }
                }
                else
                {
                    if (stock != null)
                    {
                        package = new Package();
                        package = package.Load(Convert.ToInt32(stock.PackageId));

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stock.PackageId);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                        package = null;
                    }
                }

                if (stock == null && stockInventory != null)
                    stock = Stock.GetByStockId(stockInventory.StockId);

                if (stock.PartNumber != null)
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PartNumber"], stock.PartNumber);


                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stock.StockId);

                //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], (decimal)stockInventory.OnHand);
                //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockInventory.UnitCost);
                // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], (decimal)stockInventory.RetailPrice);

                if (stock.IsItemTracked && stockInventory != null)
                {
                    decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                    decimal unitCost = 0;// Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    decimal freightCost = 0;

                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);

                    //  if (this.currentBranch != null)
                    //  {
                    //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * itemCount, 2));
                    // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                    //  }

                }

                if (IsTaxInclude)
                {
                    Boolean IsNullIsTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"]));
                    Boolean IsNullUnitPriceTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));

                    if (IsNullIsTax)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"], true);
                        //if (IsNullUnitPriceTax)
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsUnitPriceTaxIncluded"], true);
                    }
                }
            }


        }

        private void gridControl1_Load(object sender, EventArgs e)
        {
            AddIntColumn("FormulationDetailId");
        }

        public void AddIntColumn(string columnName)
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = typeof(int);
                column.DefaultValue = DBNull.Value;

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;

                //IsPrimaryKeyInserted = true;
            }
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
            // this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;


        }

        private void repositoryItemMcSearchLookUpEditJob_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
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

        private void repositoryItemMcSearchLookUpEditJob_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            GridView view = lok.Properties.View;
            DataViewRecord selectedItem = view.GetFocusedRow() as DataViewRecord;


            if (lok.EditValue != null)
            {
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], selectedItem["JobDescription"]);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["JobId"], selectedItem["JobId"]);
                var pack = MeasurementUnit.GetByUoM("Job");
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], "Job");
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], pack.PackageId);
            }
        }
    }

}