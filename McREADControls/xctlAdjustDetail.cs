using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.Data.Filtering;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Collections;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlAdjustDetail : Enterprise.Controls.DerivedClasses.McControl
    {
        private stockItem _StockItem;
        private int _LastInventoryId;
        private int _LastStockId;
        private StockConversionDetail _WholesaleToRetail;
        private int _CompanyId;
        private bool _IsSaleTransaction;
        private SalesDetail salesDetail;
        private Package package;
        private StockAdjustmentDetail adjust;
        private DeliveryDetail DRStock;
        private StockRequestDetail SRDetail;
        StockInventory stockInventory;
        //StockAdjustmentDetail stockAdjustmentDetail;
        Stock stock;
        //VoucherDetail voucherDetail;
        private DataViewRecord stockInvDr;


        public bool IsIgnoreCost
        {
            get;
            set;
        }
        public int WarehouseID
        {
            get;
            set;
        }
        public bool IsSaleTransaction
        {
            get { return _IsSaleTransaction; }
            set
            {
                _IsSaleTransaction = value;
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


        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAdjustItemUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnAdjustItemUpdatedEventHandler OnAdjustItemUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAdjustItemUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnAdjustItemUpdatedEvent != null)
                OnAdjustItemUpdatedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAdjustmentDetailSavedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnAdjustmentDetailSavedEventHandler OnAdjustmentDetailSavedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAdjustmentDetailSavedEvent()
        {
            // Raise the event by using the () operator.
            if (OnAdjustmentDetailSavedEvent != null)
                OnAdjustmentDetailSavedEvent(this, new EventArgs());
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
        private double _Discount;
        public double Discount
        {
            get { return _Discount; }
            set
            {
                _Discount = value;

            }
        }


        public StockConversionDetail wholesaleToRetail
        {
            get { return _WholesaleToRetail; }
            set
            {
                _WholesaleToRetail = value;
            }
        }



        public int LastInventoryId
        {
            get { return _LastInventoryId; }
            set
            {
                _LastInventoryId = value;
            }
        }

        public int LastStockId
        {
            get { return _LastStockId; }
            set
            {
                _LastStockId = value;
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


        public xctlAdjustDetail()
        {
            InitializeComponent();
            // this.xpDataViewStockInventory1.PopulateProperties();
        }

        private string fname;
        public void LoadRef()
        {
            fname = this.Name + this.repositoryItemSearchLookUpEdit1View.Name.ToString();
            // this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
            this.StockItem = new stockItem();
            this.colUnitCost.OptionsColumn.AllowEdit = false;
            this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
            this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);

        }

        private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (this.enterpriseDataset.Package.Rows.Count == 1)
            {
                DataRow dr = this.enterpriseDataset.Package.Rows[0];
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == drTrans["UnitOfMeasure"].ToString().Trim())
                    drTrans["PackageId"] = dr["PackageId"];
            }
            else if (this.enterpriseDataset.Package.Rows.Count > 1)
            {
                //delete if UoM is different from Package UoM
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() != drTrans["UnitOfMeasure"].ToString().Trim())
                {
                    // this.enterpriseDataset.Package.Rows[0].Delete();
                }


            }

        }



        public void SaveLayout(string nameSpace)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + "-" + fname, this.repositoryItemSearchLookUpEdit1View, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + "-" + this.Name.ToString(), this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public void RestoreLayout(string nameSpace)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + fname, this.repositoryItemSearchLookUpEdit1View, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + "-" + this.Name.ToString(), this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }
        public void LoadInventory(int warehouseID = 0)
        {
            if (warehouseID == 0)
                warehouseID = this.WarehouseID;
            this.xpDataViewStockInventory1.WhereClause = " WarehouseID=" + warehouseID;
            this.xpDataViewStockInventory1.LoadData();
        }
        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            switch (e.Column.Name)
            {
                case "colInventoryId":
                    {
                        // var tockInvDr = this.repositoryItemSearchLookUpEdit1View..GetFocusedRow();
                        // MessageBox.Show(Convert.ToString(e.Value));
                        if (stockInvDr != null)
                        {
                            if (stockInvDr["UnitOfMeasure"] != null)
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stockInvDr["UnitOfMeasure"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], stockInvDr["UnitCost"]);
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["RetailPrice"], stockInvDr["RetailPrice"]);
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], stockInvDr["StockId"]);
                        }
                    }

                    break;
                case "colQuantity":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailCost"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailPrice"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                        }
                    }
                    break;
                case "colComposition":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Onhand"]));
                        if (!IsNull)
                        {
                            //  decimal nAdjust = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Onhand"]));
                            //  decimal nQty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));


                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"], Convert.ToDecimal(Convert.ToDecimal(e.Value) - Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Onhand"]))));
                            //  gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            //   gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                        }
                    }
                    break;
                case "colRetailPrice":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                        }
                    }
                    break;
                case "colDiscount":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        }


                    }
                    break;
            }
        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            DataRowView row = e.Row as DataRowView;
            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            if (!Convert.IsDBNull(row["Quantity"]))
                StockItem.Quantity = Convert.ToDecimal(row["Quantity"]);
            if (!Convert.IsDBNull(row["StockId"]))
                StockItem.StockId = Convert.ToInt32(row["StockId"]);
            if (!Convert.IsDBNull(row["InventoryId"]))
                StockItem.InventoryId = Convert.ToInt32(row["InventoryId"]);
            if (!Convert.IsDBNull(row["TotalCost"]))
            {
                StockItem.TotalCost = Convert.ToDecimal(row["TotalCost"]);
                StockItem.PackTotalCost = StockItem.TotalCost;
            }
            if (!Convert.IsDBNull(row["UnitCost"]))
            {
                StockItem.UnitCost = Convert.ToDecimal(row["UnitCost"]);
                StockItem.PackUnitCost = StockItem.UnitCost;
            }
            // if (!Convert.IsDBNull(row["PackedTotalCost"]))
            //     StockItem.PackTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"]));
            //if (!Convert.IsDBNull(row["PackedUnitCost"]))
            //StockItem.PackUnitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

            RaiseOnAdjustItemUpdatedEvent();

        }
        public void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Aqua;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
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
                        voucherHeader.DocumentId = docLog.GetNextDocNo("APV", Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(sales.TransactionDate), Globals.DefaultBranch.BranchId);

                        voucherHeader.TransactionId = sales.TransactionId;
                        voucherHeader.TransactionDate = sales.TransactionDate;
                        voucherHeader.ProviderId = rcptHdr.ProviderId;
                        voucherHeader.DatePrepared = DateTime.Now;
                        voucherHeader.Particulars = "Stock Purchase On Account";
                        voucherHeader.IsValidated = true;
                        voucherHeader.IsCancelled = false;
                        voucherHeader.PreparedBy = seller.Fullname;
                        voucherHeader.Save();

                        CompanyAccountingSetup accSetup = null;
                        accSetup = Enterprise.Controls.Globals.CompanyAccountSetup;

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


                        JournalHeader journalHeader = new JournalHeader();
                        journalHeader.DocumentId = voucherHeader.DocumentId;
                        journalHeader.TransactionId = voucherHeader.TransactionId;
                        journalHeader.TransactionDate = voucherHeader.TransactionDate;
                        journalHeader.VoucherId = voucherHeader.VoucherId;
                        journalHeader.Particulars = "Purchases";
                        journalHeader.IsCancelled = false;
                        journalHeader.Save();

                        voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
                        voucherHeader.Save();

                        JournalDetail journalDetail = new JournalDetail();
                        journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
                        journalDetail.ProviderId = voucherHeader.ProviderId;
                        journalDetail.IsCancelled = false;
                        journalDetail.Debit = Convert.ToDecimal(rcptDtl.UnitCost);
                        journalDetail.Credit = 0;
                        journalDetail.AccountId = Convert.ToInt32(accSetup.PurchasesTradeId);
                        journalDetail.Save();

                        journalDetail.JournalDetailId = 0;
                        journalDetail.Debit = 0;
                        journalDetail.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                        //if (xctlSupplierHeader1.PurchaseIsCash)
                        //{
                        //    journalDetail.ProviderId = Convert.ToInt32(accSetup.CashOnHandId);
                        //}
                        //else if ((xctlSupplierHeader1.PurchaseIsCredit))
                        //{
                        journalDetail.AccountId = Convert.ToInt32(accSetup.AccountsPayableId);
                        //}
                        journalDetail.Save();

                        //Save to Accounts payable Register

                        AccountsPayable ap = new AccountsPayable();
                        ap.DocumentId = voucherHeader.DocumentId;
                        ap.Amount = rcptDtl.UnitCost;
                        ap.ProviderId = rcptHdr.ProviderId;
                        ap.Reference = "Sales#" + sales.SalesHeaderId.ToString();
                        ap.DueDate = sales.TransactionDate;
                        ap.TransactionDate = sales.TransactionDate;
                        ap.AmountPaid = 0;
                        ap.Balance = rcptDtl.UnitCost;
                        ap.Save();


                        ProviderLedger apl = new ProviderLedger();
                        apl.DocumentId = voucherHeader.DocumentId;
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


                }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            progressBarControl1.Visible = false;

        }

        public void SaveToSales(SalesHeader sales, Int32 transactionId)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Azure;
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
                salesDetail.PackageId = Convert.ToInt32(drStock["PackagedId"]);
                salesDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                salesDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                salesDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                salesDetail.UnitPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                salesDetail.TotalAmount = Convert.ToDecimal(drStock["NetPrice"]);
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
        public void SaveToAdjustment(StockAdjustment adjustHeader, Session session = null)
        {
            if (session == null)
                session = new Session();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Beige;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


           // session.BeginTransaction();
            try
            {
                foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
                {
                    //Get stock definition details 
                    stock = new Stock(session);
                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                    adjust = new StockAdjustmentDetail(session);
                    stockInventory = new StockInventory(session);

                    adjust.StockAdjustmentId = adjustHeader.StockAdjustmentId;
                    //adjust..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                    adjust.BaseUnitOfMeasure = stock.UnitOfMeasure;
                    adjust.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    adjust.StockId = Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["PackageId"]))
                        adjust.PackageId = Convert.ToInt32(drStock["PackageId"]);
                    //Composition field used for actual field
                    if (!Convert.IsDBNull(drStock["Composition"]))
                        adjust.Actual = Convert.ToDecimal(drStock["Composition"]);
                    if (!Convert.IsDBNull(drStock["OnHand"]))
                        adjust.OnHand = Convert.ToDecimal(drStock["OnHand"]);
                    adjust.Quantity = Convert.ToDecimal(drStock["Quantity"]);

                    adjust.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    adjust.TotalCost = Math.Abs(Convert.ToDecimal(drStock["TotalCost"]));
                    adjust.Save();
                    stockInventory = stockInventory.Load(Convert.ToInt32(adjust.InventoryId));
                    if (Globals.IsEnableInventory)
                        if (stockInventory.IsOnline)
                            stockInventory.Update(adjust, stock, adjustHeader);
                    stockInventory = null;
                    stock = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                //session.CommitTransaction();

                progressBarControl1.Visible = false;
                RaiseOnAdjustmentDetailSavedEvent();
            }
            catch
            {
                //session.RollbackTransaction();
                progressBarControl1.Visible = false;
            }

        }

        public void SaveToDelivery(Delivery adjustHeader)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Bisque;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["Quantity"]))
                    if (Convert.ToDecimal(drStock["Quantity"]) > 0)
                    {
                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                        DRStock = new DeliveryDetail();
                        stockInventory = new StockInventory();

                        DRStock.DeliveryId = adjustHeader.DeliveryId;
                        //DRStock..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                        DRStock.UnitOfMeasure = stock.UnitOfMeasure;
                        DRStock.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                        DRStock.StockId = stock.StockId; // Convert.ToInt32(drStock["StockId"]);
                        if (!Convert.IsDBNull(drStock["PackageId"]))
                            DRStock.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        DRStock.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                        DRStock.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        // DRStock.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                        DRStock.Save();
                        if (Globals.IsEnableInventory)
                        {
                            stockInventory = stockInventory.Load(Convert.ToInt32(DRStock.InventoryId));
                            stockInventory.Update(DRStock, stock, adjustHeader);
                            stockInventory = null;
                        }
                        stock = null;
                    }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;
            RaiseOnAdjustmentDetailSavedEvent();
        }

        public void SaveToRequest(StockRequest adjustHeader)
        {

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.BurlyWood;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRowView SRRow in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(SRRow["QtyRqstd"]))
                    if (Convert.ToDecimal(SRRow["QtyRqstd"]) > 0)
                    {
                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(SRRow["StockId"]));
                        SRDetail = new StockRequestDetail();
                        stockInventory = new StockInventory();

                        SRDetail.StockRequestId = adjustHeader;
                        //SRDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                        SRDetail.UnitOfMeasure = stock.UnitOfMeasure;
                        SRDetail.InventoryId = Convert.ToInt32(SRRow["InventoryId"]);
                        SRDetail.StockId = stock; // Convert.ToInt32(SRDetail["StockId"]);
                        if (!Convert.IsDBNull(SRRow["PackageId"]))
                            SRDetail.PackageId.PackageId = Convert.ToInt32(SRRow["PackageId"]);
                        SRDetail.OnHand = Convert.ToDecimal(SRRow["Onhand"]);

                        SRDetail.QtyRqstd = Convert.ToDecimal(SRRow["QtyRqstd"]);
                        SRDetail.UnitCost = Convert.ToDecimal(SRRow["UnitCost"]);
                        // SRDetail.TotalCost = Convert.ToDecimal(SRDetail["TotalCost"]);
                        SRDetail.Save();
                        // stockInventory = stockInventory.Load(Convert.ToInt32(SRDetail.InventoryId));
                        //  stockInventory.Update(SRDetail, stock, adjustHeader);
                        //  stockInventory = null;
                        stock = null;
                    }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;

            RaiseOnAdjustmentDetailSavedEvent();
        }

        public void LoadStockRequestItems(int stockRequestId, Session session = null)
        {

            if (session == null)
                session = new Session();
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection DRs = new XPCollection(session, typeof(StockRequestDetail), CriteriaOperator.Parse("StockRequestId=" + stockRequestId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = DRs.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (DRs.Count > 0)
            {
                foreach (StockRequestDetail item in DRs)
                {

                    // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    if (item.PackageId != null)
                    {
                        Package pack = new Package();
                        pack = pack.Load(Convert.ToInt32(item.PackageId));
                        if (pack != null)
                        {
                            dr["StockPackageType"] = pack.StockPackageType;

                            dr["PackageId"] = pack.PackageId;
                        }
                    }
                    if (item.PackageId != null)

                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId, (int)item.PackageId.PackageId);
                    else
                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId);

                    StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);

                    dr["OnHand"] = stockInv.OnHand;

                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];
                    dr["StockId"] = item.StockId.StockId;
                    dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    dr["Description"] = item.StockId.Description;
                    dr["QtyRqstd"] = item.QtyRqstd;
                    dr["Quantity"] = item.Quantity;
                    dr["UnitOfMeasure"] = item.UnitOfMeasure;
                    dr["UnitCost"] = item.UnitCost;
                    dr["TotalCost"] = item.UnitCost * item.Quantity;

                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    //{
                    //    this.colPackedQty.Visible = true;
                    //    this.colPackedUnitCost.Visible = true;
                    //    this.colPackedTotalCost.Visible = true;
                    //    this.colPackageId.Visible = true;
                    //}

                    //dr["PackedQty"] = drSource["PackedQty"];
                    //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    stockInv = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }

        private int GetInventoryIdByStockIdAndPackageId(int stockId, int packageId = 0)
        {
            int retValue = 0;
            foreach (DataViewRecord rec in this.xpDataViewStockInventory1)
            {
                if ((int)rec["StockId"] == stockId)
                {
                    if (packageId > 0)
                    {
                        if (!Convert.IsDBNull(rec["PackageId"]))
                            if ((int)rec["PackageId"] == packageId)
                            {
                                retValue = (int)rec["StockInventoryId"];
                            }
                            else
                                retValue = (int)rec["StockInventoryId"];

                    }
                    else
                        retValue = (int)rec["StockInventoryId"];
                }
            }
            return retValue;
        }




        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            if (Globals.IsEnableInventory)
            {
                if (IsSaleTransaction && !IsIgnoreCost)
                {
                    Decimal unitcost = Convert.ToDecimal(stockInvDr["UnitCost"]);
                    Decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["RetailPrice"]));
                    if (unitPrice <= unitcost)
                    {
                        MessageBox.Show("Unit Price Cannot be less than or equal to Unit Cost");
                        e.Valid = false;
                        return;
                    }
                }
                else
                    e.Valid = true;
            }
            else
                e.Valid = true;
            return;
        }

        private void xctlAdjustDetail_Load(object sender, EventArgs e)
        {
            // LoadRef();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        //public List<StockConversionDetail> SaveToStoreWithdrawal(StockConversion adjustHeader)
        //{
        //    List<StockConversionDetail> std = new List<StockConversionDetail>();
        //    foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
        //    {

        //        //Get stock definition details 
        //        stock = new Stock();
        //        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
        //        StockConversionDetail storeWithdrawal = new StockConversionDetail();
        //        stockInventory = new StockInventory();

        //        storeWithdrawal.StockConversionHeaderId = adjustHeader.StockConversionId;
        //        storeWithdrawal.TransactionDate = adjustHeader.TransactionDate;
        //        storeWithdrawal.TransactionId = adjustHeader.TransactionId;
        //        storeWithdrawal.UnitOfMeasure = stock.UnitOfMeasure;
        //        storeWithdrawal.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
        //        storeWithdrawal.StockId = Convert.ToInt32(drStock["StockId"]);
        //        if (!Convert.IsDBNull(drStock["PackageId"]))
        //            storeWithdrawal.PackageId = Convert.ToInt32(drStock["PackageId"]);
        //        storeWithdrawal.QuantityOut = Convert.ToDecimal(drStock["Quantity"]);
        //        storeWithdrawal.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
        //        storeWithdrawal.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
        //        storeWithdrawal.Save();
        //        if (!adjustHeader.IsDoNotUpdateInventory)
        //        {
        //            stockInventory = stockInventory.Load(Convert.ToInt32(storeWithdrawal.InventoryId));
        //            stockInventory.Update(storeWithdrawal, stock, adjustHeader);
        //            stockInventory = null;
        //        }
        //        stock = null;
        //        std.Add(storeWithdrawal);
        //    }
        //    RaiseOnAdjustmentDetailSavedEvent();
        //    return std;
        //}

        private void repositoryItemLookUpEditInvLookUp_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            this.LastInventoryId = Convert.ToInt32(sndr.EditValue);
        }

        //private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        //{
        //    LookUpEdit lokup = sender as LookUpEdit;
        //    this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
        //    if (this.enterpriseDataset.Package.Rows.Count == 1)
        //    {
        //        DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
        //        DataRow dr = this.enterpriseDataset.Package.Rows[0];
        //        drTrans["PackageId"] = dr["PackageId"];
        //    }

        //}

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

        private void repositoryItemSearchLookUpEditInv_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lokup = sender as SearchLookUpEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            //stockInvDr = this.repositoryItemSearchLookUpEdit1View.GetetFocusedRow() as DataViewRecord;
            stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(lokup.EditValue));
            // if (stockInventory.OnHand!= null)
            drTrans["OnHand"] = (decimal)stockInventory.OnHand;

            // inv = inv.Load();
            Stock stock = new Stock();
            stock = stock.Load(stockInventory.StockId);
            drTrans["Description"] = stock.Description;
            drTrans["StockId"] = stockInventory.StockId;
            drTrans["BrandId"] = stock.StockBrandId;

            drTrans["UnitOfMeasure"] = (string)stock.UnitOfMeasure;

            if (stockInventory.PackageId != null)
            {
                package = new Package();
                package = package.Load(Convert.ToInt32(stockInventory.PackageId));
                string criteria = "[PackageId]=" + package.PackageId.ToString();
                xpDataViewPackage1.FilterString = criteria;
                // this.packageTableAdapter.FillByPackageId(this.enterpriseDataset.Package, package.PackageId);
                drTrans["PackageId"] = stockInventory.PackageId;
                if (stock.StockBrandId != null)
                    //drTrans["PackageId"] = package.PackageId;
                    //drTrans["Contents"] = package.NumberOfContents;
                    drTrans["StockPackageType"] = package.StockPackageType;
                drTrans["UnitOfMeasure"] = (string)stock.UnitOfMeasure;
            }

        }

        private void packageTypeBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit1View_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {

            GridView sndr = (GridView)sender;
            stockInvDr = sndr.GetFocusedRow() as DataViewRecord;
        }

        private void repositoryItemSearchLookUpEdit1View_RowClick(object sender, RowClickEventArgs e)
        {
            GridView sndr = (GridView)sender;
            stockInvDr = sndr.GetFocusedRow() as DataViewRecord;
        }

        public void AddItemForAdjustment(int stockInvId, decimal Qty = 0)
        {
            DataRow row = enterpriseDataset.StockTransactionDetail.NewRow();
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockInvId));

            if (stockInventory.IsActive)
                if (stockInventory.OnHand != 0)
                {
                    Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));
                    Package pack = new Package();
                    row["StockId"] = stock.StockId;
                    row["InventoryId"] = stockInventory.StockInventoryId;
                    row["UnitOfMeasure"] = stock.UnitOfMeasure;
                    row["Description"] = stock.Description;
                    if (stock.StockBrandId != null)
                        row["BrandId"] = stock.StockBrandId;
                    pack = pack.Load(Convert.ToInt32(stockInventory.PackageId));
                    if (pack != null)
                    {
                        row["PackageId"] = pack.PackageId;
                        row["StockPackageType"] = pack.StockPackageType;
                        row["UnitOfMeasure"] = pack.UnitOfMeasure;
                    }
                    row["Quantity"] = -stockInventory.OnHand;
                    row["OnHand"] = stockInventory.OnHand;

                    enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                    enterpriseDataset.StockTransactionDetail.AcceptChanges();

                    stockInventory = null;
                    stock = null;
                    pack = null;
                    row = null;
                }

        }

        public void LoadInventoryList()
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Cyan;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.xpDataViewStockInventory1.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataViewRecord dr in this.xpDataViewStockInventory1)
            {
                if (!Convert.IsDBNull(dr["StockInventoryId"]))
                    if (!CheckIfExist("InventoryId", dr["StockInventoryId"].ToString()))
                    {
                        DataRow row = enterpriseDataset.StockTransactionDetail.NewRow();
                        StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(dr["StockInventoryId"]));

                        if (stockInventory.IsActive)
                        {
                            Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));
                            Package pack = new Package();
                            row["StockId"] = stock.StockId;
                            row["InventoryId"] = stockInventory.StockInventoryId;
                            row["OnHand"] = stockInventory.OnHand;
                            row["UnitOfMeasure"] = stock.UnitOfMeasure;
                            row["Description"] = stock.Description;
                            if (stock.StockBrandId != null)
                                row["BrandId"] = stock.StockBrandId;
                            pack = pack.Load(Convert.ToInt32(stock.PackageId));
                            if (pack != null)
                            {
                                row["PackageId"] = pack.PackageId;
                                row["StockPackageType"] = pack.StockPackageType;
                            }
                            enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                            stockInventory = null;
                            stock = null;
                            pack = null;
                            row = null;
                        }
                    }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            progressBarControl1.Visible = false;
            enterpriseDataset.StockTransactionDetail.AcceptChanges();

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


        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enterpriseDataset.StockTransactionDetail.Rows.Clear();
            enterpriseDataset.StockTransactionDetail.AcceptChanges();
        }


        private void reloadStockItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadInventoryList();
        }

        private void removeEmptyItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveEmptyStocks();
        }

        private void repositoryItemLookUpEdit1_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);
        }

        private void repositoryItemLookUpEditPackageType_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);
        }

        private void repositoryItemLookUpEditInvLookUp_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);
        }

        private void repositoryItemSearchLookUpEditInv_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
        }
    }
}
