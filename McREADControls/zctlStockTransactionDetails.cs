using DevExpress.Data;
using DevExpress.Data.Filtering ;
using DevExpress.Utils.Menu;
using DevExpress.Web.Internal.XmlProcessor;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraSplashScreen;
//using xdb= Enterprise.DB;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
//using DocumentFormat.OpenXml.Wordprocessing;
using Color = System.Drawing.Color;
using MouseEventArgs = System.Windows.Forms.MouseEventArgs;
using xcl=Microsoft.Office.Interop.Excel;

namespace Enterprise.Controls
{
    public partial class zctlStockTransactionDetails : DevExpress.XtraEditors.XtraUserControl
    {
        private ICollection _StockReceiptDetailList;
        private ICollection _StockBeginningBalanceDetailList;
        private bool _IsEditMode;
        private stockItem _StockItem;
        private StockInventory _StockInventory;
        private StockConversionInDetail _StockConversionInDetail;
        StockReceiptDetail stockReceiptDetail;
        SalesReturnDetail salesReturnDetail;


        //StockConversionInDetail stockConversionInDetail;
        private List<int> deletedRows = null;
        private Package package;

        public string SourceXPOobjectName
        {
            get; set;
        }

        public string formName
        {
            get;
            set;
        }
        public bool IsBundleMode
        {
            get;
            set;
        }

        public bool IsNewEntry
        {
            get;
            set;
        }

        public string XMLFileName
        {
            get;
            set;
        }

        public bool IsFreightUpdateOnly
        {
            get;
            set;
        }
        //    StockMovementLedger stockMovementLedger;
        //   StockInventory stockInventory;
        //     StockIssuance stockIssuance;
        //    StockIssuanceDetail stockIssuanceDetail;
        Stock stock;
        //   VoucherDetail voucherDetail;
        public bool IsStockConversion
        { get; set; }
        public bool IsIgnoreCosting
        { get; set; }
        public decimal TotalQty
        { get; set; }

        public decimal TotalCost
        { get; set; }

        public decimal TotalPrice
        { get; set; }

        public decimal TotalComposition
        { get; set; }


        public decimal TotalFreightIn
        {
            get
            { return Convert.ToDecimal(colFreightIn.SummaryItem.SummaryValue); }

            set
            { }
        }



        public decimal TotalFreightOut
        { get; set; }



        public int WarehouseID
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
                // this.gridView1.OptionsBehavior.Editable = _IsEditMode;
            }
        }

        public bool HasSerializedItems
        {
            get;
            set;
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

        public GridGroupSummaryItemCollection GroupSummaryItems
        {
            get
            { return this.gridView1.GroupSummary; }

        }

        public List<int> OldPurchaseOrdersList
        {
            get;
            set;
        }

        public List<int> OldSalesHeaderList
        {
            get;
            set;
        }

        public DateTime TransactionDate
        {
            get;
            set;
        }


        public bool IsDoNotAskForSerialNumber
        {
            get;
            set;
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

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnWarehouseSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnWarehouseSelectedEventHandler OnWarehouseSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnWarehouseSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnWarehouseSelectedEvent != null)
                OnWarehouseSelectedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnItemIsTrackedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnItemIsTrackedEventHandler OnItemIsTrackedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnItemIsTrackedEvent()
        {
            // Raise the event by using the () operator.
            if (OnItemIsTrackedEvent != null)
                OnItemIsTrackedEvent(this, new EventArgs());
        }


        public StockInventory stockInventory
        {
            get { return _StockInventory; }
            set
            {
                _StockInventory = value;
            }
        }


        public StockConversionInDetail stockConversionInDetail
        {
            get { return _StockConversionInDetail; }
            set
            {
                _StockConversionInDetail = value;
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
        private int _TransactionIdEdit;
        public int TransactionIdEdit
        {
            get { return _TransactionIdEdit; }
            set
            {
                _TransactionIdEdit = value;
            }
        }

        public double IssueTotalCost //total cost for stock conversion in issuedetail
        {
            get;
            set;
        }
        public stockItem StockItem
        {
            get { return _StockItem; }
            set
            {
                _StockItem = value;
            }
        }

        public bool IsMarkCancelledOnly
        {
            get;
            set;
        }

        public bool IsGetSerials
        {
            get;
            set;
        }

        public zctlStockTransactionDetails()
        {
            InitializeComponent();
            //IsBundleMode = false;
            // RestoreLayout(this.Name);
            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            if (!this.IsInDesignMode())
            {
                this.colIsTaxIncluded.OptionsColumn.AllowEdit = true;
                this.colUnitCostIsTaxIncluded.OptionsColumn.AllowEdit = true;
                this.colStoreAsPacked.OptionsColumn.AllowEdit = true;
                this.colIsIncludeFreight.OptionsColumn.AllowEdit = true;
                this.WarehouseID = Globals.DefaultBranch.WarehouseId;
            }
        }

        public void Init()
        {
            // InitializeComponent();
            enterpriseDataset.StockTransactionDetail.Clear();
            this.enterpriseDataset.StockTransactionDetail.Columns["OrderNumber"].AutoIncrementStep = -1;
            this.enterpriseDataset.StockTransactionDetail.Columns["OrderNumber"].AutoIncrementSeed = -1;
            this.enterpriseDataset.StockTransactionDetail.Columns["OrderNumber"].AutoIncrementStep = 1;
            this.enterpriseDataset.StockTransactionDetail.Columns["OrderNumber"].AutoIncrementSeed = 1;
            OldPurchaseOrdersList = new List<int>();


            enterpriseDataset.StockTransactionDetail.AcceptChanges();

        }

        public void SaveToReceiving(StockReceipt stockReceipt, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            List<DataRowView> childItems = new List<DataRowView>();

            this.gridView1.SelectAll();
            int[] selectedMainRows = this.gridView1.GetSelectedRows();

            for (int i = 0; i < selectedMainRows.Length; i++)
            {
                McGridView dView = null;
                if (this.gridView1.IsDataRow(selectedMainRows[i]))
                {
                    DataRowView drStock = this.gridView1.GetRow(selectedMainRows[i]) as DataRowView;


                    if (drStock.Row.RowState != DataRowState.Deleted)
                    {
                        if (!this.gridView1.IsMasterRowEmpty(selectedMainRows[i]))
                        {
                            DataRow row = this.gridView1.GetDataRow(selectedMainRows[i]);
  
                            this.gridView1.SetMasterRowExpanded(selectedMainRows[i], true);
                           
                            int rowHandle = this.gridView1.FindRowHandleByRowObject(drStock);
                            int dsRowIndex = this.gridView1.GetDataSourceRowIndex(rowHandle);
                            // int? expandedRowIndex1 = expandedRows.Find(rowIndex => rowIndex == 3);
                            int? expandedRowIndex = expandedRows.Find(rowIndex => rowIndex == dsRowIndex);
                            if (expandedRowIndex != null)
                            {
                                dView = this.gridView1.GetDetailView(rowHandle, this.gridView1.GetVisibleDetailRelationIndex(rowHandle)) as McGridView;
                                if (dView != null)
                                {
                                    dView.SelectAll();
                                    if (dView.SelectedRowsCount > 0)
                                    {
                                        int[] selectedRows = dView.GetSelectedRows();
                                        decimal quantity = 0;
                                        for (int j = 0; j < selectedRows.Length; j++)
                                        {
                                            DataRowView drv = dView.GetRow(selectedRows[j]) as DataRowView;
                                            quantity += Convert.ToDecimal(drv["Quantity"]);
                                            drv["StockReceiptDetailId"] = SaveDetailToReceiving(drStock: drv, stockReceipt: stockReceipt, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, hasParentStock: true, session: session, IsEdit: IsEdit);
                                        }

                                        var count = FormulationDetail.GetItemCountByFormulationId(Convert.ToInt32(drStock["FormulationId"]));
                                        //Update PO
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)drStock["PurchaseOrderStockId"], session: session);
                                        if (poStock != null)
                                        {
                                            if (poStock.QuantityServed == null)
                                                poStock.QuantityServed = (quantity / count);
                                            else
                                            {
                                                if (IsNewEntry)
                                                    poStock.QuantityServed += ((quantity / count));
                                                else
                                                    poStock.QuantityServed += ((quantity / count) - poStock.QuantityServed);
                                            }
                                            poStock.Save();
                                            poStock.Reload();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                drStock["StockReceiptDetailId"] = SaveDetailToReceiving(drStock: drStock, stockReceipt: stockReceipt, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session, IsEdit: IsEdit);
                                if (Convert.IsDBNull(drStock["StockReceiptId"]))
                                {
                                    drStock["StockReceiptId"] = stockReceipt.StockReceiptId;
                                }
                            }
                        }
                        else
                        {
                            if (!Convert.IsDBNull(drStock["FormulationId"]))
                                if (Convert.ToInt32(drStock["FormulationId"]) > 0)
                                    childItems.Add(drStock);

                            int rcptDetailId = SaveDetailToReceiving(drStock: drStock, stockReceipt: stockReceipt, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session, IsEdit: IsEdit);
                            if (rcptDetailId > 0)
                                drStock["StockReceiptDetailId"] = rcptDetailId;
                            if (Convert.IsDBNull(drStock["StockReceiptId"]))
                            {
                                drStock["StockReceiptId"] = stockReceipt.StockReceiptId;
                            }                       

                    }
                }
                }
            }

            if (childItems.Count > 0)
            {
                // var result =childItems.Where(xx=>xx.)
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
                            case "StockReceiptDetail":
                                {
                                    StockReceiptDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                    {
                                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId, session: session);
                                        if (stockInventory != null)
                                        {
                                            var origRcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(fd.StockReceiptDetailId, session: session);
                                            stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId, session: session), StockReceipt.GetByStockReceiptId(Convert.ToInt32(fd.StockReceiptId)), null, transactionId);

                                        }
                                        if (fd.PurchaseOrderStockId != null)
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)fd.PurchaseOrderStockId, session: session);
                                            if (poStock != null)
                                            {
                                                if (poStock.QuantityServed > 0)
                                                {
                                                    poStock.QuantityServed -= fd.QuantityIn;
                                                    poStock.Save();
                                                    poStock.Reload();
                                                }
                                            }
                                        }
                                        fd.Delete();

                                    }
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
                                    //PurchaseOrderDetailForStock fd = new PurchaseOrderDetailForStock(session); ;
                                    //if (!Convert.IsDBNull(item))
                                    //    fd = fd.Load(Convert.ToInt32(item));
                                    //if (fd != null)
                                    //    fd.Delete();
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

    
            
            progressBarControl1.Visible = false;


        }


        public void SaveToReceiving(SalesReturn salesReturn, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit = false)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            List<DataRowView> childItems = new List<DataRowView>();

            this.gridView1.SelectAll();
            int[] selectedMainRows = this.gridView1.GetSelectedRows();

            for (int i = 0; i < selectedMainRows.Length; i++)
            {
                McGridView dView = null;
                if (this.gridView1.IsDataRow(selectedMainRows[i]))
                {
                    DataRowView drStock = this.gridView1.GetRow(selectedMainRows[i]) as DataRowView;


                    if (drStock.Row.RowState != DataRowState.Deleted)
                    {
                        if (!this.gridView1.IsMasterRowEmpty(selectedMainRows[i]))
                        {
                            DataRow row = this.gridView1.GetDataRow(selectedMainRows[i]);

                            this.gridView1.SetMasterRowExpanded(selectedMainRows[i], true);

                            int rowHandle = this.gridView1.FindRowHandleByRowObject(drStock);
                            int dsRowIndex = this.gridView1.GetDataSourceRowIndex(rowHandle);
                            // int? expandedRowIndex1 = expandedRows.Find(rowIndex => rowIndex == 3);
                            int? expandedRowIndex = expandedRows.Find(rowIndex => rowIndex == dsRowIndex);
                            if (expandedRowIndex != null)
                            {
                                dView = this.gridView1.GetDetailView(rowHandle, this.gridView1.GetVisibleDetailRelationIndex(rowHandle)) as McGridView;
                                if (dView != null)
                                {
                                    dView.SelectAll();
                                    if (dView.SelectedRowsCount > 0)
                                    {
                                        int[] selectedRows = dView.GetSelectedRows();
                                        decimal quantity = 0;
                                        for (int j = 0; j < selectedRows.Length; j++)
                                        {
                                            DataRowView drv = dView.GetRow(selectedRows[j]) as DataRowView;
                                            quantity += Convert.ToDecimal(drv["Quantity"]);
                                            drv["SalesReturnDetailId"] = SaveDetailToSalesReturns(drStock: drv, salesReturn: salesReturn, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, hasParentStock: true, session: session, IsEdit: IsEdit);
                                        }

                                        var count = FormulationDetail.GetItemCountByFormulationId(Convert.ToInt32(drStock["FormulationId"]));
                                        //Update PO
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)drStock["PurchaseOrderStockId"], session: session);
                                        if (poStock != null)
                                        {
                                            if (poStock.QuantityServed == null)
                                                poStock.QuantityServed = (quantity / count);
                                            else
                                            {
                                                if (IsNewEntry)
                                                    poStock.QuantityServed += ((quantity / count));
                                                else
                                                    poStock.QuantityServed += ((quantity / count) - poStock.QuantityServed);
                                            }
                                            poStock.Save();
                                            poStock.Reload();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                drStock["SalesReturnDetailId"] = SaveDetailToSalesReturns(drStock: drStock, salesReturn: salesReturn, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session, IsEdit: IsEdit);
                            }
                        }
                        else
                        {
                            if (!Convert.IsDBNull(drStock["FormulationId"]))
                                if (Convert.ToInt32(drStock["FormulationId"]) > 0)
                                    childItems.Add(drStock);

                            int rcptDetailId = SaveDetailToSalesReturns(drStock: drStock, salesReturn: salesReturn, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session, IsEdit: IsEdit);
                            if (rcptDetailId > 0)
                                drStock["SalesReturnDetailId"] = rcptDetailId;
                        }
                    }
                }
            }

            if (childItems.Count > 0)
            {
                // var result =childItems.Where(xx=>xx.)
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
                            case "SalesReturnDetail":
                                {
                                    SalesReturnDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = SalesReturnDetail.GetBySalesReturnDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                    {
                                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId, session: session);
                                        if (stockInventory != null)
                                        {
                                            var origRcptDtl = SalesReturnDetail.GetBySalesReturnDetailId(fd.SalesReturnDetailId, session: session);
                                            stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId, session: session), SalesReturn.GetBySalesReturnId(Convert.ToInt32(fd.SalesReturnId)), null, transactionId);

                                        }
                                        if (fd.PurchaseOrderStockId != null)
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)fd.PurchaseOrderStockId, session: session);
                                            if (poStock != null)
                                            {
                                                if (poStock.QuantityServed > 0)
                                                {
                                                    poStock.QuantityServed -= fd.QuantityIn;
                                                    poStock.Save();
                                                    poStock.Reload();
                                                }
                                            }
                                        }
                                        fd.Delete();

                                    }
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



            progressBarControl1.Visible = false;


        }



        private int SaveDetailToReceiving(DataRowView drStock, StockReceipt stockReceipt, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, bool hasParentStock = false, Session session = null, bool IsEdit =false)
        {

            StockCategory stockCategory;
            StockInventory stockInventory;
            int? PurchaseOrderId = null;
            int StockReceiptDetailId = 0;

            string serialNumbers = "";
            stockItem originalStockReceiptDetailEntry = null;
            StockReceiptDetail differenceStockReceiptDetailEntry = new StockReceiptDetail(session);
            // decimal nOrigUnitCost = 0;
            //decimal nOrigUnitPrice = 0;
            // decimal nOrigTotalCost = 0;
            decimal nOrigQuantityIn = 0;
            // int nOrigStockId = 0;
            int? nOrigInventoryId = null;
            // int? nOrigPackageId = null;
            //  int? nOrigMovementId = null;

            stockInventory = null;

            var invId = drStock["InventoryId"];

            if (Convert.ToBoolean(drStock["IsModified"]))
            {
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                {
                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                }

                if (Convert.IsDBNull(drStock["PackedQty"]))
                    drStock["PackedQty"] = 0;
                if (Convert.IsDBNull(drStock["Quantity"]))
                    drStock["Quantity"] = 0;

                if ((decimal)drStock["Quantity"] > 0 || (decimal)drStock["PackedQty"] > 0)
                {
                    //Get stock definition details 
                    //stock = new Stock();
                    if (stockInventory != null)
                        stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId), session: session);
                    else
                        stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);

                    if (stock.IsItemTracked)
                    {
                        if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                            serialNumbers = drStock["SerialNumbers"].ToString();
                    }


                    if (IsPrimaryKeyInserted)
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
                                stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                if (stockReceiptDetail != null)
                                    if (stockReceiptDetail.IsCancelled)
                                        stockReceiptDetail = null;
                                if (stockReceiptDetail != null)
                                {
                                    originalStockReceiptDetailEntry = new stockItem();
                                    originalStockReceiptDetailEntry.UnitCost = stockReceiptDetail.UnitCost;
                                    originalStockReceiptDetailEntry.TotalCost = stockReceiptDetail.TotalCost;
                                    originalStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                                    originalStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                                    originalStockReceiptDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.PackedUnitCostTaxExcluded);
                                    originalStockReceiptDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.PackedTotalCostTaxIncluded);
                                    originalStockReceiptDetailEntry.FreightCharge = stockReceiptDetail.FreightCharge;
                                    originalStockReceiptDetailEntry.FreightOutCharge = stockReceiptDetail.FreightOutCharge;
                                    originalStockReceiptDetailEntry.Quantity = stockReceiptDetail.QuantityIn;                                       //  nOrigStockId = (int)originalStockReceiptDetailEntry.StockId;

                                    originalStockReceiptDetailEntry.PackageId = stockReceiptDetail.PackageId;
                                    originalStockReceiptDetailEntry.StockMovementId = stockReceiptDetail.StockMovementId;
                                    originalStockReceiptDetailEntry.InventoryId = stockReceiptDetail.InventoryId;
                                    originalStockReceiptDetailEntry.StockId = (int)stockReceiptDetail.StockId;
                                    originalStockReceiptDetailEntry.CostCenterId = stockReceiptDetail.CostCenterId;

                                    if (stockReceiptDetail.PurchaseOrderStockId != null)
                                        originalStockReceiptDetailEntry.PurchaseOrderStockId = stockReceiptDetail.PurchaseOrderStockId;
                                }
                            }
                        }

                    if (stockReceiptDetail == null)
                        stockReceiptDetail = new Types.GeneratedTypes.XPO.StockReceiptDetail(session);

                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                    {
                        stockReceiptDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                        stockReceiptDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    }

                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        stockReceiptDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    }

                    if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    {
                        stockReceiptDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                    }

                    if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                    {
                        stockReceiptDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    }

                    if (!Convert.IsDBNull(drStock["Remarks"]))
                    {
                        stockReceiptDetail.Remarks = Convert.ToString(drStock["Remarks"]);
                    }


                    if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                    {
                        stockReceiptDetail.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                        PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["PurchaseRequestDetailId"]));
                        if (prDetail != null)
                        {
                            prDetail.QuantityServed += Convert.ToDecimal(drStock["Quantity"]);
                            prDetail.Save();
                            prDetail.Reload();
                        }

                    }

                    if (!Convert.IsDBNull(drStock["PurchaseRequestBranchId"]))
                    {
                        stockReceiptDetail.PurchaseRequestBranchId = Convert.ToInt32(drStock["PurchaseRequestBranchId"]);
                    }
                        //stockBegBal = new StockReceiptDetail();
                        //  if (stockInventory == null)
                        //     stockInventory = new StockInventory();

                        XPCollection stockInventoryList = null;

                    stockReceiptDetail.StockReceiptId = stockReceipt.StockReceiptId;
                    stockReceiptDetail.ReceiptDate = Convert.ToDateTime(stockReceipt.TransactionDate);
                    stockReceiptDetail.StockId = Convert.ToInt32(drStock["StockId"]);

                    // stockReceiptDetail.PackageId =
                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                        stockReceiptDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    if (Convert.ToBoolean(drStock["StoreAsPacked"]))
                    {
                        stockReceiptDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        stockReceiptDetail.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                        if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        {
                            if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                                stockReceiptDetail.UnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                            stockReceiptDetail.TotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                            if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                stockReceiptDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxExcluded"]))
                                stockReceiptDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["PackedUnitCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxIncluded"]))
                                stockReceiptDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["PackedUnitCostTaxIncluded"]);
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxIncluded"]))
                                stockReceiptDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["PackedTotalCostTaxIncluded"]);
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxExcluded"]))
                                stockReceiptDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["PackedTotalCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                stockReceiptDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        else
                        {
                            stockReceiptDetail.UnitCost = 0;
                            stockReceiptDetail.TotalCost = 0;
                            stockReceiptDetail.UnitCostTax = 0;// Convert.ToDecimal(drStock["UnitCostTax"]);
                            stockReceiptDetail.UnitCostTaxExcluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                            stockReceiptDetail.UnitCostTaxIncluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                            stockReceiptDetail.TotalCostTaxIncluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                            stockReceiptDetail.TotalCostTaxExcluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                                                        //if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                            stockReceiptDetail.VATAmount = 0;// Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        stockReceiptDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    }
                    else
                    {
                        stockReceiptDetail.PackageId = stock.PackageId;
                        if (!Convert.IsDBNull(drStock["Quantity"]))
                            stockReceiptDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                        if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        {
                            stockReceiptDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                            stockReceiptDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                            if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                stockReceiptDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                            stockReceiptDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                            stockReceiptDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                            stockReceiptDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                            stockReceiptDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                stockReceiptDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        else
                        {
                            stockReceiptDetail.UnitCost = 0;
                            stockReceiptDetail.TotalCost = 0;
                        }

                        stockReceiptDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    }

                    stockReceiptDetail.IsUnitCostTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);

                    if (stockReceiptDetail.QuantityIn > 0)
                    {
                        bool IsIncludeFreight = false;
                        if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                        {
                            IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
                            if (!Convert.IsDBNull(drStock["FreightIn"]))
                                stockReceiptDetail.FreightCharge = Convert.ToDecimal(drStock["FreightIn"]);
                        }

                        if (!Convert.IsDBNull(drStock["FreightOut"]))
                            stockReceiptDetail.FreightOutCharge = Convert.ToDecimal(drStock["FreightOut"]);

                        if (!Convert.IsDBNull(drStock["Discount"]))
                            stockReceiptDetail.Discount = Convert.ToDecimal(drStock["Discount"]);

                        if (hasParentStock)
                        {
                            stockReceiptDetail.FormulationId = Convert.ToInt32(drStock["FormulationId"]);
                        }

                        if (!Convert.IsDBNull(drStock["VoucherId"]))
                            stockReceiptDetail.PrepaymentVoucherId = Convert.ToInt32(drStock["VoucherId"]);

                        if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                        {
                            if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                            {
                                stockReceiptDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                            }
                        }

                        if (!Convert.IsDBNull(drStock["CostCenterId"]))
                            stockReceiptDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);


                        stockReceiptDetail.Save();
                        stockReceiptDetail.Reload();

                        if (originalStockReceiptDetailEntry != null)
                        {
                            differenceStockReceiptDetailEntry = new StockReceiptDetail(session);
                            differenceStockReceiptDetailEntry.StockId = stockReceiptDetail.StockId;
                            differenceStockReceiptDetailEntry.InventoryId = stockReceiptDetail.InventoryId;
                            //if (originalStockReceiptDetailEntry.InventoryId == stockReceiptDetail.InventoryId)
                            // {
                            if (originalStockReceiptDetailEntry.StockMovementId != null)
                            {
                                var movement = StockMovementLedger.GetByStockMovementId((int)originalStockReceiptDetailEntry.StockMovementId, session);
                                differenceStockReceiptDetailEntry.QuantityIn = stockReceiptDetail.QuantityIn - movement.QuantityIn;
                            }
                            else
                            {
                                differenceStockReceiptDetailEntry.QuantityIn = stockReceiptDetail.QuantityIn - originalStockReceiptDetailEntry.Quantity;
                            }

                            differenceStockReceiptDetailEntry.UnitCost = stockReceiptDetail.UnitCost;// - nOrigUnitCost;

                            differenceStockReceiptDetailEntry.TotalCost = stockReceiptDetail.TotalCost;// - nOrigTotalCost;
                            differenceStockReceiptDetailEntry.UnitCostTax = Convert.ToDecimal(stockReceiptDetail.UnitCostTax);
                            differenceStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                            differenceStockReceiptDetailEntry.UnitCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                            differenceStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                            differenceStockReceiptDetailEntry.TotalCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxExcluded);
                            differenceStockReceiptDetailEntry.VATAmount = Convert.ToDecimal(stockReceiptDetail.VATAmount);
                            differenceStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                            differenceStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                            differenceStockReceiptDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.PackedUnitCostTaxExcluded);
                            differenceStockReceiptDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.PackedTotalCostTaxIncluded);

                            differenceStockReceiptDetailEntry.PackageId = stockReceiptDetail.PackageId;
                            differenceStockReceiptDetailEntry.FreightCharge = stockReceiptDetail.FreightCharge;
                            differenceStockReceiptDetailEntry.FreightOutCharge = stockReceiptDetail.FreightOutCharge;
                            differenceStockReceiptDetailEntry.Discount = stockReceiptDetail.Discount;
                            differenceStockReceiptDetailEntry.SerialNumbers = stockReceiptDetail.SerialNumbers;
                            differenceStockReceiptDetailEntry.PurchaseOrderStockId = stockReceiptDetail.PurchaseOrderStockId;
                            differenceStockReceiptDetailEntry.ExpiryDate = stockReceiptDetail.ExpiryDate;
                            differenceStockReceiptDetailEntry.CostCenterId = stockReceiptDetail.CostCenterId;


                            // originalStockReceiptDetailEntry.UnitCost = nOrigUnitCost;
                            // originalStockReceiptDetailEntry.TotalCost = nOrigTotalCost;
                            // originalStockReceiptDetailEntry.QuantityIn = nOrigQuantityIn;
                            // originalStockReceiptDetailEntry.StockId = nOrigStockId;
                            // originalStockReceiptDetailEntry.InventoryId = Convert.ToInt32(nOrigInventoryId);
                            // originalStockReceiptDetailEntry.PackageId = nOrigPackageId;
                            //   differenceStockReceiptDetailEntry.TotalPrice = stockReceiptDetail.TotalPrice - originalStockReceiptDetailEntry.TotalPrice;
                            //}

                        }
                    }
                    //  if (!Convert.ToBoolean(stockReceipt.IsConsignment) || !Globals.IsMergeConsignmentsOfTheSameProvider)   // If not consignment
                    if (stockInventory == null)
                    {
                        string criteria = "StockId=" + stockReceiptDetail.StockId.ToString();
                        //stockInventory.WhereClause.StockId =Convert.ToInt32(stockReceiptDetail.StockId);
                        if (!Convert.IsDBNull((drStock["PackageId"])))
                        {
                            if (stockReceiptDetail.PackageId != null)
                                criteria += " AND PackageId=" + stockReceiptDetail.PackageId.ToString();
                        }
                        else
                            criteria += " AND PackageId IS NULL ";

                        if (!Convert.IsDBNull((drStock["TagName"])))
                        {
                            criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                        }
                        else
                            criteria += " AND Tag IS NULL ";

                        criteria += " AND  WarehouseId=" + WarehouseID;

                        // stockInventory.WhereClause.MyTop = "TOP 100";
                        stockInventoryList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

                        //// stockInventory.WhereClause.MyTop = "TOP 100";
                        //stockInventoryList = stockInventory.Find();
                        if (stockInventoryList.Count > 0)
                        {
                            foreach (StockInventory item in stockInventoryList)
                            {
                                if (item.WarehouseId != Convert.ToInt32(WarehouseID))
                                {
                                    //item.Delete();
                                }
                                else
                                {
                                    stockInventory = item as StockInventory;
                                    if (stockReceiptDetail.InventoryId == null || stockReceiptDetail.InventoryId == 0)
                                        stockReceiptDetail.InventoryId = stockInventory.StockInventoryId;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            stockInventory = new StockInventory(session);
                            stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                        }
                    }

                    if (stockReceipt.IsConsignment)
                        if (!Convert.IsDBNull(stockReceipt.ProviderId))
                            stockInventory.ProviderId = stockReceipt.ProviderId;

                    if (Globals.IsEnableInventory && !IsDoNotUpdateInventory)
                    {
                        ///if previous entry
                        if (originalStockReceiptDetailEntry != null)
                        {
                            ///if same item
                            if (stockInventory.StockInventoryId == originalStockReceiptDetailEntry.InventoryId)
                            {
                                differenceStockReceiptDetailEntry.StockMovementId = originalStockReceiptDetailEntry.StockMovementId;
                                stockInventory.Reload();
                                var ret = stockInventory.Change(differenceStockReceiptDetailEntry, stock, stockReceipt, stockReceiptDetail);
                                if (ret == null)
                                {
                                    stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                }


                            }

                            else
                            {
                                ///if item is swapped
                                // originalStockReceiptDetailEntry.StockMovementId = null;
                                if (originalStockReceiptDetailEntry.InventoryId != null)
                                {
                                    stockInventory = StockInventory.GetByInventoryId((int)originalStockReceiptDetailEntry.InventoryId, session: session);
                                    if (stockInventory == null)
                                        stockInventory = new StockInventory(session);

                                    var origRcptDtl = new StockReceiptDetail(session); //.GetByStockReceiptDetailId(stockReceiptDetail.StockReceiptDetailId);
                                    origRcptDtl.UnitCost = originalStockReceiptDetailEntry.UnitCost;
                                    origRcptDtl.TotalCost = originalStockReceiptDetailEntry.TotalCost;
                                    origRcptDtl.UnitCostTax = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTax);
                                    origRcptDtl.UnitCostTaxExcluded = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTaxExcluded);
                                    origRcptDtl.UnitCostTaxIncluded = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxIncluded = Convert.ToDecimal(originalStockReceiptDetailEntry.TotalCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxExcluded = Convert.ToDecimal(originalStockReceiptDetailEntry.TotalCostTaxExcluded);
                                    origRcptDtl.VATAmount = Convert.ToDecimal(originalStockReceiptDetailEntry.VATAmount);


                                    origRcptDtl.QuantityIn = originalStockReceiptDetailEntry.Quantity;                                       //  nOrigStockId = (int)origRcptDtl.StockId;

                                    origRcptDtl.PackageId = originalStockReceiptDetailEntry.PackageId;
                                    origRcptDtl.StockMovementId = originalStockReceiptDetailEntry.StockMovementId;
                                    origRcptDtl.InventoryId = originalStockReceiptDetailEntry.InventoryId;
                                    origRcptDtl.StockId = (int)originalStockReceiptDetailEntry.StockId;
                                    origRcptDtl.ExpiryDate = originalStockReceiptDetailEntry.ExpiryDate;
                                    origRcptDtl.CostCenterId = originalStockReceiptDetailEntry.CostCenterId;

                                    stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)origRcptDtl.StockId, session: session), stockReceipt, null, transactionId);
                                    stockInventory = null;
                                    stockInventory = StockInventory.GetByInventoryId((int)stockReceiptDetail.InventoryId, session: session);
                                    // stockReceiptDetail.InventoryId = stockInventory.ReverseEntry(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                    stockReceiptDetail.StockMovementId = null;
                                    if (stockInventory != null)
                                        stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, Stock.GetByStockId((int)stockReceiptDetail.StockId), stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                                }
                            }

                            if (originalStockReceiptDetailEntry.PurchaseOrderStockId != null)
                            {
                                var isPOChanged = this.enterpriseDataset.StockTransactionDetail.Columns["IsPOChanged"];
                                if (isPOChanged != null)
                                {
                                    if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                    {
                                        if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalStockReceiptDetailEntry.PurchaseOrderStockId, session: session);
                                            if (originalStockReceiptDetailEntry.PurchaseOrderStockId != differenceStockReceiptDetailEntry.PurchaseOrderStockId)
                                            {

                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceStockReceiptDetailEntry.StockId)
                                                    {
                                                        if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                        {
                                                            poStock.QuantityServed -= originalStockReceiptDetailEntry.Quantity;
                                                            if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                            else
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                            poStock.Save();
                                                            poStock.Reload();
                                                        }
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }

                                                //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceStockReceiptDetailEntry.PurchaseOrderStockId, session: session);
                                                //if (poStock2 != null)
                                                //{
                                                //    if (poStock2.StockId == differenceStockReceiptDetailEntry.StockId)
                                                //    {
                                                //        poStock2.QuantityServed += originalStockReceiptDetailEntry.Quantity;
                                                //        poStock2.Save();
                                                //        if (PurchaseOrderId == null)
                                                //            PurchaseOrderId = poStock.PurchaseOrderId;
                                                //    }
                                                //}

                                            }
                                            else
                                            {
                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceStockReceiptDetailEntry.StockId)
                                                    {
                                                        poStock.QuantityServed += differenceStockReceiptDetailEntry.QuantityIn;
                                                        poStock.Save();
                                                        poStock.Reload();
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalStockReceiptDetailEntry.PurchaseOrderStockId, session: session);
                                        if (originalStockReceiptDetailEntry.PurchaseOrderStockId != differenceStockReceiptDetailEntry.PurchaseOrderStockId)
                                        {
                                            if (poStock != null)
                                            {
                                                if (poStock.StockId == differenceStockReceiptDetailEntry.StockId)
                                                {
                                                    if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                    {
                                                        poStock.QuantityServed -= originalStockReceiptDetailEntry.Quantity;
                                                        if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                        else
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                        poStock.Save();
                                                        poStock.Reload();
                                                    }
                                                    if (PurchaseOrderId == null)
                                                        PurchaseOrderId = poStock.PurchaseOrderId;
                                                }
                                            }

                                            //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceStockReceiptDetailEntry.PurchaseOrderStockId, session: session);
                                            //if (poStock2 != null)
                                            //{
                                            //    if (poStock2.StockId == differenceStockReceiptDetailEntry.StockId)
                                            //    {
                                            //        poStock2.QuantityServed += originalStockReceiptDetailEntry.Quantity;
                                            //        poStock2.Save();
                                            //        if (PurchaseOrderId == null)
                                            //            PurchaseOrderId = poStock.PurchaseOrderId;
                                            //    }
                                            //}

                                        }
                                        else
                                        {
                                            if (poStock != null)
                                            {
                                                //if (poStock.StockId == differenceStockReceiptDetailEntry.StockId)
                                                //{
                                                poStock.QuantityServed += differenceStockReceiptDetailEntry.QuantityIn;
                                                if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                else
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                poStock.Save();
                                                poStock.Reload();
                                                if (PurchaseOrderId == null)
                                                    PurchaseOrderId = poStock.PurchaseOrderId;
                                                // }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        else
                        {
                            if (stockInventory != null)
                            {
                                stockInventory.Reload();
                                int invStockId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                if (stockReceiptDetail.InventoryId == 0 && (int)invStockId > 0)
                                    stockReceiptDetail.InventoryId = Convert.ToInt32(invStockId);
                            }
                        }
                    }

                    if (stock.IsItemTracked)
                        stockReceiptDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                    if (Convert.IsDBNull(drStock["APDocumentIds"]))
                        stockReceiptDetail.APDocumentIds = Convert.ToString(drStock["APDocumentIds"]);
                    if (Convert.IsDBNull(drStock["PrepaymentDocumentIds"]))
                        stockReceiptDetail.PrepaymentDocumentIds = Convert.ToString(drStock["PrepaymentDocumentIds"]);
                    if (Convert.IsDBNull(drStock["LiquidationDocumentIds"]))
                        stockReceiptDetail.PrepaymentDocumentIds = Convert.ToString(drStock["LiquidationDocumentIds"]);

                    stockReceiptDetail.Save();
                    stockReceiptDetail.Reload();

                    StockReceiptDetailId = stockReceiptDetail.StockReceiptDetailId;
                    if (stockReceiptDetail.PurchaseOrderStockId != null)
                    {
                        PurchaseOrderDetailForStock poStockItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId, session: session);
                        if (poStockItem != null)
                        {
                            Stock poStock = Stock.GetByStockId(poStockItem.StockId, session);
                            if (!poStock.IsDerivedStock)
                            {
                                if (poStockItem.QuantityServed == null)
                                    poStockItem.QuantityServed = Convert.ToDecimal(stockReceiptDetail.QuantityIn);

                                else
                                {
                                    if (IsNewEntry)
                                        poStockItem.QuantityServed += (Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                                    else
                                    {
                                        var isPOChanged = drStock["IsPOChanged"];
                                        if (isPOChanged != null)
                                        {
                                            if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                                if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                                    poStockItem.QuantityServed += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                                                else
                                                    poStockItem.QuantityServed += (Convert.ToDecimal(stockReceiptDetail.QuantityIn) - poStockItem.QuantityServed);

                                        }
                                        else
                                            poStockItem.QuantityServed += (Convert.ToDecimal(stockReceiptDetail.QuantityIn) - poStockItem.QuantityServed);
                                    }


                                }
                                if (poStockItem.Quantity == poStockItem.QuantityServed || poStockItem.PackedQty == poStockItem.PackedQtyServed)
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                                else
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                poStockItem.Save();
                                poStockItem.Reload();
                            }
                            if (PurchaseOrderId == null)
                                PurchaseOrderId = poStockItem.PurchaseOrderId;
                        }
                    }

                    if (stock.IsItemTracked && !IsBypassUpdateOfItemTrackingItems)
                        Enterprise.Controls.Globals.SaveToItemTracking(stock, stockInventory, serialNumbers, stockReceipt, stockReceiptDetail, session: session, IsEdit: IsEdit);

                    if (!stock.IsActive)
                    {
                        stock.IsActive = true;
                        stock.Save();
                        stock.Reload();
                    }
                    if (stock.StockCategoryId != null)
                    {
                        stockCategory = new StockCategory(session);
                        stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));
                        if (stockCategory != null)
                            if (!stockCategory.IsActive)
                            {
                                stockCategory.IsActive = true;
                                stockCategory.Save();
                                stockCategory.Reload();
                            }
                        stockCategory = null;
                    }

                    stockInventory = null;
                    stock = null;

                    stockReceiptDetail = null;
                }
            }
            else //Save only the transaction date if no data modificaation
            {
                if (!Convert.IsDBNull(drStock["Primary_Key"]))
                {
                    var rcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                    if (rcptDtl != null)
                    {
                        if (rcptDtl.ReceiptDate != stockReceipt.TransactionDate)
                        {
                            rcptDtl.ReceiptDate = stockReceipt.TransactionDate;

                            rcptDtl.Save();
                            rcptDtl.Reload();
                            StockReceiptDetailId = rcptDtl.StockReceiptDetailId;
                            if (rcptDtl.StockMovementId != null)
                            {
                                var movementDtl = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(rcptDtl.StockMovementId), session: session);
                                movementDtl.TransactionDate = stockReceipt.TransactionDate;
                                movementDtl.Save();
                                movementDtl.Reload();
                            }
                        }
                    }
                }
            }

            progressBarControl1.PerformStep();
            progressBarControl1.Update();

            originalStockReceiptDetailEntry = null;
            differenceStockReceiptDetailEntry = null;

            return StockReceiptDetailId;
        }


        private int SaveDetailToSalesReturns(DataRowView drStock, SalesReturn salesReturn, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, bool hasParentStock = false, Session session = null, bool IsEdit = false)
        {
            StockCategory stockCategory;
            StockInventory stockInventory;
            int? PurchaseOrderId = null;
            int SalesReturnDetailId = 0;

            string serialNumbers = "";
            stockItem originalSalesReturnDetailEntry = null;
            SalesReturnDetail differenceSalesReturnDetailEntry = new SalesReturnDetail(session);
            // decimal nOrigUnitCost = 0;
            //decimal nOrigUnitPrice = 0;
            // decimal nOrigTotalCost = 0;
            decimal nOrigQuantityIn = 0;
            // int nOrigStockId = 0;
            int? nOrigInventoryId = null;
            // int? nOrigPackageId = null;
            //  int? nOrigMovementId = null;

            stockInventory = null;

            var invId = drStock["InventoryId"];

            if (Convert.ToBoolean(drStock["IsModified"]))
            {
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                {
                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                    drStock["StockId"] = stockInventory.StockId;
                }

                if (Convert.IsDBNull(drStock["PackedQty"]))
                    drStock["PackedQty"] = 0;
                if (Convert.IsDBNull(drStock["Quantity"]))
                    drStock["Quantity"] = 0;

                if ((decimal)drStock["Quantity"] > 0 || (decimal)drStock["PackedQty"] > 0)
                {
                    //Get stock definition details 
                    //stock = new Stock();
                    if (stockInventory != null)
                        stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId), session: session);
                    else
                        stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);

                   


                    if (IsPrimaryKeyInserted)
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            if ((int)drStock["Primary_key"] > 0)
                            {

                                //originalSalesReturnDetailEntry = originalSalesReturnDetailEntry.Load(Convert.ToInt32(drStock["Primary_Key"]));
                                //if (originalSalesReturnDetailEntry.StockMovementId != null)
                                //{
                                //    var movement = StockMovementLedger.GetByStockMovementId((int)originalSalesReturnDetailEntry.StockMovementId);
                                //    nOrigInventoryId = (int)movement.StockInventoryId;
                                //    // var nOrigInv = StockInventory.GetByInventoryId();
                                //}

                                salesReturnDetail = SalesReturnDetail.GetBySalesReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                if (salesReturnDetail != null)
                                    if (salesReturnDetail.IsCancelled)
                                        salesReturnDetail = null;
                                if (salesReturnDetail != null)
                                {
                                    originalSalesReturnDetailEntry = new stockItem();
                                    originalSalesReturnDetailEntry.UnitCost = salesReturnDetail.UnitCost;
                                    originalSalesReturnDetailEntry.TotalCost = salesReturnDetail.TotalCost;
                                    originalSalesReturnDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.UnitCostTaxExcluded);
                                    originalSalesReturnDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded);
                                    originalSalesReturnDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.PackedUnitCostTaxExcluded);
                                    originalSalesReturnDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.PackedTotalCostTaxIncluded);
                                    originalSalesReturnDetailEntry.FreightCharge = salesReturnDetail.FreightCharge;
                                    originalSalesReturnDetailEntry.FreightOutCharge = salesReturnDetail.FreightOutCharge;
                                    originalSalesReturnDetailEntry.Quantity = salesReturnDetail.QuantityIn;                                       //  nOrigStockId = (int)originalSalesReturnDetailEntry.StockId;

                                    originalSalesReturnDetailEntry.PackageId = salesReturnDetail.PackageId;
                                    originalSalesReturnDetailEntry.StockMovementId = salesReturnDetail.StockMovementId;
                                    originalSalesReturnDetailEntry.InventoryId = salesReturnDetail.InventoryId;
                                    originalSalesReturnDetailEntry.StockId = (int)stockInventory.StockId;
                                    originalSalesReturnDetailEntry.CostCenterId = salesReturnDetail.CostCenterId;

                                    if (salesReturnDetail.PurchaseOrderStockId != null)
                                        originalSalesReturnDetailEntry.PurchaseOrderStockId = salesReturnDetail.PurchaseOrderStockId;
                                }
                            }
                        }

                    if (salesReturnDetail == null)
                        salesReturnDetail = new Types.GeneratedTypes.XPO.SalesReturnDetail(session);

                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                    {
                        salesReturnDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                        salesReturnDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    }

                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        salesReturnDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    }

                    if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    {
                        salesReturnDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                    }

                    if (!Convert.IsDBNull(drStock["SalesDetailId"]))
                    {
                        salesReturnDetail.SalesDetailId = Convert.ToInt32(drStock["SalesDetailId"]);
                    }

                    //if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                    //{
                    //    salesReturnDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    //}

                    if (!Convert.IsDBNull(drStock["Remarks"]))
                    {
                        salesReturnDetail.Remarks = Convert.ToString(drStock["Remarks"]);
                    }

                    //if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                    //{
                    //    salesReturnDetail.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                    //    PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["PurchaseRequestDetailId"]));
                    //    if (prDetail != null)
                    //    {
                    //        prDetail.QuantityServed += Convert.ToDecimal(drStock["Quantity"]);
                    //        prDetail.Save();
                    //        prDetail.Reload();
                    //    }

                    //}

                    //stockBegBal = new SalesReturnDetail();
                    //  if (stockInventory == null)
                    //     stockInventory = new StockInventory();

                    XPCollection stockInventoryList = null;

                    salesReturnDetail.SalesReturnId = salesReturn.SalesReturnId;
                    salesReturnDetail.ReceiptDate = Convert.ToDateTime(salesReturn.TransactionDate);
                    salesReturnDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    salesReturnDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);

                    salesReturnDetail.IsTaxIncluded= Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    salesReturnDetail.IsUnitCostTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
                    salesReturnDetail.UnitPriceIsTaxIncluded= Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                    salesReturnDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    salesReturnDetail.IsZeroRate= Convert.ToBoolean(drStock["IsZeroRated"]);


                    // salesReturnDetail.PackageId =
                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                        salesReturnDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    if (Convert.ToBoolean(drStock["StoreAsPacked"]))
                    {
                        salesReturnDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                     
                        salesReturnDetail.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                     
                        if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        {
                            if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                                salesReturnDetail.UnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);

                            salesReturnDetail.TotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                          
                            if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                salesReturnDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                          
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxExcluded"]))
                                salesReturnDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["PackedUnitCostTaxExcluded"]);
                           
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxIncluded"]))
                                salesReturnDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["PackedUnitCostTaxIncluded"]);
                           
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxIncluded"]))
                                salesReturnDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["PackedTotalCostTaxIncluded"]);
                            
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxExcluded"]))
                                salesReturnDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["PackedTotalCostTaxExcluded"]);
                           
                            if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                salesReturnDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);

                            if (!Convert.IsDBNull(drStock["UnitPrice"]))
                                salesReturnDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);

                            if (!Convert.IsDBNull(drStock["UnitPriceTaxExcluded"]))
                                salesReturnDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);

                            //if (!Convert.IsDBNull(drStock["TotalPrice"]))
                            //    salesReturnDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);

                            if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                                salesReturnDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                           
                            if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                                salesReturnDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                            if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                                salesReturnDetail.UnitSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                            if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                                salesReturnDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                        }
                        else
                        {
                            salesReturnDetail.UnitCost = 0;
                            salesReturnDetail.TotalCost = 0;
                            salesReturnDetail.UnitCostTax = 0;// Convert.ToDecimal(drStock["UnitCostTax"]);
                            salesReturnDetail.UnitCostTaxExcluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                            salesReturnDetail.UnitCostTaxIncluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                            salesReturnDetail.TotalCostTaxIncluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                            salesReturnDetail.TotalCostTaxExcluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                                                       //if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                            salesReturnDetail.VATAmount = 0;// Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        salesReturnDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    }
                    else
                    {
                        salesReturnDetail.PackageId = stock.PackageId;
                        if (!Convert.IsDBNull(drStock["Quantity"]))
                            salesReturnDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                        //if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        //{
                        salesReturnDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        salesReturnDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                        if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                            salesReturnDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                        salesReturnDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                        salesReturnDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                        salesReturnDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                        salesReturnDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                        if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                            salesReturnDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);

                        if (!Convert.IsDBNull(drStock["UnitPrice"]))
                            salesReturnDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);

                        if (!Convert.IsDBNull(drStock["UnitPriceTaxExcluded"]))
                            salesReturnDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPriceTaxExcluded"]);

                        //if (!Convert.IsDBNull(drStock["TotalPrice"]))
                        //    salesReturnDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);

                        if (!Convert.IsDBNull(drStock["TotalPriceTaxIncluded"]))
                            salesReturnDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["TotalPriceTaxExcluded"]))
                            salesReturnDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);

                        if (!Convert.IsDBNull(drStock["VAT_OutputAmount"]))
                            salesReturnDetail.UnitSalesTax = Convert.ToDecimal(drStock["VAT_OutputAmount"]);

                        if (!Convert.IsDBNull(drStock["TotalSalesTaxAmount"]))
                            salesReturnDetail.TotalSalesTax = Convert.ToDecimal(drStock["TotalSalesTaxAmount"]);

                        //}
                        //else
                        //{
                        //    salesReturnDetail.UnitCost = 0;
                        //    salesReturnDetail.TotalCost = 0;
                    }

                    salesReturnDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    

         
                    if (salesReturnDetail.QuantityIn > 0)
                    {

                        if (!string.IsNullOrEmpty(serialNumbers))
                            salesReturnDetail.SerialNumbers = serialNumbers;

                        bool IsIncludeFreight = false;
                        if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                        {
                            IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
                            if (!Convert.IsDBNull(drStock["FreightIn"]))
                                salesReturnDetail.FreightCharge = Convert.ToDecimal(drStock["FreightIn"]);
                        }

                        if (!Convert.IsDBNull(drStock["FreightOut"]))
                            salesReturnDetail.FreightOutCharge = Convert.ToDecimal(drStock["FreightOut"]);

                        if (!Convert.IsDBNull(drStock["Discount"]))
                            salesReturnDetail.Discount = Convert.ToDecimal(drStock["Discount"]);

                        if (hasParentStock)
                        {
                            salesReturnDetail.FormulationId = Convert.ToInt32(drStock["FormulationId"]);
                        }

                        //if (!Convert.IsDBNull(drStock["VoucherId"]))
                          //  if (Convert.ToInt32(drStock["VoucherId"]) > 0)
                             // salesReturnDetail.PrepaymentVoucherId = Convert.ToInt32(drStock["VoucherId"]);

                        if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                        {
                            if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                            {
                                salesReturnDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                            }
                        }

                        if (!Convert.IsDBNull(drStock["CostCenterId"]))
                            if (Convert.ToInt32(drStock["CostCenterId"]) > 0)
                              salesReturnDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);

                        // if (stock.IsItemTracked)
                        // {
                        if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                            salesReturnDetail.SerialNumbers = drStock["SerialNumbers"].ToString();
                        //}


                        salesReturnDetail.Save();
                        salesReturnDetail.Reload();

                        if (originalSalesReturnDetailEntry != null)
                        {
                            differenceSalesReturnDetailEntry = new SalesReturnDetail(session);
                            differenceSalesReturnDetailEntry.StockId = salesReturnDetail.StockId;
                            differenceSalesReturnDetailEntry.InventoryId = salesReturnDetail.InventoryId;
                            //if (originalSalesReturnDetailEntry.InventoryId == salesReturnDetail.InventoryId)
                            // {
                            if (originalSalesReturnDetailEntry.StockMovementId != null)
                            {
                                var movement = StockMovementLedger.GetByStockMovementId((int)originalSalesReturnDetailEntry.StockMovementId, session);
                                differenceSalesReturnDetailEntry.QuantityIn = salesReturnDetail.QuantityIn - movement.QuantityIn;
                            }
                            else
                            {
                                differenceSalesReturnDetailEntry.QuantityIn = salesReturnDetail.QuantityIn - originalSalesReturnDetailEntry.Quantity;
                            }

                            differenceSalesReturnDetailEntry.UnitCost = salesReturnDetail.UnitCost;// - nOrigUnitCost;

                            differenceSalesReturnDetailEntry.TotalCost = salesReturnDetail.TotalCost;// - nOrigTotalCost;
                            differenceSalesReturnDetailEntry.UnitCostTax = Convert.ToDecimal(salesReturnDetail.UnitCostTax);
                            differenceSalesReturnDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.UnitCostTaxExcluded);
                            differenceSalesReturnDetailEntry.UnitCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                            differenceSalesReturnDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded);
                            differenceSalesReturnDetailEntry.TotalCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.TotalCostTaxExcluded);
                            differenceSalesReturnDetailEntry.VATAmount = Convert.ToDecimal(salesReturnDetail.VATAmount);
                            differenceSalesReturnDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.UnitCostTaxExcluded);
                            differenceSalesReturnDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded);
                            differenceSalesReturnDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(salesReturnDetail.PackedUnitCostTaxExcluded);
                            differenceSalesReturnDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(salesReturnDetail.PackedTotalCostTaxIncluded);

                            differenceSalesReturnDetailEntry.PackageId = salesReturnDetail.PackageId;
                            differenceSalesReturnDetailEntry.FreightCharge = salesReturnDetail.FreightCharge;
                            differenceSalesReturnDetailEntry.FreightOutCharge = salesReturnDetail.FreightOutCharge;
                            differenceSalesReturnDetailEntry.Discount = salesReturnDetail.Discount;
                            differenceSalesReturnDetailEntry.SerialNumbers = salesReturnDetail.SerialNumbers;
                            differenceSalesReturnDetailEntry.PurchaseOrderStockId = salesReturnDetail.PurchaseOrderStockId;
                            differenceSalesReturnDetailEntry.ExpiryDate = salesReturnDetail.ExpiryDate;
                            differenceSalesReturnDetailEntry.CostCenterId = salesReturnDetail.CostCenterId;

                            // originalSalesReturnDetailEntry.UnitCost = nOrigUnitCost;
                            // originalSalesReturnDetailEntry.TotalCost = nOrigTotalCost;
                            // originalSalesReturnDetailEntry.QuantityIn = nOrigQuantityIn;
                            // originalSalesReturnDetailEntry.StockId = nOrigStockId;
                            // originalSalesReturnDetailEntry.InventoryId = Convert.ToInt32(nOrigInventoryId);
                            // originalSalesReturnDetailEntry.PackageId = nOrigPackageId;
                            //   differenceSalesReturnDetailEntry.TotalPrice = salesReturnDetail.TotalPrice - originalSalesReturnDetailEntry.TotalPrice;
                            //}

                        }
                    }
                    //  if (!Convert.ToBoolean(salesReturn.IsConsignment) || !Globals.IsMergeConsignmentsOfTheSameProvider)   // If not consignment
                    if (stockInventory == null)
                    {
                        string criteria = "StockId=" + salesReturnDetail.StockId.ToString();
                        //stockInventory.WhereClause.StockId =Convert.ToInt32(salesReturnDetail.StockId);
                        if (!Convert.IsDBNull((drStock["PackageId"])))
                        {
                            if (salesReturnDetail.PackageId != null)
                                criteria += " AND PackageId=" + salesReturnDetail.PackageId.ToString();
                        }
                        else
                            criteria += " AND PackageId IS NULL ";

                        if (!Convert.IsDBNull((drStock["TagName"])))
                        {
                            criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                        }
                        else
                            criteria += " AND Tag IS NULL ";

                        criteria += " AND  WarehouseId=" + WarehouseID;

                        // stockInventory.WhereClause.MyTop = "TOP 100";
                        stockInventoryList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

                        //// stockInventory.WhereClause.MyTop = "TOP 100";
                        //stockInventoryList = stockInventory.Find();
                        if (stockInventoryList.Count > 0)
                        {
                            foreach (StockInventory item in stockInventoryList)
                            {
                                if (item.WarehouseId != Convert.ToInt32(WarehouseID))
                                {
                                    //item.Delete();
                                }
                                else
                                {
                                    stockInventory = item as StockInventory;
                                    if (salesReturnDetail.InventoryId == null || salesReturnDetail.InventoryId == 0)
                                        salesReturnDetail.InventoryId = stockInventory.StockInventoryId;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            stockInventory = new StockInventory(session);
                            salesReturnDetail.InventoryId = stockInventory.Update(salesReturnDetail, stock, salesReturn, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                        }
                    }

                    if (salesReturn.IsConsignment)
                        if (!Convert.IsDBNull(salesReturn.ProviderId))
                            stockInventory.ProviderId = salesReturn.ProviderId;

                    if (Globals.IsEnableInventory && !IsDoNotUpdateInventory)
                    {
                        ///if previous entry
                        if (originalSalesReturnDetailEntry != null)
                        {
                            ///if same item
                            if (stockInventory.StockInventoryId == originalSalesReturnDetailEntry.InventoryId)
                            {
                                differenceSalesReturnDetailEntry.StockMovementId = originalSalesReturnDetailEntry.StockMovementId;
                                stockInventory.Reload();
                                var ret = stockInventory.Change(differenceSalesReturnDetailEntry, stock, salesReturn, salesReturnDetail);
                                if (ret == null)
                                {
                                    salesReturnDetail.InventoryId = stockInventory.Update(salesReturnDetail, stock, salesReturn, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                }


                            }

                            else
                            {
                                ///if item is swapped
                                // originalSalesReturnDetailEntry.StockMovementId = null;
                                if (originalSalesReturnDetailEntry.InventoryId != null)
                                {
                                    stockInventory = StockInventory.GetByInventoryId((int)originalSalesReturnDetailEntry.InventoryId, session: session);
                                    if (stockInventory == null)
                                        stockInventory = new StockInventory(session);

                                    var origRcptDtl = new SalesReturnDetail(session); //.GetBySalesReturnDetailId(salesReturnDetail.SalesReturnDetailId);
                                    origRcptDtl.UnitCost = originalSalesReturnDetailEntry.UnitCost;
                                    origRcptDtl.TotalCost = originalSalesReturnDetailEntry.TotalCost;
                                    origRcptDtl.UnitCostTax = Convert.ToDecimal(originalSalesReturnDetailEntry.UnitCostTax);
                                    origRcptDtl.UnitCostTaxExcluded = Convert.ToDecimal(originalSalesReturnDetailEntry.UnitCostTaxExcluded);
                                    origRcptDtl.UnitCostTaxIncluded = Convert.ToDecimal(originalSalesReturnDetailEntry.UnitCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxIncluded = Convert.ToDecimal(originalSalesReturnDetailEntry.TotalCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxExcluded = Convert.ToDecimal(originalSalesReturnDetailEntry.TotalCostTaxExcluded);
                                    origRcptDtl.VATAmount = Convert.ToDecimal(originalSalesReturnDetailEntry.VATAmount);


                                    origRcptDtl.QuantityIn = originalSalesReturnDetailEntry.Quantity;                                       //  nOrigStockId = (int)origRcptDtl.StockId;

                                    origRcptDtl.PackageId = originalSalesReturnDetailEntry.PackageId;
                                    origRcptDtl.StockMovementId = originalSalesReturnDetailEntry.StockMovementId;
                                    origRcptDtl.InventoryId = originalSalesReturnDetailEntry.InventoryId;
                                    origRcptDtl.StockId = (int)originalSalesReturnDetailEntry.StockId;
                                    origRcptDtl.ExpiryDate = originalSalesReturnDetailEntry.ExpiryDate;
                                    origRcptDtl.CostCenterId = originalSalesReturnDetailEntry.CostCenterId;

                                    stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)origRcptDtl.StockId, session: session), salesReturn, null, transactionId);
                                    stockInventory = null;
                                    stockInventory = StockInventory.GetByInventoryId((int)salesReturnDetail.InventoryId, session: session);
                                    // salesReturnDetail.InventoryId = stockInventory.ReverseEntry(salesReturnDetail, stock, salesReturn, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                    salesReturnDetail.StockMovementId = null;
                                    if (stockInventory != null)
                                        salesReturnDetail.InventoryId = stockInventory.Update(salesReturnDetail, Stock.GetByStockId((int)salesReturnDetail.StockId), salesReturn, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                                }
                            }

                            if (originalSalesReturnDetailEntry.PurchaseOrderStockId != null)
                            {
                                var isPOChanged = this.enterpriseDataset.StockTransactionDetail.Columns["IsPOChanged"];
                                if (isPOChanged != null)
                                {
                                    if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                    {
                                        if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalSalesReturnDetailEntry.PurchaseOrderStockId, session: session);
                                            if (originalSalesReturnDetailEntry.PurchaseOrderStockId != differenceSalesReturnDetailEntry.PurchaseOrderStockId)
                                            {

                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceSalesReturnDetailEntry.StockId)
                                                    {
                                                        if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                        {
                                                            poStock.QuantityServed -= originalSalesReturnDetailEntry.Quantity;
                                                            if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                            else
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                            poStock.Save();
                                                            poStock.Reload();
                                                        }
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }

                                                //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceSalesReturnDetailEntry.PurchaseOrderStockId, session: session);
                                                //if (poStock2 != null)
                                                //{
                                                //    if (poStock2.StockId == differenceSalesReturnDetailEntry.StockId)
                                                //    {
                                                //        poStock2.QuantityServed += originalSalesReturnDetailEntry.Quantity;
                                                //        poStock2.Save();
                                                //        if (PurchaseOrderId == null)
                                                //            PurchaseOrderId = poStock.PurchaseOrderId;
                                                //    }
                                                //}

                                            }
                                            else
                                            {
                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceSalesReturnDetailEntry.StockId)
                                                    {
                                                        poStock.QuantityServed += differenceSalesReturnDetailEntry.QuantityIn;
                                                        poStock.Save();
                                                        poStock.Reload();
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalSalesReturnDetailEntry.PurchaseOrderStockId, session: session);
                                        if (originalSalesReturnDetailEntry.PurchaseOrderStockId != differenceSalesReturnDetailEntry.PurchaseOrderStockId)
                                        {
                                            if (poStock != null)
                                            {
                                                if (poStock.StockId == differenceSalesReturnDetailEntry.StockId)
                                                {
                                                    if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                    {
                                                        poStock.QuantityServed -= originalSalesReturnDetailEntry.Quantity;
                                                        if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                        else
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                        poStock.Save();
                                                        poStock.Reload();
                                                    }
                                                    if (PurchaseOrderId == null)
                                                        PurchaseOrderId = poStock.PurchaseOrderId;
                                                }
                                            }

                                            //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceSalesReturnDetailEntry.PurchaseOrderStockId, session: session);
                                            //if (poStock2 != null)
                                            //{
                                            //    if (poStock2.StockId == differenceSalesReturnDetailEntry.StockId)
                                            //    {
                                            //        poStock2.QuantityServed += originalSalesReturnDetailEntry.Quantity;
                                            //        poStock2.Save();
                                            //        if (PurchaseOrderId == null)
                                            //            PurchaseOrderId = poStock.PurchaseOrderId;
                                            //    }
                                            //}

                                        }
                                        else
                                        {
                                            if (poStock != null)
                                            {
                                                //if (poStock.StockId == differenceSalesReturnDetailEntry.StockId)
                                                //{
                                                poStock.QuantityServed += differenceSalesReturnDetailEntry.QuantityIn;
                                                if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                else
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                poStock.Save();
                                                poStock.Reload();
                                                if (PurchaseOrderId == null)
                                                    PurchaseOrderId = poStock.PurchaseOrderId;
                                                // }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        else
                        {
                            if (stockInventory != null)
                            {
                                stockInventory.Reload();
                                int invStockId = stockInventory.Update(salesReturnDetail, stock, salesReturn, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                if (salesReturnDetail.InventoryId == 0 && (int)invStockId > 0)
                                    salesReturnDetail.InventoryId = Convert.ToInt32(invStockId);
                            }
                        }
                    }

                   // if (stock.IsItemTracked)
                        salesReturnDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                    salesReturnDetail.Save();
                    salesReturnDetail.Reload();
                    SalesReturnDetailId = salesReturnDetail.SalesReturnDetailId;
                    if (salesReturnDetail.PurchaseOrderStockId != null)
                    {
                        PurchaseOrderDetailForStock poStockItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)salesReturnDetail.PurchaseOrderStockId, session: session);
                        if (poStockItem != null)
                        {
                            Stock poStock = Stock.GetByStockId(poStockItem.StockId, session);
                            if (!poStock.IsDerivedStock)
                            {
                                if (poStockItem.QuantityServed == null)
                                    poStockItem.QuantityServed = Convert.ToDecimal(salesReturnDetail.QuantityIn);

                                else
                                {
                                    if (IsNewEntry)
                                        poStockItem.QuantityServed += (Convert.ToDecimal(salesReturnDetail.QuantityIn));
                                    else
                                    {
                                        var isPOChanged = drStock["IsPOChanged"];
                                        if (isPOChanged != null)
                                        {
                                            if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                                if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                                    poStockItem.QuantityServed += Convert.ToDecimal(salesReturnDetail.QuantityIn);
                                                else
                                                    poStockItem.QuantityServed += (Convert.ToDecimal(salesReturnDetail.QuantityIn) - poStockItem.QuantityServed);

                                        }
                                        else
                                            poStockItem.QuantityServed += (Convert.ToDecimal(salesReturnDetail.QuantityIn) - poStockItem.QuantityServed);
                                    }


                                }
                                if (poStockItem.Quantity == poStockItem.QuantityServed || poStockItem.PackedQty == poStockItem.PackedQtyServed)
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                                else
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                poStockItem.Save();
                                poStockItem.Reload();
                            }
                            if (PurchaseOrderId == null)
                                PurchaseOrderId = poStockItem.PurchaseOrderId;
                        }
                    }

                    if (stock.IsItemTracked && !IsBypassUpdateOfItemTrackingItems)
                    {
                        Enterprise.Controls.Globals.ItemStatus itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedByBuyer;
                        //Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), issueHeader, DRStock, itemStatus: itemStatus);

                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: salesReturnDetail.SerialNumbers, stockHeader: salesReturn, stockDetail: salesReturnDetail, itemStatus: itemStatus,  session: session, IsEdit: IsEdit);
                    }
                    if (!stock.IsActive)
                    {
                        stock.IsActive = true;
                        stock.Save();
                        stock.Reload();
                    }
                    if (stock.StockCategoryId != null)
                    {
                        stockCategory = new StockCategory(session);
                        stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));
                        if (stockCategory != null)
                            if (!stockCategory.IsActive)
                            {
                                stockCategory.IsActive = true;
                                stockCategory.Save();
                                stockCategory.Reload();
                            }
                        stockCategory = null;
                    }

                    stockInventory = null;
                    stock = null;

                    salesReturnDetail = null;
                }
            }
            else //Save only the transaction date if no data modificaation
            {
                if (!Convert.IsDBNull(drStock["Primary_Key"]))
                {
                    var rcptDtl = SalesReturnDetail.GetBySalesReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                    if (rcptDtl != null)
                    {
                        if (rcptDtl.ReceiptDate != salesReturn.TransactionDate)
                        {
                            rcptDtl.ReceiptDate = salesReturn.TransactionDate;

                            rcptDtl.Save();
                            rcptDtl.Reload();
                            SalesReturnDetailId = rcptDtl.SalesReturnDetailId;
                            if (rcptDtl.StockMovementId != null)
                            {
                                var movementDtl = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(rcptDtl.StockMovementId), session: session);
                                movementDtl.TransactionDate = salesReturn.TransactionDate;
                                movementDtl.Save();
                                movementDtl.Reload();
                            }
                        }
                    }
                }
            }

            progressBarControl1.PerformStep();
            progressBarControl1.Update();

            originalSalesReturnDetailEntry = null;
            differenceSalesReturnDetailEntry = null;

            return SalesReturnDetailId;
        }


        public void SaveToStockConversion(StockConversion StockConversion, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit =false)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            List<DataRowView> childItems = new List<DataRowView>();

            this.gridView1.SelectAll();
            int[] selectedMainRows = this.gridView1.GetSelectedRows();

            for (int i = 0; i < selectedMainRows.Length; i++)
            {
                McGridView dView = null;
                if (this.gridView1.IsDataRow(selectedMainRows[i]))
                {
                    DataRowView drStock = this.gridView1.GetRow(selectedMainRows[i]) as DataRowView;


                    if (drStock.Row.RowState != DataRowState.Deleted)
                    {
                        if (!this.gridView1.IsMasterRowEmpty(selectedMainRows[i]))
                        {
                            DataRow row = this.gridView1.GetDataRow(selectedMainRows[i]);
  
                            this.gridView1.SetMasterRowExpanded(selectedMainRows[i], true);
                           
                            int rowHandle = this.gridView1.FindRowHandleByRowObject(drStock);
                            int dsRowIndex = this.gridView1.GetDataSourceRowIndex(rowHandle);
                            // int? expandedRowIndex1 = expandedRows.Find(rowIndex => rowIndex == 3);
                            int? expandedRowIndex = expandedRows.Find(rowIndex => rowIndex == dsRowIndex);
                            if (expandedRowIndex != null)
                            {
                                dView = this.gridView1.GetDetailView(rowHandle, this.gridView1.GetVisibleDetailRelationIndex(rowHandle)) as McGridView;
                                if (dView != null)
                                {
                                    dView.SelectAll();
                                    if (dView.SelectedRowsCount > 0)
                                    {
                                        int[] selectedRows = dView.GetSelectedRows();
                                        decimal quantity = 0;
                                        for (int j = 0; j < selectedRows.Length; j++)
                                        {
                                            DataRowView drv = dView.GetRow(selectedRows[j]) as DataRowView;
                                            quantity += Convert.ToDecimal(drv["Quantity"]);
                                            drv["StockConversionInDetailId"] = SaveDetailToStockConversionIn(drStock: drv, stockConversion: StockConversion, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, hasParentStock: true, session: session);
                                        }

                                        var count = FormulationDetail.GetItemCountByFormulationId(Convert.ToInt32(drStock["FormulationId"]));
                                        //Update PO
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)drStock["PurchaseOrderStockId"], session: session);
                                        if (poStock != null)
                                        {
                                            if (poStock.QuantityServed == null)
                                                poStock.QuantityServed = (quantity / count);
                                            else
                                            {
                                                if (IsNewEntry)
                                                    poStock.QuantityServed += ((quantity / count));
                                                else
                                                    poStock.QuantityServed += ((quantity / count) - poStock.QuantityServed);
                                            }
                                            poStock.Save();
                                            poStock.Reload();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                drStock["StockConversionInDetailId"] = SaveDetailToStockConversionIn(drStock: drStock, stockConversion: StockConversion, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session);
                            }
                        }
                        else
                        {
                            if (!Convert.IsDBNull(drStock["FormulationId"]))
                                if (Convert.ToInt32(drStock["FormulationId"]) > 0)
                                    childItems.Add(drStock);

                            int rcptDetailId = SaveDetailToStockConversionIn(drStock: drStock, stockConversion: StockConversion, WarehouseID: WarehouseID, transactionId: transactionId, IsDoNotUpdateInventory: IsDoNotUpdateInventory, IsBypassUpdateOfItemTrackingItems: IsBypassUpdateOfItemTrackingItems, session: session);
                            if (rcptDetailId > 0)
                                drStock["StockConversionInDetailId"] = rcptDetailId;
                        }
                    }
                }
            }

            if (childItems.Count > 0)
            {
                // var result =childItems.Where(xx=>xx.)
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
                            case "StockConversionInDetail":
                                {
                                    StockConversionInDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = StockConversionInDetail.GetByStockConversionInDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                    {
                                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId, session: session);
                                        if (stockInventory != null)
                                        {
                                            var origRcptDtl = StockConversionInDetail.GetByStockConversionInDetailId(fd.StockConversionInDetailId, session: session);
                                            stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId, session: session), StockConversion.GetByStockConversionId(Convert.ToInt32(fd.StockConversionId)), null, transactionId);

                                        }
                                        if (fd.PurchaseOrderStockId != null)
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)fd.PurchaseOrderStockId, session: session);
                                            if (poStock != null)
                                            {
                                                if (poStock.QuantityServed > 0)
                                                {
                                                    poStock.QuantityServed -= fd.QuantityIn;
                                                    poStock.Save();
                                                    poStock.Reload();
                                                }
                                            }
                                        }
                                        fd.Delete();

                                    }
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

    
            
            progressBarControl1.Visible = false;


        }


        public int SaveDetailToStockConversionIn(DataRowView drStock, StockConversion stockConversion, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, bool hasParentStock = false, Session session = null, bool IsEdit = false)
        {

            StockCategory stockCategory;
            StockInventory stockInventory;
            int? PurchaseOrderId = null;
            int StockConversionInDetailId = 0;

            string serialNumbers = "";
            stockItem originalStockConversionInDetailEntry = null;
            StockConversionInDetail differenceStockConversionInDetailEntry = new StockConversionInDetail(session);
            // decimal nOrigUnitCost = 0;
            //decimal nOrigUnitPrice = 0;
            // decimal nOrigTotalCost = 0;
            decimal nOrigQuantityIn = 0;
            // int nOrigStockId = 0;
            int? nOrigInventoryId = null;
            // int? nOrigPackageId = null;
            //  int? nOrigMovementId = null;

            stockInventory = null;

            var invId = drStock["InventoryId"];

            if (Convert.ToBoolean(drStock["IsModified"]))
            {
                if (!Convert.IsDBNull(drStock["InventoryId"]))
                {
                    stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                }



                if (Convert.IsDBNull(drStock["PackedQty"]))
                    drStock["PackedQty"] = 0;
                if (Convert.IsDBNull(drStock["Quantity"]))
                    drStock["Quantity"] = 0;

                if ((decimal)drStock["Quantity"] > 0 || (decimal)drStock["PackedQty"] > 0)
                {
                    //Get stock definition details 
                    //stock = new Stock();
                    if (stockInventory != null)
                        stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId), session: session);
                    else
                        stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);

                    if (stock.IsItemTracked)
                    {
                        if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                            serialNumbers = drStock["SerialNumbers"].ToString();
                    }


                    if (IsPrimaryKeyInserted)
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            if ((int)drStock["Primary_key"] > 0)
                            {
                                //originalStockConversionInDetailEntry = originalStockConversionInDetailEntry.Load(Convert.ToInt32(drStock["Primary_Key"]));
                                //if (originalStockConversionInDetailEntry.StockMovementId != null)
                                //{
                                //    var movement = StockMovementLedger.GetByStockMovementId((int)originalStockConversionInDetailEntry.StockMovementId);
                                //    nOrigInventoryId = (int)movement.StockInventoryId;
                                //    // var nOrigInv = StockInventory.GetByInventoryId();
                                //}

                                stockConversionInDetail = StockConversionInDetail.GetByStockConversionInDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                if (stockConversionInDetail != null)
                                {
                                    originalStockConversionInDetailEntry = new stockItem();
                                    originalStockConversionInDetailEntry.UnitCost = stockConversionInDetail.UnitCost;
                                    originalStockConversionInDetailEntry.TotalCost = stockConversionInDetail.TotalCost;
                                    originalStockConversionInDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.UnitCostTaxExcluded);
                                    originalStockConversionInDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded);
                                    originalStockConversionInDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.PackedUnitCostTaxExcluded);
                                    originalStockConversionInDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.PackedTotalCostTaxIncluded);
                                    originalStockConversionInDetailEntry.FreightCharge = stockConversionInDetail.FreightCharge;
                                    originalStockConversionInDetailEntry.Quantity = stockConversionInDetail.QuantityIn;                                       //  nOrigStockId = (int)originalStockConversionInDetailEntry.StockId;

                                    originalStockConversionInDetailEntry.PackageId = stockConversionInDetail.PackageId;
                                    originalStockConversionInDetailEntry.StockMovementId = stockConversionInDetail.StockMovementId;
                                    originalStockConversionInDetailEntry.InventoryId = stockConversionInDetail.InventoryId;
                                    originalStockConversionInDetailEntry.StockId = (int)stockConversionInDetail.StockId;
                                    originalStockConversionInDetailEntry.CostCenterId = stockConversionInDetail.CostCenterId;

                                    if (!Convert.IsDBNull(drStock["RetailPrice"]))
                                        originalStockConversionInDetailEntry.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);

                                    originalStockConversionInDetailEntry.TotalCost = stockConversionInDetail.TotalCost;

                                    if (stockConversionInDetail.PurchaseOrderStockId != null)
                                        originalStockConversionInDetailEntry.PurchaseOrderStockId = stockConversionInDetail.PurchaseOrderStockId;
                                }
                            }
                        }

                    if (stockConversionInDetail == null)
                        stockConversionInDetail = new Types.GeneratedTypes.XPO.StockConversionInDetail(session);

                    if (!Convert.IsDBNull(drStock["RetailPrice"]))
                        stockConversionInDetail.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);


                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                    {
                        stockConversionInDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                        stockConversionInDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    }

                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        stockConversionInDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    }

                    if (!Convert.IsDBNull(drStock["DeliveryDetailId"]))
                    {
                        stockConversionInDetail.DeliveryDetailId = Convert.ToInt32(drStock["DeliveryDetailId"]);
                    }

                    if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                    {
                        stockConversionInDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                    }

                    if (!Convert.IsDBNull(drStock["Remarks"]))
                    {
                        stockConversionInDetail.Remarks = Convert.ToString(drStock["Remarks"]);
                    }


                    if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                    {
                        stockConversionInDetail.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                        PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["PurchaseRequestDetailId"]));
                        if (prDetail != null)
                        {
                            prDetail.QuantityServed += Convert.ToDecimal(drStock["Quantity"]);
                            prDetail.Save();
                            prDetail.Reload();
                        }

                    }

                    //stockBegBal = new stockConversionInDetail();
                    //  if (stockInventory == null)
                    //     stockInventory = new StockInventory();

                    XPCollection stockInventoryList = null;

                    stockConversionInDetail.StockConversionId = stockConversion.StockConversionId;
                    stockConversionInDetail.ConversionDate = Convert.ToDateTime(stockConversion.TransactionDate);
                    stockConversionInDetail.StockId = Convert.ToInt32(drStock["StockId"]);

                    // stockConversionInDetail.PackageId =
                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                        stockConversionInDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                    if (Convert.ToBoolean(drStock["StoreAsPacked"]))
                    {
                        stockConversionInDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        stockConversionInDetail.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                        if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        {
                            if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                                stockConversionInDetail.UnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                            stockConversionInDetail.TotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                            if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                stockConversionInDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxExcluded"]))
                                stockConversionInDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["PackedUnitCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["PackedUnitCostTaxIncluded"]))
                                stockConversionInDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["PackedUnitCostTaxIncluded"]);
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxIncluded"]))
                                stockConversionInDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["PackedTotalCostTaxIncluded"]);
                            if (!Convert.IsDBNull(drStock["PackedTotalCostTaxExcluded"]))
                                stockConversionInDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["PackedTotalCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                stockConversionInDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        else
                        {
                            stockConversionInDetail.UnitCost = 0;
                            stockConversionInDetail.TotalCost = 0;
                            stockConversionInDetail.UnitCostTax = 0;// Convert.ToDecimal(drStock["UnitCostTax"]);
                            stockConversionInDetail.UnitCostTaxExcluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                            stockConversionInDetail.UnitCostTaxIncluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                            stockConversionInDetail.TotalCostTaxIncluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                            stockConversionInDetail.TotalCostTaxExcluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                                                        //if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                            stockConversionInDetail.VATAmount = 0;// Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        }
                        stockConversionInDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    }
                    else
                    {
                        stockConversionInDetail.PackageId = stock.PackageId;
                        if (!Convert.IsDBNull(drStock["Quantity"]))
                            stockConversionInDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                        if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                        {
                            stockConversionInDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                            stockConversionInDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                            if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                stockConversionInDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                            stockConversionInDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                            stockConversionInDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                            stockConversionInDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                            stockConversionInDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                            if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                stockConversionInDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);

                        }
                        else
                        {
                            stockConversionInDetail.UnitCost = 0;
                            stockConversionInDetail.TotalCost = 0;
                        }

                        stockConversionInDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    }

                    stockConversionInDetail.IsUnitCostTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);

                    if (stockConversionInDetail.QuantityIn > 0)
                    {
                        bool IsIncludeFreight = false;
                        if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                        {
                            IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
                            if (!Convert.IsDBNull(drStock["FreightIn"]))
                                stockConversionInDetail.FreightCharge = Convert.ToDecimal(drStock["FreightIn"]);
                        }

                        if (!Convert.IsDBNull(drStock["Discount"]))
                            stockConversionInDetail.Discount = Convert.ToDecimal(drStock["Discount"]);

                        if (hasParentStock)
                        {
                            stockConversionInDetail.FormulationId = Convert.ToInt32(drStock["FormulationId"]);
                        }

                        if (!Convert.IsDBNull(drStock["VoucherId"]))
                            stockConversionInDetail.PrepaymentVoucherId = Convert.ToInt32(drStock["VoucherId"]);

                        if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                        {
                            if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                            {
                                stockConversionInDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                            }
                        }

                        if (!Convert.IsDBNull(drStock["CostCenterId"]))
                            stockConversionInDetail.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);


                        stockConversionInDetail.Save();
                        stockConversionInDetail.Reload();
                        if (originalStockConversionInDetailEntry != null)
                        {
                            differenceStockConversionInDetailEntry = new StockConversionInDetail(session);
                            differenceStockConversionInDetailEntry.StockId = stockConversionInDetail.StockId;
                            differenceStockConversionInDetailEntry.InventoryId = stockConversionInDetail.InventoryId;
                            //if (originalStockConversionInDetailEntry.InventoryId == stockConversionInDetail.InventoryId)
                            // {
                            if (originalStockConversionInDetailEntry.StockMovementId != null)
                            {
                                var movement = StockMovementLedger.GetByStockMovementId((int)originalStockConversionInDetailEntry.StockMovementId, session);
                                differenceStockConversionInDetailEntry.QuantityIn = stockConversionInDetail.QuantityIn - movement.QuantityIn;
                            }
                            else
                            {
                                differenceStockConversionInDetailEntry.QuantityIn = stockConversionInDetail.QuantityIn - originalStockConversionInDetailEntry.Quantity;
                            }

                            differenceStockConversionInDetailEntry.UnitCost = stockConversionInDetail.UnitCost;// - nOrigUnitCost;

                            differenceStockConversionInDetailEntry.TotalCost = stockConversionInDetail.TotalCost;// - nOrigTotalCost;
                            differenceStockConversionInDetailEntry.UnitCostTax = Convert.ToDecimal(stockConversionInDetail.UnitCostTax);
                            differenceStockConversionInDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.UnitCostTaxExcluded);
                            differenceStockConversionInDetailEntry.UnitCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.UnitCostTaxIncluded);
                            differenceStockConversionInDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded);
                            differenceStockConversionInDetailEntry.TotalCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.TotalCostTaxExcluded);
                            differenceStockConversionInDetailEntry.VATAmount = Convert.ToDecimal(stockConversionInDetail.VATAmount);
                            differenceStockConversionInDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.UnitCostTaxExcluded);
                            differenceStockConversionInDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded);
                            differenceStockConversionInDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockConversionInDetail.PackedUnitCostTaxExcluded);
                            differenceStockConversionInDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockConversionInDetail.PackedTotalCostTaxIncluded);

                            differenceStockConversionInDetailEntry.PackageId = stockConversionInDetail.PackageId;
                            differenceStockConversionInDetailEntry.FreightCharge = stockConversionInDetail.FreightCharge;
                            differenceStockConversionInDetailEntry.Discount = stockConversionInDetail.Discount;
                            differenceStockConversionInDetailEntry.SerialNumbers = stockConversionInDetail.SerialNumbers;
                            differenceStockConversionInDetailEntry.PurchaseOrderStockId = stockConversionInDetail.PurchaseOrderStockId;
                            differenceStockConversionInDetailEntry.ExpiryDate = stockConversionInDetail.ExpiryDate;
                            differenceStockConversionInDetailEntry.CostCenterId = stockConversionInDetail.CostCenterId;


                            // originalStockConversionInDetailEntry.UnitCost = nOrigUnitCost;
                            // originalStockConversionInDetailEntry.TotalCost = nOrigTotalCost;
                            // originalStockConversionInDetailEntry.QuantityIn = nOrigQuantityIn;
                            // originalStockConversionInDetailEntry.StockId = nOrigStockId;
                            // originalStockConversionInDetailEntry.InventoryId = Convert.ToInt32(nOrigInventoryId);
                            // originalStockConversionInDetailEntry.PackageId = nOrigPackageId;
                            //   differenceStockConversionInDetailEntry.TotalPrice = stockConversionInDetail.TotalPrice - originalStockConversionInDetailEntry.TotalPrice;
                            //}

                        }
                    }
                    //  if (!Convert.ToBoolean(stockConversion.IsConsignment) || !Globals.IsMergeConsignmentsOfTheSameProvider)   // If not consignment
                    if (stockInventory == null)
                    {
                        string criteria = "StockId=" + stockConversionInDetail.StockId.ToString();
                        //stockInventory.WhereClause.StockId =Convert.ToInt32(stockConversionInDetail.StockId);
                        if (!Convert.IsDBNull((drStock["PackageId"])))
                        {
                            if (stockConversionInDetail.PackageId != null)
                                criteria += " AND PackageId=" + stockConversionInDetail.PackageId.ToString();
                        }
                        else
                            criteria += " AND PackageId IS NULL ";

                        if (!Convert.IsDBNull((drStock["TagName"])))
                        {
                            criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                        }
                        else
                            criteria += " AND Tag IS NULL ";

                        criteria += " AND  WarehouseId=" + WarehouseID;

                        // stockInventory.WhereClause.MyTop = "TOP 100";
                        stockInventoryList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

                        //// stockInventory.WhereClause.MyTop = "TOP 100";
                        //stockInventoryList = stockInventory.Find();
                        if (stockInventoryList.Count > 0)
                        {
                            foreach (StockInventory item in stockInventoryList)
                            {
                                if (item.WarehouseId != Convert.ToInt32(WarehouseID))
                                {
                                    //item.Delete();
                                }
                                else
                                {
                                    stockInventory = item as StockInventory;
                                    if (stockConversionInDetail.InventoryId == null || stockConversionInDetail.InventoryId == 0)
                                        stockConversionInDetail.InventoryId = stockInventory.StockInventoryId;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            stockInventory = new StockInventory(session);
                            stockConversionInDetail.InventoryId = stockInventory.Update(stockConversionInDetail, stock, stockConversion, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                        }
                    }

                    //if (stockConversion.IsConsignment)
                    //    if (!Convert.IsDBNull(stockConversion.ProviderId))
                    //        stockInventory.ProviderId = stockConversion.ProviderId;

                    if (Globals.IsEnableInventory && !IsDoNotUpdateInventory)
                    {
                        ///if previous entry
                        if (originalStockConversionInDetailEntry != null)
                        {
                            ///if same item
                            if (stockInventory.StockInventoryId == originalStockConversionInDetailEntry.InventoryId)
                            {
                                differenceStockConversionInDetailEntry.StockMovementId = originalStockConversionInDetailEntry.StockMovementId;
                                stockInventory.Reload();
                                var ret = stockInventory.Change(differenceStockConversionInDetailEntry, stock, stockConversion, stockConversionInDetail);
                                if (ret == null)
                                {
                                    stockConversionInDetail.InventoryId = stockInventory.Update(stockConversionInDetail, stock, stockConversion, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                }


                            }

                            else
                            {
                                ///if item is swapped
                                // originalStockConversionInDetailEntry.StockMovementId = null;
                                if (originalStockConversionInDetailEntry.InventoryId != null)
                                {
                                    stockInventory = StockInventory.GetByInventoryId((int)originalStockConversionInDetailEntry.InventoryId, session: session);
                                    if (stockInventory == null)
                                        stockInventory = new StockInventory(session);

                                    var origRcptDtl = new StockConversionInDetail(session); //.GetByStockConversionInDetailId(stockConversionInDetail.StockConversionInDetailId);
                                    origRcptDtl.UnitCost = originalStockConversionInDetailEntry.UnitCost;
                                    origRcptDtl.TotalCost = originalStockConversionInDetailEntry.TotalCost;
                                    origRcptDtl.UnitCostTax = Convert.ToDecimal(originalStockConversionInDetailEntry.UnitCostTax);
                                    origRcptDtl.UnitCostTaxExcluded = Convert.ToDecimal(originalStockConversionInDetailEntry.UnitCostTaxExcluded);
                                    origRcptDtl.UnitCostTaxIncluded = Convert.ToDecimal(originalStockConversionInDetailEntry.UnitCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxIncluded = Convert.ToDecimal(originalStockConversionInDetailEntry.TotalCostTaxIncluded);
                                    origRcptDtl.TotalCostTaxExcluded = Convert.ToDecimal(originalStockConversionInDetailEntry.TotalCostTaxExcluded);
                                    origRcptDtl.VATAmount = Convert.ToDecimal(originalStockConversionInDetailEntry.VATAmount);


                                    origRcptDtl.QuantityIn = originalStockConversionInDetailEntry.Quantity;                                       //  nOrigStockId = (int)origRcptDtl.StockId;

                                    origRcptDtl.PackageId = originalStockConversionInDetailEntry.PackageId;
                                    origRcptDtl.StockMovementId = originalStockConversionInDetailEntry.StockMovementId;
                                    origRcptDtl.InventoryId = originalStockConversionInDetailEntry.InventoryId;
                                    origRcptDtl.StockId = (int)originalStockConversionInDetailEntry.StockId;
                                    origRcptDtl.ExpiryDate = originalStockConversionInDetailEntry.ExpiryDate;
                                    origRcptDtl.CostCenterId = originalStockConversionInDetailEntry.CostCenterId;

                                    stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)origRcptDtl.StockId, session: session), stockConversion, null, transactionId);
                                    stockInventory = null;
                                    stockInventory = StockInventory.GetByInventoryId((int)stockConversionInDetail.InventoryId, session: session);
                                    // stockConversionInDetail.InventoryId = stockInventory.ReverseEntry(stockConversionInDetail, stock, stockConversion, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                    stockConversionInDetail.StockMovementId = null;
                                    if (stockInventory != null)
                                        stockConversionInDetail.InventoryId = stockInventory.Update(stockConversionInDetail, Stock.GetByStockId((int)stockConversionInDetail.StockId), stockConversion, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);

                                }
                            }

                            if (originalStockConversionInDetailEntry.PurchaseOrderStockId != null)
                            {
                                var isPOChanged = this.enterpriseDataset.StockTransactionDetail.Columns["IsPOChanged"];
                                if (isPOChanged != null)
                                {
                                    if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                    {
                                        if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                        {
                                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalStockConversionInDetailEntry.PurchaseOrderStockId, session: session);
                                            if (originalStockConversionInDetailEntry.PurchaseOrderStockId != differenceStockConversionInDetailEntry.PurchaseOrderStockId)
                                            {

                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceStockConversionInDetailEntry.StockId)
                                                    {
                                                        if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                        {
                                                            poStock.QuantityServed -= originalStockConversionInDetailEntry.Quantity;
                                                            if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                            else
                                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                            poStock.Save();
                                                            poStock.Reload();
                                                        }
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }

                                                //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceStockConversionInDetailEntry.PurchaseOrderStockId, session: session);
                                                //if (poStock2 != null)
                                                //{
                                                //    if (poStock2.StockId == differenceStockConversionInDetailEntry.StockId)
                                                //    {
                                                //        poStock2.QuantityServed += originalStockConversionInDetailEntry.Quantity;
                                                //        poStock2.Save();
                                                //        if (PurchaseOrderId == null)
                                                //            PurchaseOrderId = poStock.PurchaseOrderId;
                                                //    }
                                                //}

                                            }
                                            else
                                            {
                                                if (poStock != null)
                                                {
                                                    if (poStock.StockId == differenceStockConversionInDetailEntry.StockId)
                                                    {
                                                        poStock.QuantityServed += differenceStockConversionInDetailEntry.QuantityIn;
                                                        poStock.Save();
                                                        poStock.Reload();
                                                        if (PurchaseOrderId == null)
                                                            PurchaseOrderId = poStock.PurchaseOrderId;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalStockConversionInDetailEntry.PurchaseOrderStockId, session: session);
                                        if (originalStockConversionInDetailEntry.PurchaseOrderStockId != differenceStockConversionInDetailEntry.PurchaseOrderStockId)
                                        {
                                            if (poStock != null)
                                            {
                                                if (poStock.StockId == differenceStockConversionInDetailEntry.StockId)
                                                {
                                                    if (Convert.ToDecimal(poStock.QuantityServed) > 0)
                                                    {
                                                        poStock.QuantityServed -= originalStockConversionInDetailEntry.Quantity;
                                                        if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                        else
                                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                        poStock.Save();
                                                        poStock.Reload();
                                                    }
                                                    if (PurchaseOrderId == null)
                                                        PurchaseOrderId = poStock.PurchaseOrderId;
                                                }
                                            }

                                            //PurchaseOrderDetailForStock poStock2 = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)differenceStockConversionInDetailEntry.PurchaseOrderStockId, session: session);
                                            //if (poStock2 != null)
                                            //{
                                            //    if (poStock2.StockId == differenceStockConversionInDetailEntry.StockId)
                                            //    {
                                            //        poStock2.QuantityServed += originalStockConversionInDetailEntry.Quantity;
                                            //        poStock2.Save();
                                            //        if (PurchaseOrderId == null)
                                            //            PurchaseOrderId = poStock.PurchaseOrderId;
                                            //    }
                                            //}

                                        }
                                        else
                                        {
                                            if (poStock != null)
                                            {
                                                //if (poStock.StockId == differenceStockConversionInDetailEntry.StockId)
                                                //{
                                                poStock.QuantityServed += differenceStockConversionInDetailEntry.QuantityIn;
                                                if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);

                                                else
                                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                                poStock.Save();
                                                poStock.Reload();
                                                if (PurchaseOrderId == null)
                                                    PurchaseOrderId = poStock.PurchaseOrderId;
                                                // }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        else
                        {
                            if (stockInventory != null)
                            {
                                stockInventory.Reload();
                                int invStockId = stockInventory.Update(stockConversionInDetail, stock, stockConversion, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, expiryDate: drStock["ExpiryDate"]);
                                if (stockConversionInDetail.InventoryId == 0 && (int)invStockId > 0)
                                    stockConversionInDetail.InventoryId = Convert.ToInt32(invStockId);
                            }
                        }
                    }

                    if (stock.IsItemTracked)
                        stockConversionInDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                    stockConversionInDetail.Save();
                    stockConversionInDetail.Reload();
                    StockConversionInDetailId = stockConversionInDetail.StockConversionInDetailId;
                    if (stockConversionInDetail.PurchaseOrderStockId != null)
                    {
                        PurchaseOrderDetailForStock poStockItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockConversionInDetail.PurchaseOrderStockId, session: session);
                        if (poStockItem != null)
                        {
                            Stock poStock = Stock.GetByStockId(poStockItem.StockId, session);
                            if (!poStock.IsDerivedStock)
                            {
                                if (poStockItem.QuantityServed == null)
                                    poStockItem.QuantityServed = Convert.ToDecimal(stockConversionInDetail.QuantityIn);

                                else
                                {
                                    if (IsNewEntry)
                                        poStockItem.QuantityServed += (Convert.ToDecimal(stockConversionInDetail.QuantityIn));
                                    else
                                    {
                                        var isPOChanged = drStock["IsPOChanged"];
                                        if (isPOChanged != null)
                                        {
                                            if (!Convert.IsDBNull(drStock["IsPOChanged"]))
                                                if (Convert.ToBoolean(drStock["IsPOChanged"]))
                                                    poStockItem.QuantityServed += Convert.ToDecimal(stockConversionInDetail.QuantityIn);
                                                else
                                                    poStockItem.QuantityServed += (Convert.ToDecimal(stockConversionInDetail.QuantityIn) - poStockItem.QuantityServed);

                                        }
                                        else
                                            poStockItem.QuantityServed += (Convert.ToDecimal(stockConversionInDetail.QuantityIn) - poStockItem.QuantityServed);
                                    }


                                }
                                if (poStockItem.Quantity == poStockItem.QuantityServed || poStockItem.PackedQty == poStockItem.PackedQtyServed)
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                                else
                                    poStockItem.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                poStockItem.Save();
                                poStockItem.Reload();
                            }
                            if (PurchaseOrderId == null)
                                PurchaseOrderId = poStockItem.PurchaseOrderId;
                        }
                    }

                    if (stock.IsItemTracked && !IsBypassUpdateOfItemTrackingItems)
                        Enterprise.Controls.Globals.SaveToItemTracking(stock: stock, stockInventory: stockInventory, serialNumbers: serialNumbers, stockHeader: stockConversion, stockDetail: stockConversionInDetail, session: session, IsEdit: this.IsEditMode);

                    if (!stock.IsActive)
                    {
                        stock.IsActive = true;
                        stock.Save();
                        stock.Reload();
                    }
                    if (stock.StockCategoryId != null)
                    {
                        stockCategory = new StockCategory(session);
                        stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));
                        if (stockCategory != null)
                            if (!stockCategory.IsActive)
                            {
                                stockCategory.IsActive = true;
                                stockCategory.Save();
                                stockCategory.Reload();
                            }
                        stockCategory = null;
                    }

                    stockInventory = null;
                    stock = null;

                    stockConversionInDetail = null;
                }
            }
            else //Save only the transaction date if no data modificaation
            {
                if (!Convert.IsDBNull(drStock["Primary_Key"]))
                {
                    var conversionInDetailItems = StockConversionInDetail.GetByStockConversionInDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                    if (conversionInDetailItems != null)
                    {
                        if (conversionInDetailItems.ConversionDate != stockConversion.TransactionDate)
                        {
                            conversionInDetailItems.ConversionDate = stockConversion.TransactionDate;

                            conversionInDetailItems.Save();
                            conversionInDetailItems.Reload();
                            StockConversionInDetailId = conversionInDetailItems.StockConversionInDetailId;
                            if (conversionInDetailItems.StockMovementId != null)
                            {
                                var movementDtl = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(conversionInDetailItems.StockMovementId), session: session);
                                movementDtl.TransactionDate = stockConversion.TransactionDate;
                                movementDtl.Save();
                                movementDtl.Reload();
                            }
                        }
                    }
                }
            }

            progressBarControl1.PerformStep();
            progressBarControl1.Update();

            originalStockConversionInDetailEntry = null;
            differenceStockConversionInDetailEntry = null;

            return StockConversionInDetailId;
        }


        public void ApplyFreightCharges(StockReceipt stockReceipt, Int32 transactionId, int WarehouseID = 0, bool IsDoNotUpdateInventory = false, bool IsBypassUpdateOfItemTrackingItems = false, Session session = null, bool IsEdit =  false)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }

            //using (Session UoW = new Session())
            //{
            // try
            //{

            // UoW.BeginTransaction();

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            StockCategory stockCategory;
            StockInventory stockInventory;
            int? PurchaseOrderId = null;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                string serialNumbers = "";
                stockItem originalStockReceiptDetailEntry = null;
                StockReceiptDetail differenceStockReceiptDetailEntry = new StockReceiptDetail(session);
                // decimal nOrigUnitCost = 0;
                //decimal nOrigUnitPrice = 0;
                // decimal nOrigTotalCost = 0;
                decimal nOrigQuantityIn = 0;
                // int nOrigStockId = 0;
                int? nOrigInventoryId = null;
                // int? nOrigPackageId = null;
                //  int? nOrigMovementId = null;

                stockInventory = null;

                var invId = drStock["InventoryId"];
                if (Convert.ToBoolean(drStock["IsModified"]))
                {
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                    }

                    if (Convert.IsDBNull(drStock["PackedQty"]))
                        drStock["PackedQty"] = 0;
                    if (Convert.IsDBNull(drStock["Quantity"]))
                        drStock["Quantity"] = 0;



                    if ((decimal)drStock["Quantity"] > 0 || (decimal)drStock["PackedQty"] > 0)
                    {
                        //Get stock definition details 
                        //stock = new Stock();
                        if (stockInventory != null)
                            stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId), session: session);
                        else
                            stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);

                        if (stock.IsItemTracked)
                        {
                            if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                                serialNumbers = drStock["SerialNumbers"].ToString();
                        }

                        if (IsPrimaryKeyInserted)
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
                                    stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                                    if (stockReceiptDetail != null)
                                    {

                                        stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId);

                                        originalStockReceiptDetailEntry = new stockItem();
                                        originalStockReceiptDetailEntry.UnitCost = stockReceiptDetail.UnitCost;
                                        originalStockReceiptDetailEntry.TotalCost = stockReceiptDetail.TotalCost;
                                        originalStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                                        originalStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                                        originalStockReceiptDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.PackedUnitCostTaxExcluded);
                                        originalStockReceiptDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.PackedTotalCostTaxIncluded);
                                        originalStockReceiptDetailEntry.FreightCharge = stockReceiptDetail.FreightCharge;
                                        originalStockReceiptDetailEntry.Quantity = stockReceiptDetail.QuantityIn;                                       //  nOrigStockId = (int)originalStockReceiptDetailEntry.StockId;

                                        originalStockReceiptDetailEntry.PackageId = stockReceiptDetail.PackageId;
                                        originalStockReceiptDetailEntry.StockMovementId = stockReceiptDetail.StockMovementId;
                                        originalStockReceiptDetailEntry.InventoryId = stockReceiptDetail.InventoryId;
                                        originalStockReceiptDetailEntry.StockId = (int)stockReceiptDetail.StockId;
                                        if (stockReceiptDetail.PurchaseOrderStockId != null)
                                            originalStockReceiptDetailEntry.PurchaseOrderStockId = stockReceiptDetail.PurchaseOrderStockId;
                                    }
                                }
                            }

                        if (stockReceiptDetail == null)
                            stockReceiptDetail = new Types.GeneratedTypes.XPO.StockReceiptDetail(session);

                        if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                        {
                            stockReceiptDetail.StockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                            stockReceiptDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                        }
                        if (!Convert.IsDBNull(drStock["InventoryId"]))
                        {
                            stockReceiptDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                        }
                        if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                        {
                            stockReceiptDetail.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                        }

                        if (!Convert.IsDBNull(drStock["Remarks"]))
                        {
                            stockReceiptDetail.Remarks = Convert.ToString(drStock["Remarks"]);
                        }

                        //stockBegBal = new StockReceiptDetail();
                        //  if (stockInventory == null)
                        //     stockInventory = new StockInventory();

                        XPCollection stockInventoryList = null;

                        // stockReceiptDetail.StockReceiptId = stockReceipt.StockReceiptId;
                        stockReceiptDetail.ReceiptDate = Convert.ToDateTime(stockReceipt.TransactionDate);
                        stockReceiptDetail.StockId = Convert.ToInt32(drStock["StockId"]);

                        // stockReceiptDetail.PackageId =
                        if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                            stockReceiptDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
                        if (Convert.ToBoolean(drStock["StoreAsPacked"]))
                        {
                            stockReceiptDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                            stockReceiptDetail.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                            if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                            {
                                stockReceiptDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                                stockReceiptDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                                if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                    stockReceiptDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                                stockReceiptDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                                stockReceiptDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                    stockReceiptDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);
                            }
                            else
                            {
                                stockReceiptDetail.UnitCost = 0;
                                stockReceiptDetail.TotalCost = 0;
                                stockReceiptDetail.UnitCostTax = 0;// Convert.ToDecimal(drStock["UnitCostTax"]);
                                stockReceiptDetail.UnitCostTaxExcluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                                stockReceiptDetail.UnitCostTaxIncluded = 0;// Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxIncluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxExcluded = 0;// Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                                                            //if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                stockReceiptDetail.VATAmount = 0;// Convert.ToDecimal(drStock["VAT_InputAmount"]);
                            }
                            stockReceiptDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                        }
                        else
                        {
                            stockReceiptDetail.PackageId = stock.PackageId;
                            if (!Convert.IsDBNull(drStock["Quantity"]))
                                stockReceiptDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                            if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                            {
                                stockReceiptDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                                stockReceiptDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                                if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                                    stockReceiptDetail.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                                stockReceiptDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                                stockReceiptDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                                stockReceiptDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                                if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                                    stockReceiptDetail.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);

                            }
                            else
                            {
                                stockReceiptDetail.UnitCost = 0;
                                stockReceiptDetail.TotalCost = 0;
                            }

                            stockReceiptDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                        }
                        if (stockReceiptDetail.QuantityIn > 0)
                        {
                            bool IsIncludeFreight = false;
                            if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                            {
                                IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
                                if (!Convert.IsDBNull(drStock["FreightIn"]))
                                    stockReceiptDetail.FreightCharge = Convert.ToDecimal(drStock["FreightIn"]);
                            }
                            stockReceiptDetail.Save();
                            stockReceiptDetail.Reload();
                            if (originalStockReceiptDetailEntry != null)
                            {
                                differenceStockReceiptDetailEntry = new StockReceiptDetail(session);
                                differenceStockReceiptDetailEntry.StockId = stockReceiptDetail.StockId;
                                differenceStockReceiptDetailEntry.InventoryId = stockReceiptDetail.InventoryId;
                                //if (originalStockReceiptDetailEntry.InventoryId == stockReceiptDetail.InventoryId)
                                // {
                                differenceStockReceiptDetailEntry.QuantityIn = stockReceiptDetail.QuantityIn - originalStockReceiptDetailEntry.Quantity;
                                differenceStockReceiptDetailEntry.UnitCost = stockReceiptDetail.UnitCost;// - nOrigUnitCost;
                                differenceStockReceiptDetailEntry.TotalCost = stockReceiptDetail.TotalCost;// - nOrigTotalCost;
                                differenceStockReceiptDetailEntry.UnitCostTax = Convert.ToDecimal(stockReceiptDetail.UnitCostTax);
                                differenceStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                                differenceStockReceiptDetailEntry.UnitCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                                differenceStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                                differenceStockReceiptDetailEntry.TotalCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxExcluded);
                                differenceStockReceiptDetailEntry.VATAmount = Convert.ToDecimal(stockReceiptDetail.VATAmount);
                                differenceStockReceiptDetailEntry.UnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                                differenceStockReceiptDetailEntry.TotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded);
                                differenceStockReceiptDetailEntry.PackedUnitCostTaxExcluded = Convert.ToDecimal(stockReceiptDetail.PackedUnitCostTaxExcluded);
                                differenceStockReceiptDetailEntry.PackedTotalCostTaxIncluded = Convert.ToDecimal(stockReceiptDetail.PackedTotalCostTaxIncluded);

                                differenceStockReceiptDetailEntry.PackageId = stockReceiptDetail.PackageId;
                                differenceStockReceiptDetailEntry.FreightCharge = stockReceiptDetail.FreightCharge;
                                differenceStockReceiptDetailEntry.SerialNumbers = stockReceiptDetail.SerialNumbers;


                                // originalStockReceiptDetailEntry.UnitCost = nOrigUnitCost;
                                // originalStockReceiptDetailEntry.TotalCost = nOrigTotalCost;
                                // originalStockReceiptDetailEntry.QuantityIn = nOrigQuantityIn;
                                // originalStockReceiptDetailEntry.StockId = nOrigStockId;
                                // originalStockReceiptDetailEntry.InventoryId = Convert.ToInt32(nOrigInventoryId);
                                // originalStockReceiptDetailEntry.PackageId = nOrigPackageId;
                                //   differenceStockReceiptDetailEntry.TotalPrice = stockReceiptDetail.TotalPrice - originalStockReceiptDetailEntry.TotalPrice;
                                //}

                            }
                        }
                        //  if (!Convert.ToBoolean(stockReceipt.IsConsignment) || !Globals.IsMergeConsignmentsOfTheSameProvider)   // If not consignment
                        if (stockInventory == null)
                        {
                            string criteria = "StockId=" + stockReceiptDetail.StockId.ToString();
                            //stockInventory.WhereClause.StockId =Convert.ToInt32(stockReceiptDetail.StockId);
                            if (!Convert.IsDBNull((drStock["PackageId"])))
                            {
                                if (stockReceiptDetail.PackageId != null)
                                    criteria += " AND PackageId=" + stockReceiptDetail.PackageId.ToString();
                            }
                            else
                                criteria += " AND PackageId IS NULL ";

                            if (!Convert.IsDBNull((drStock["TagName"])))
                            {
                                criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                            }
                            else
                                criteria += " AND Tag IS NULL ";

                            criteria += " AND  WarehouseId=" + WarehouseID;

                            // stockInventory.WhereClause.MyTop = "TOP 100";
                            stockInventoryList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

                            //// stockInventory.WhereClause.MyTop = "TOP 100";
                            //stockInventoryList = stockInventory.Find();
                            if (stockInventoryList.Count > 0)
                            {
                                foreach (StockInventory item in stockInventoryList)
                                {
                                    if (item.WarehouseId != Convert.ToInt32(WarehouseID))
                                    {
                                        //item.Delete();
                                    }
                                    else
                                        stockInventory = item as StockInventory;
                                    break;
                                }
                            }
                            else
                            {
                                stockInventory = new StockInventory(session);
                                stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);

                            }
                        }

                        if (stockReceipt.IsConsignment)
                            if (!Convert.IsDBNull(stockReceipt.ProviderId))
                                stockInventory.ProviderId = stockReceipt.ProviderId;

                        if (Globals.IsEnableInventory && !IsDoNotUpdateInventory)
                        {
                            ///if previous entry
                            if (originalStockReceiptDetailEntry != null)
                            {
                                ///if same item
                                stockInventory.Reload();
                                if (stockInventory.StockInventoryId == originalStockReceiptDetailEntry.InventoryId)
                                {
                                    differenceStockReceiptDetailEntry.StockMovementId = originalStockReceiptDetailEntry.StockMovementId;
                                    var ret = stockInventory.Change(differenceStockReceiptDetailEntry, stock, stockReceipt, stockReceiptDetail);
                                    if (ret == null)
                                    {
                                        stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                                    }


                                }

                                else
                                {
                                    ///if item is swapped
                                    // originalStockReceiptDetailEntry.StockMovementId = null;
                                    if (originalStockReceiptDetailEntry.InventoryId != null)
                                        if (originalStockReceiptDetailEntry.InventoryId > 0)
                                        {
                                            stockInventory = StockInventory.GetByInventoryId((int)originalStockReceiptDetailEntry.InventoryId, session: session);

                                            var origRcptDtl = new StockReceiptDetail(session); //.GetByStockReceiptDetailId(stockReceiptDetail.StockReceiptDetailId);
                                            origRcptDtl.UnitCost = originalStockReceiptDetailEntry.UnitCost;
                                            origRcptDtl.TotalCost = originalStockReceiptDetailEntry.TotalCost;
                                            origRcptDtl.UnitCostTax = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTax);
                                            origRcptDtl.UnitCostTaxExcluded = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTaxExcluded);
                                            origRcptDtl.UnitCostTaxIncluded = Convert.ToDecimal(originalStockReceiptDetailEntry.UnitCostTaxIncluded);
                                            origRcptDtl.TotalCostTaxIncluded = Convert.ToDecimal(originalStockReceiptDetailEntry.TotalCostTaxIncluded);
                                            origRcptDtl.TotalCostTaxExcluded = Convert.ToDecimal(originalStockReceiptDetailEntry.TotalCostTaxExcluded);
                                            origRcptDtl.VATAmount = Convert.ToDecimal(originalStockReceiptDetailEntry.VATAmount);


                                            origRcptDtl.QuantityIn = originalStockReceiptDetailEntry.Quantity;                                       //  nOrigStockId = (int)origRcptDtl.StockId;

                                            origRcptDtl.PackageId = originalStockReceiptDetailEntry.PackageId;
                                            origRcptDtl.StockMovementId = originalStockReceiptDetailEntry.StockMovementId;
                                            origRcptDtl.InventoryId = originalStockReceiptDetailEntry.InventoryId;
                                            origRcptDtl.StockId = (int)originalStockReceiptDetailEntry.StockId;

                                            stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)origRcptDtl.StockId, session: session), stockReceipt, null, transactionId);
                                            stockInventory = null;
                                            stockInventory = StockInventory.GetByInventoryId((int)stockReceiptDetail.InventoryId, session: session);
                                            // stockReceiptDetail.InventoryId = stockInventory.ReverseEntry(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                            stockReceiptDetail.StockMovementId = null;
                                            if (stockInventory != null)
                                                stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, Stock.GetByStockId((int)stockReceiptDetail.StockId), stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);

                                        }
                                }

                                if (originalStockReceiptDetailEntry.PurchaseOrderStockId != null)
                                {
                                    PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)originalStockReceiptDetailEntry.PurchaseOrderStockId, session: session);
                                    if (poStock != null)
                                    {
                                        if (poStock.StockId == differenceStockReceiptDetailEntry.StockId)
                                        {
                                            poStock.QuantityServed -= differenceStockReceiptDetailEntry.QuantityIn;
                                            poStock.Save();
                                            poStock.Reload();
                                            if (PurchaseOrderId == null)
                                                PurchaseOrderId = poStock.PurchaseOrderId;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (stockInventory != null)
                                    stockReceiptDetail.InventoryId = stockInventory.Update(stockReceiptDetail, stock, stockReceipt, this.TransactionId > 0 ? Convert.ToInt32(this.TransactionId) : Convert.ToInt32(this.TransactionIdEdit), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider, session: session, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                            }
                        }

                        if (stock.IsItemTracked)
                            stockReceiptDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                        stockReceiptDetail.Save();
                        stockReceiptDetail.Reload();
                        if (stockReceiptDetail.PurchaseOrderStockId != null)
                        {
                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId, session: session);
                            if (poStock != null)
                            {
                                if (poStock.QuantityServed == null)
                                    poStock.QuantityServed = Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                                else
                                    poStock.QuantityServed += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                                if (poStock.Quantity == poStock.QuantityServed || poStock.PackedQty == poStock.PackedQtyServed)
                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
                                else
                                    poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);

                                poStock.Save();
                                poStock.Reload();
                                if (PurchaseOrderId == null)
                                    PurchaseOrderId = poStock.PurchaseOrderId;

                            }
                        }
                        if (stock.IsItemTracked && !IsBypassUpdateOfItemTrackingItems)
                            Enterprise.Controls.Globals.SaveToItemTracking(stock, stockInventory, serialNumbers, stockReceipt, stockReceiptDetail, session: session, this.IsEditMode);

                        if (!stock.IsActive)
                        {
                            stock.IsActive = true;
                            stock.Save();
                            stock.Reload();
                        }
                        if (stock.StockCategoryId != null)
                        {
                            stockCategory = new StockCategory(session);
                            stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));
                            if (stockCategory != null)
                                if (!stockCategory.IsActive)
                                {
                                    stockCategory.IsActive = true;
                                    stockCategory.Save();
                                    stockCategory.Reload();
                                }
                            stockCategory = null;
                        }

                        stockInventory = null;
                        stock = null;
                        stockReceiptDetail = null;
                    }
                }            
                else //Save only the transaction date if no data modificaation
                {
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        var rcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]), session: session);
                        if (rcptDtl != null)
                        {
                            if (rcptDtl.ReceiptDate != stockReceipt.TransactionDate)
                            {
                                rcptDtl.ReceiptDate = stockReceipt.TransactionDate;

                                rcptDtl.Save();
                                rcptDtl.Reload();
                                if (rcptDtl.StockMovementId != null)
                                {
                                    var movementDtl = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(rcptDtl.StockMovementId), session: session);
                                    movementDtl.TransactionDate = stockReceipt.TransactionDate;
                                    movementDtl.Save();
                                    movementDtl.Reload();
                                }
                            }
                        }
                    }
                }

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

                originalStockReceiptDetailEntry = null;
                differenceStockReceiptDetailEntry = null;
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
                            case "StockReceiptDetail":
                                {
                                    StockReceiptDetail fd = null;
                                    if (!Convert.IsDBNull(item))
                                        fd = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(item), session: session);
                                    if (fd != null)
                                    {
                                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId, session: session);
                                        if (stockInventory != null)
                                        {
                                            var origRcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(fd.StockReceiptDetailId, session: session);
                                            stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId, session: session), StockReceipt.GetByStockReceiptId(Convert.ToInt32(fd.StockReceiptId)), null, transactionId);
                                        }


                                        fd.Delete();
                                    }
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
            progressBarControl1.Visible = false;

            //UoW.CommitTransaction();
            //}
            //catch (Exception err)
            //{
            //    // UoW.RollbackTransaction();
            //    Enterprise.Controls.Globals.LogError(err);
            //    MessageBox.Show(err.Message);
            //    // externalODBCConnection.Close();
            //}
            //}
        }

        public DataRowView UpdateStockConversion(decimal totalCost, decimal totalPrice)
        {
            DataRowView mergeStockRow = null;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["Quantity"]))
                {
                    drStock["UnitCost"] = totalCost / Convert.ToDecimal(drStock["Quantity"]);
                    drStock["TotalCost"] = totalCost;
                    drStock["UnitPrice"] = totalPrice / Convert.ToDecimal(drStock["Quantity"]);
                    drStock["TotalPrice"] = totalPrice;
                    drStock["RetailPrice"] = totalPrice / Convert.ToDecimal(drStock["Quantity"]);
                    mergeStockRow = drStock;
                }
            }
            return mergeStockRow;
        }

            public void InitInventoryItems(int WarehouseID)
        {

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


            // StockCategory stockCategory;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (Convert.IsDBNull(drStock["PackedQty"]))
                    drStock["PackedQty"] = 0;
                if (Convert.IsDBNull(drStock["Quantity"]))
                    drStock["Quantity"] = 0;

                //if ((decimal)drStock["Quantity"] > 0 || (decimal)drStock["PackedQty"] > 0)
                //    {
                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                stockInventory = new StockInventory();
                string criteria = "StockId=" + stock.StockId.ToString();
                //stockInventory.WhereClause.StockId =Convert.ToInt32(stockReceiptDetail.StockId);
                if (!Convert.IsDBNull((drStock["PackageId"])))
                {
                    criteria += " AND PackageId=" + drStock["PackageId"].ToString();
                }
                else
                    criteria += " AND PackageId IS NULL ";

                if (!Convert.IsDBNull((drStock["TagName"])))
                {
                    criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                }
                else
                    criteria += " AND Tag IS NULL ";

                criteria += " AND  WarehouseId=" + WarehouseID;

                // stockInventory.WhereClause.MyTop = "TOP 100";
                var stockInventoryList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

                //// stockInventory.WhereClause.MyTop = "TOP 100";
                //stockInventoryList = stockInventory.Find();


                stockInventory.InitInventoryItem(stock, WarehouseID, stockInventoryList);
                stockInventory = null;
                stock = null;

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;

        }

        //public void SaveToStoreStock(List<StockConversionDetail> stockConversionDetailList, StockConversion stockConversionHeader)
        //{
        //    int count = 0;
        //    foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
        //    {

        //        //Get stock definition details 
        //        stock = new Stock();
        //        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
        //        stockConversionInDetail = stockConversionDetailList[0];
        //        stockInventory = new StockInventory();
        //        int? packId = (int?)drStock["PackageId"];
        //        XPCollection stockInventoryList = null;
        //        //storeStockDetail.StoreStockHeaderId = .StoreStockHeaderId ;
        //        // storeStockDetail.TransactionDate  = Convert.ToDateTime(.TransactionDate);
        //        stockConversionInDetail.InStockId = Convert.ToInt32(drStock["StockId"]);
        //        bool IsPackageSet = false;
        //        // wholesaleToRetail.PackageId =
        //        //if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
        //        //wholesaleToRetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);
        //        if (packId != null)
        //        {
        //            if (packId != stock.PackageId)
        //            {
        //                stockConversionInDetail.InPackageId = Convert.ToInt32(drStock["PackageId"]);
        //                stockConversionInDetail.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
        //                // storeStockDetail.InInventoryId = Convert.ToInt32(drStock["InventoryId"]);

        //                if (!Convert.ToBoolean(drStock["IsGiveAway"]))
        //                {
        //                    stockConversionInDetail.InUnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
        //                    stockConversionInDetail.InTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
        //                }
        //                else
        //                {
        //                    stockConversionInDetail.InUnitCost = 0;
        //                    stockConversionInDetail.InTotalCost = 0;
        //                }
        //                stockConversionInDetail.InUnitOfMeasure = Package.GetByPackageId((int)stockConversionInDetail.InPackageId).StockPackageType;
        //                IsPackageSet = true;
        //            }

        //        }

        //        if (!IsPackageSet)
        //        {
        //            stockConversionInDetail.InPackageId = stock.PackageId;
        //            stockConversionInDetail.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
        //            //storeStockDetail.InInventoryId = Convert.ToInt32(drStock["InventoryId"]);

        //            if (!Convert.ToBoolean(drStock["IsGiveAway"]))
        //            {
        //                stockConversionInDetail.InUnitCost = Convert.ToDecimal(drStock["UnitCost"]);
        //                stockConversionInDetail.InTotalCost = Convert.ToDecimal(drStock["TotalCost"]);
        //            }
        //            else
        //            {
        //                stockConversionInDetail.InUnitCost = 0;
        //                stockConversionInDetail.InTotalCost = 0;
        //            }
        //            if (stockConversionInDetail.InPackageId != null)
        //            {
                       
        //                package = Package.GetByPackageId(Convert.ToInt32(stockConversionInDetail.InPackageId));
        //                stockConversionInDetail.InUnitOfMeasure = package.StockPackageType.ToString();
        //            }
        //            else
        //                stockConversionInDetail.InUnitOfMeasure = drStock["UnitOfMeasure"].ToString();

        //        }
        //        if (stockConversionInDetail.QuantityIn > 0)
        //        {
        //            stockConversionInDetail.Save();
        //            stockConversionInDetail.Reload();
        //        }
        //        string criteria = "StockId=" + stockConversionInDetail.InStockId.ToString();
        //        //stockInventory.WhereClause.StockId =Convert.ToInt32(wholesaleToRetail.StockId);
        //        if (stockConversionInDetail.InPackageId != null)
        //        {
        //            criteria += " AND PackageId=" + stockConversionInDetail.InPackageId.ToString();
        //        }
        //        else
        //            criteria += " AND PackageId IS NULL ";

        //        if (!Convert.IsDBNull((drStock["TagName"])))
        //        {
        //            criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
        //        }
        //        else
        //            criteria += " AND Tag IS NULL ";

        //        criteria += " AND  WarehouseId=" + WarehouseID;


        //        // stockInventory.WhereClause.MyTop = "TOP 100";
        //        stockInventoryList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

        //        //// stockInventory.WhereClause.MyTop = "TOP 100";
        //        //stockInventoryList = stockInventory.Find();
        //        if (stockInventoryList.Count > 0)
        //        {
        //            foreach (StockInventory item in stockInventoryList)
        //            {
        //                if (item.WarehouseId != Convert.ToInt32(WarehouseID))
        //                {
        //                    //item.Delete();
        //                }
        //            }
        //        }

        //        if (Globals.IsEnableInventory)
        //        {
        //            stockConversionInDetail.InInventoryId = stockInventory.Update(stockConversionInDetail, stock, stockConversionHeader, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], stockConversionInDetail.InPackageId, drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]));
        //            stockInventory = StockInventory.GetByInventoryId((int)stockConversionInDetail.InInventoryId);
        //            if (stock.IsItemTracked )
        //                Enterprise.Controls.Globals.SaveToItemTracking(stock, stockInventory,Convert.ToString(drStock["SerialNumbers"]), stockConversionHeader, stockConversionInDetail, session: new Session(), this.IsEditMode);


        //            if (stockConversionInDetail.InInventoryId == stockConversionInDetail.InventoryId)
        //            {
        //                throw new Exception("Same stock inventory ID# used in conversion. The converted stock maybe the same but different Unit of Measure (UoM). Please modify conversion for " + stock.Description);
        //            }
        //        }
        //        stockConversionInDetail.Save();
        //        stockConversionInDetail.Reload();
        //        stockInventory = null;
        //        stock = null;
        //        count++;
        //    }

        //}

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;

            focusedRow = dView.GetFocusedRow() as DataRowView;

            if (dView.GetRowCellValue(e.RowHandle, dView.Columns["OrderNumber"]) == null)
            {
                dView.SetRowCellValue(e.RowHandle, dView.Columns["OrderNumber"], dView.GetFocusedDataSourceRowIndex());
            }

            if (e.Value != null)
                switch (e.Column.FieldName)
                {
                    case "StockId":
                        {
                            DataRowView sdr = this.repositoryItemLookUpEditStock.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;
                            if (sdr != null)
                            {
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitOfMeasure"], sdr["UnitOfMeasure"]);
                                if (this.StockItem != null)
                                {
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], this.IssueTotalCost);

                                    Boolean IsNullPackage = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackageId"]));
                                    // Boolean IsNull = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"]));
                                    if (!IsNullPackage)
                                        dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"], this.IssueTotalCost);
                                    // colUnitCost.OptionsColumn.AllowEdit = false;
                                    // colPackedTotalCost.OptionsColumn.AllowEdit = false;
                                }
                            }
                        }
                        break;
                    case "InventoryId":
                        {
                            DataRowView sdr = this.repositoryItemLookUpEditStockInventory.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value)) as DataRowView;
                            if (sdr != null)
                            {
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitOfMeasure"], sdr["UnitOfMeasure"]);
                                if (this.StockItem != null)
                                {
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["StockId"], Convert.ToInt32(sdr["StockId"]));
                                    Package unitType = new Package();
                                    unitType = unitType.Load(Convert.ToInt32(sdr["PackageId"]));
                                    Stock stock = new Stock();
                                    stock = stock.Load(Convert.ToInt32(sdr["StockId"]));
                                    if (stock.PackageId == Convert.ToInt32(Convert.ToInt32(sdr["PackageId"])))
                                    {
                                        //this.colPackedQty.Visible = false;
                                        //this.colPackedUnitCost.Visible = false;
                                        //this.colPackedTotalCost.Visible = false;
                                        //this.colStockPackageType.Visible = false;
                                        //this.colPackageId.Visible = false;
                                        this.colStoreAsPacked.Visible = false;
                                        dView.SetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"], false);


                                        //this.colQuantity.Visible = true;
                                        //this.colUnitCost.Visible = true;
                                        //this.colTotalCost.Visible = true;
                                    }
                                    else
                                    {
                                        //this.colPackedQty.Visible = true;
                                        //this.colPackedUnitCost.Visible = true;
                                        //this.colPackedTotalCost.Visible = true;
                                        //this.colStockPackageType.Visible = true;
                                        //this.colPackageId.Visible = true;
                                        this.colStoreAsPacked.Visible = true;
                                        dView.SetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"], true);


                                        //this.colQuantity.Visible = false;
                                        //this.colUnitCost.Visible = false;
                                        //this.colTotalCost.Visible = false;
                                    }
                                    if (!Convert.IsDBNull(sdr["OnHand"]))
                                        dView.SetRowCellValue(e.RowHandle, dView.Columns["OnHand"], Convert.ToDecimal(sdr["OnHand"]));
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["PackageId"], Convert.ToInt32(sdr["PackageId"]));
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], this.StockItem.TotalCost);
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedQty"], this.StockItem.Quantity / unitType.NumberOfContents);

                                    decimal qty = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"]));
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"], this.StockItem.PackTotalCost);
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedUnitCost"], this.StockItem.PackTotalCost / qty);

                                    //colUnitCost.OptionsColumn.AllowEdit = false;
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["Quantity"], this.StockItem.Quantity);
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitCost"], this.StockItem.UnitCost);

                                }
                         
                            }
                        }
                        break;
                    case "StockPackageType":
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
                    case "PackageId":
                        {
                            //Int16 cellValue=dView.GetRowCellValue(e.RowHandle,dView.Columns["])
                        }
                        break;
                    case "UnitCost":
                        {
                            if (!Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"])))
                            {
                                Decimal cellValue = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"]));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                            }
                        }
                        break;
                    case "PackedQty":
                        {
                            if (!Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedUnitCost"])))
                            {
                                Decimal cellValue = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["colPackedUnitCost"]));
                                Package package = new Package();
                                package = package.Load(Convert.ToInt32(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackageId"])));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["Quantity"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * package.NumberOfContents));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"])) / Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"]))));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"])) * Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]))));
                            }
                            else
                            {
                                Boolean IsNull2 = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"]));
                                if (!IsNull2)
                                {

                                    Decimal cellValue = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["colPackedTotalCost"]));
                                    //Package package = new Package();
                                    //package = package.Load(Convert.ToInt32(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackageId"])));
                                    //dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                                    //dView.SetRowCellValue(e.RowHandle, dView.Columns["Quantity"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * package.NumberOfContents));
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedUnitCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"])) / Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"]))));
                                    //dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"])) * Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]))));
                                }

                            }
                        }
                        break;
                    case "PackedUnitCost":
                        {
                            Boolean IsNullPackage = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackageId"]));
                            Boolean IsNullPackQty = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"]));
                            if (!IsNullPackQty && !IsNullPackage)
                            {
                                Decimal cellValue = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"]));
                                Package package = new Package();
                                package = package.Load(Convert.ToInt32(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackageId"])));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["Quantity"], Math.Round(Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedQty"])) * Convert.ToDecimal(package.NumberOfContents)), 2));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackedTotalCost"])) / Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"]))));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"])) * Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]))));
                            }
                        }
                        break;
                    case "Quantity":
                        {
                            Boolean IsNullUnitCost = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]));
                            if (!IsNullUnitCost && this.StockItem == null)
                            {
                                Decimal cellValue = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]));
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                            }
                            else
                                if (this.StockItem != null)
                                if (Convert.ToDecimal(e.Value) > 0)
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["UnitCost"], Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["TotalCost"])) / Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        }
                        break;
                    case "SerialNumbers":
                        Boolean IsNull = Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["SerialNumbers"]));
                        if (!IsNull)
                        {
                            var value = dView.GetRowCellValue(e.RowHandle, dView.Columns["SerialNumbers"]);
                            FileStream fs = null;
                            bool IsXMLExist = false;
                            // string fileName = Application.UserAppDataPath + "\\SerialNumbers" + ".xml";

                            if (rootElement == null)
                                rootElement = xmlDoc.CreateElement(string.Empty, "SerialNumbers", string.Empty);
                            else
                            {
                                //fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                                //xmlDoc = new XmlDocument();
                                //xmlDoc.Load(fs);
                                //rootElement = xmlDoc.GetElementById("SerialNumbers");
                                ////fs.Close();
                                //IsXMLExist = true;
                            }

                            if (!Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])))
                            {
                                var poId = dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"]);
                                XmlElement level1 = null;

                                if (IsXMLExist)
                                {
                                    //level1 = xmlDoc.GetElementById("PurchaseOrder");
                                    ////level1.GetAttribute("PurchaseOrderStockId");
                                    //XmlNode match = xmlDoc.SelectSingleNode("/SerialNumbers/PurchaseOrder[@PurchaseOrderStockId='" + poId.ToString() + "']");
                                    //if (match != null)
                                    //{
                                    //    xmlDoc.DocumentElement.RemoveChild(match);// xmlDoc.DocumentElement.ChildNodes[1]);                                  
                                    //    FileStream WRITER = new FileStream(fileName, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
                                    //    xmlDoc.Save(WRITER);
                                    //    WRITER.Close();
                                    //}
                                }
                                // else
                                if (poElement == null)
                                {
                                    poElement = this.xmlDoc.CreateElement(string.Empty, "NonPOReceiving", string.Empty);
                                    //reportElement.SetAttribute("ProviderId", Convert.ToString(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])));
                                    rootElement.AppendChild(poElement);
                                }

                                if (level1 == null)
                                    level1 = this.xmlDoc.CreateElement(string.Empty, "PurchaseOrderDetails", string.Empty);
                                //   level1 = xmlDoc.GetElementById("PurchaseOrder");

                                level1.SetAttribute("PurchaseOrderStockId", Convert.ToString(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])));
                                level1.SetAttribute("Quantity", Convert.ToString(dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"])));
                                level1.SetAttribute("SerialNumbers", Convert.ToString(dView.GetRowCellValue(e.RowHandle, dView.Columns["SerialNumbers"])));
                                //level1.SetAttribute("UserId", Convert.ToString(dwEnrollNumber));
                                //level1.SetAttribute("Time", timeStr);
                                //level1.SetAttribute("Position", Convert.ToString(entryCount));
                                //level1.SetAttribute("IsAttendance", isAttendanceOnly.ToYesNoString());

                                poElement.AppendChild(level1);
                                rootElement.AppendChild(poElement);
                                xmlDoc.AppendChild(rootElement);
                                xmlDoc.Save(filename);
                            }

                        }
                        break;
                    case "ExpiryDate":                        
                        dView.SetRowCellValue(e.RowHandle, dView.Columns["TagName"], "Expiry Date: " + Convert.ToDateTime(dView.GetRowCellValue(e.RowHandle, dView.Columns["ExpiryDate"])).ToShortDateString());
                        break;
                    case "IsIncludeFreight":
                        if (!Convert.ToBoolean(dView.GetRowCellValue(e.RowHandle, dView.Columns["IsIncludeFreight"])))
                        {
                            dView.SetRowCellValue(e.RowHandle, dView.Columns["FreightIn"], 0);
                        }
                        break;

                }
            if (focusedRow != null)
            {
                bool isBundleMode = false;
                if (dView.GetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"]) == null)
                {
                    Globals.ComputeCost(ref focusedRow);
                }
                else
                {
                    isBundleMode = Convert.ToBoolean(dView.GetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"]));
                    Globals.ComputeCost(ref focusedRow, isBundleMode);
                }
                Globals.ComputePrice(ref focusedRow);
           }

        }

        public void DeleteXMLFile()
        {
            if (File.Exists(filename))
                File.Delete(filename);
        }

        public void SaveXMLDoc()
        {
            xmlDoc.AppendChild(rootElement);
            xmlDoc.Save(fs);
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
        private string strSQL;
        public void LoadRef()
        {

            strSQL = "SELECT " +
    McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription ";
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockViewbyDescription.LoadData(viewData);
            viewData = null;

            strSQL = "SELECT " +
     McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup WHERE  WarehouseId=" + WarehouseID;
            viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockInventoryLookup.LoadData(viewData);
            viewData = null;

            this.xpDataViewPackage1.LoadData();
            this.xpDataViewPackageType1.LoadData();

            // this.stockViewByDescriptionTableAdapter.Fill(this.enterpriseDataset.StockViewByDescription);
            //this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
            // this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
            // this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
            // this.repositoryItemLookUpEditPackage.DataSource = this.xpDataViewPackage1;
            //this.packageBindingSource.DataSource = this.xpDataViewPackage1;
            // this.repositoryItemLookUpEditPackageType.DataSource = this.xpDataViewPackageType1;

            this.colIsTaxIncluded.OptionsColumn.AllowEdit = true;
            this.colUnitCostIsTaxIncluded.OptionsColumn.AllowEdit = true;

        }

        public void LoadInventoryFromWarehouse(int warehouseId)
        {
            strSQL = "SELECT " +
  McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup where WarehouseId=" + warehouseId;
            SelectedData viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStockInventoryLookup.LoadData(viewData);
            viewData = null;
        }

        public void ImportCSV()
        {
            try
            {

                SplashScreenManager.ShowForm(typeof(Enterprise.Controls.Forms.WaitForm1));
                SplashScreenManager.Default.SendCommand(Enterprise.Controls.Forms.WaitForm1.WaitFormCommand.SetTypeToLine, null);
                SplashScreenManager.Default.SetWaitFormCaption("Importing Data ...");
                SplashScreenManager.Default.SetWaitFormDescription("Processing ...");

                TextFieldParser importFile;
                String[] currentRow;
                String[] fieldName;
                importFile = McREAD.Utilities.VBFunctions.GetCSVFile();
                fieldName = importFile.ReadFields();
                Int16 i = 0;
                while (!(importFile.EndOfData))
                {
                    currentRow = importFile.ReadFields();
                    DataRow dr;
                    i++;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                    dr[0] = i;
                    dr[1] = Convert.ToInt32(currentRow[0]);

                    stock = Stock.GetByStockId(Convert.ToInt32(dr[1]));
                    if (stock != null)
                        dr[6] = stock.UnitOfMeasure;
                    dr[11] = Convert.ToDecimal(currentRow[1]);
                    dr[12] = Convert.ToDecimal(currentRow[2]);
                    dr[13] = Convert.ToDecimal(dr[11]) * Convert.ToDecimal(dr[12]);
                    if (!Convert.IsDBNull(currentRow[3]))
                        dr[16] = Convert.ToDecimal(currentRow[3]);
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    SplashScreenManager.Default.SetWaitFormDescription("Import Data : " + stock.Description + " Entry : " + String.Format("{0:n0}", i));
                }
                this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

                importFile = null;
                fieldName = null;
                DevExpress.XtraSplashScreen.SplashScreenManager.CloseForm(false);

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void packageTypeBindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        public void LoadPOStockItems(int purchaseOrderId)
        {

            var po =  PurchaseOrder.GetByPurchaseOrderId(purchaseOrderId);
            PurchaseOrderIds = new List<int>();
            PurchaseOrderIds.Add(purchaseOrderId);

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.UnGroup();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;

            XmlDocument xmlDoc2 = null;
            bool IsXMLExist = false;
            string fileName = Application.UserAppDataPath + "\\SerialNumbers" + ".xml";
            if (poElement == null)
                poElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
            else
            {
                var match1 = xmlDoc.SelectSingleNode("/SerialNumbers/PurchaseOrder[@PurchaseOrderId='" + purchaseOrderId.ToString() + "']");
                if (match1 == null)
                {
                    poElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
                }
            }

            poElement.SetAttribute("PurchaseOrderId", Convert.ToString(purchaseOrderId));
            if (rootElement != null)
                rootElement.AppendChild(poElement);

            if (File.Exists(fileName))
            {
                // FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlDoc2 = new XmlDocument();
                xmlDoc2.Load(fileName);
                IsXMLExist = true;
            }

            this.AddKeyColumn();
            this.SourceXPOobjectName = "PurchaseOrderDetailForStock";

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPODetail) + " FROM PurchaseOrderDetailforStockView ";
            strSQL += " WHERE PurchaseOrderId=" + purchaseOrderId;

            this.xpDataViewPODetail.LoadData(new Session().ExecuteQuery(strSQL));
            if (IsNewEntry)
                this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (this.xpDataViewPODetail.Count > 0)
            {
                foreach (DataViewRecord drSource in this.xpDataViewPODetail)
                {
                    bool IsNotServed = true;
                    decimal qtyServed = 0;
                    decimal qtyOrdered = Convert.ToDecimal(drSource["Quantity"]);
                    if (!Convert.IsDBNull(drSource["QuantityServed"]))
                    {
                        qtyServed = Convert.ToDecimal(drSource["QuantityServed"]);

                        if (qtyServed >= qtyOrdered)
                            IsNotServed = false;
                    }

                    if (IsNotServed)
                    {
                        Stock poStock = null;
                        DataRow dr;
                        Package pack = new Package();
                        dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                        if (!Convert.IsDBNull(drSource["IsTaxIncluded"]))
                            dr["IsTaxIncluded"] = Convert.ToBoolean(drSource["IsTaxIncluded"]);

                        if (!Convert.IsDBNull(drSource["IsUnitCostTaxIncluded"]))
                            dr["UnitCostIsTaxIncluded"] = Convert.ToBoolean(drSource["IsUnitCostTaxIncluded"]);

                        if (colIsIncludeFreight.Visible || mcGridColumnIsFreight.Visible)
                            dr["IsIncludeFreight"] = true;

                        //dr["Primary_Key"] = drSource["PurchaseOrderStockId"];
                        dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];

                        //    if (!Convert.IsDBNull(drSource["UnitCostIsTaxIncluded"]))
                        // dr["UnitCostIsTaxIncluded"] = Convert.ToBoolean(drSource["UnitCostIsTaxIncluded"]);

                        if (!Convert.IsDBNull(drSource["PackageId"]))
                        {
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
                        var poStockId = drSource["StockId"];
                        if (Convert.ToInt32(poStockId) > 0)
                            poStock = Stock.GetByStockId(Convert.ToInt32(poStockId));
                        if (!Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                            dr["StockGenericDescriptionId"] = drSource["StockGenericDescriptionId"];
                        //   dr["Description"] = drSource["Description"];
                        if (poStock != null)
                        {
                            // if (!poStock.IsItemTracked)
                            //dr["Quantity"] = drSource["Quantity"];

                            dr["IsSerialized"] = poStock.IsItemTracked;
                            dr["Quantity"] = qtyOrdered - qtyServed;
                            dr["UnitOfMeasure"] = poStock.UnitOfMeasure;


                            if (poStock.IsItemTracked)
                            {
                                XmlNode match = null;
                                if (xmlDoc2 != null)
                                    match = xmlDoc2.SelectSingleNode("/SerialNumbers/PurchaseOrder/PurchaseOrderDetails[@PurchaseOrderStockId='" + dr["PurchaseOrderStockId"].ToString() + "']");
                                if (match != null)
                                {
                                    var sn = match.Attributes["SerialNumbers"].Value;
                                    string[] cnt = sn.Split(',');
                                    dr["SerialNumbers"] = sn;
                                    if (cnt.Length > 0)
                                        dr["Quantity"] = cnt.Length;
                                }
                            }
                            if (pack != null)
                            {
                                if (poStock.UnitOfMeasure.Trim().ToLower() == pack.StockPackageType.Trim().ToLower())
                                {
                                    if (!Convert.IsDBNull(drSource["PackedQty"]))
                                        dr["PackedQty"] = drSource["PackedQty"];
                                    // dr["Quantity"] = drSource["Quantity"];
                                    if (Convert.ToDecimal(drSource["UnitCost"]) > 0)
                                        dr["UnitCost"] = Convert.ToDecimal(drSource["UnitCost"]);
                                    if (Convert.ToDecimal(drSource["UnitCostTaxExcluded"]) > 0)
                                        dr["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource["UnitCostTaxExcluded"]);
                                    if (Convert.ToDecimal(drSource["UnitCostTaxIncluded"]) > 0)
                                        dr["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource["UnitCostTaxIncluded"]);
                                    if (Convert.ToDecimal(drSource["TotalCostTaxIncluded"]) > 0)
                                        dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                    //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                    //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];
                                    if (Convert.ToDecimal(drSource["UnitCostTax"]) > 0)
                                        dr["UnitCostTax"] = Convert.ToDecimal(drSource["UnitCostTax"]);

                                    if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                        dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                    if (!Convert.IsDBNull(drSource["TotalCost"]))
                                    {
                                        //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                        dr["TotalCost"] = drSource["TotalCost"];
                                    }
                                    if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                    {
                                        dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                        //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                    }
                                    if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                        dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);
                                    if (Convert.ToDecimal(drSource["VATAmount"]) > 0)
                                    {
                                        dr["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                        dr["IsTaxIncluded"] = true;
                                        // dr["UnitCostIsTaxIncluded"] = true;
                                        //dr["UnitCostIsTaxIncluded"] = drSource["IsUnitCostTaxIncluded"];
                                    }
                                    else
                                    {
                                        dr["IsTaxIncluded"] = false;
                                        dr["UnitCostIsTaxIncluded"] = false;// drSource["IsUnitCostTaxIncluded"];
                                    }
                                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                                    //{
                                    //    this.colStockPackageType.Visible = false;
                                    //    this.colPackedQty.Visible = false;
                                    //    this.colPackedUnitCost.Visible = false;
                                    //    this.colPackedTotalCost.Visible = false;
                                    //    this.colPackageId.Visible = true;
                                    //}
                                }
                                else
                                {
                                    if (!Convert.IsDBNull(drSource["PackedQty"]))
                                        dr["PackedQty"] = drSource["PackedQty"];
                                    // dr["Quantity"] = drSource["Quantity"];
                                    if (Convert.ToDecimal(drSource["PackedUnitCost"]) > 0)
                                        dr["PackedUnitCost"] = Convert.ToDecimal(drSource["PackedUnitCost"]);
                                    if (Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]) > 0)
                                        dr["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]);
                                    if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                        dr["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]);
                                    // if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                    //    dr["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedTotalCostTaxIncluded"]);
                                    //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                    //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];
                                    if (Convert.ToDecimal(drSource["PackedUnitCostTax"]) > 0)
                                        dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);

                                    if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                        dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                    if (!Convert.IsDBNull(drSource["TotalCost"]))
                                    {
                                        //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                        dr["TotalCost"] = drSource["TotalCost"];
                                    }
                                    if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                    {
                                        dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                        //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                    }
                                    if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                        dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);

                                    if (Convert.ToDecimal(drSource["VATAmount"]) > 0)
                                    {
                                        dr["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                        dr["IsTaxIncluded"] = true;
                                        if (!Convert.IsDBNull(dr["UnitCostIsTaxIncluded"]))
                                            dr["UnitCostIsTaxIncluded"] = Convert.ToBoolean(drSource["IsUnitCostTaxIncluded"]);

                                    }
                                    else
                                    {
                                        dr["IsTaxIncluded"] = false;
                                        dr["UnitCostIsTaxIncluded"] = false;
                                    }

                                    if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                                    {
                                        this.colStockPackageType.Visible = true;
                                        this.colPackedQty.Visible = true;
                                        this.colPackedUnitCost.Visible = true;
                                        this.colPackedTotalCost.Visible = true;
                                        this.colPackageId.Visible = true;
                                    }
                                }

                            }
                            else
                            {
                                dr["UnitOfMeasure"] = poStock.UnitOfMeasure;
                                if (!Convert.IsDBNull(drSource["UnitCost"]))
                                    dr["UnitCost"] = drSource["UnitCost"];
                                if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                    dr["TotalCostTaxIncluded"] = drSource["TotalCostTaxIncluded"];
                                if (!Convert.IsDBNull(drSource["UnitCostTaxIncluded"]))
                                    dr["UnitCostTaxIncluded"] = drSource["UnitCostTaxIncluded"];
                                if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                    dr["TotalCostTaxIncluded"] = drSource["TotalCostTaxIncluded"];
                                if (!Convert.IsDBNull(drSource["Quantity"]))
                                    dr["TotalCost"] = Convert.ToDecimal(drSource["UnitCost"]) * Convert.ToDecimal(drSource["Quantity"]);

                            }

                        }

                        if (!Convert.IsDBNull(drSource["PackedQty"]))
                        {
                            dr["PackedQty"] = drSource["PackedQty"];
                            if (Convert.ToInt32(drSource["PackedQty"]) > 0)
                            {
                                IsBundleMode = true;
                                BundleMode(IsBundleMode);
                            }
                        }

                        if (!Convert.IsDBNull(drSource["PackedUnitCost"]))
                            dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                        if (!Convert.IsDBNull(drSource["PackedTotalCost"]))
                            dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                        if (!Convert.IsDBNull(drSource["PurchaseOrderStockId"]))
                            dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                        if (!Convert.IsDBNull(drSource["PurchaseOrderId"]))
                            dr["PurchaseOrderId"] = drSource["PurchaseOrderId"];
                        if (!Convert.IsDBNull(drSource["DeliveryPlace"]))
                            dr["DeliveryPlace"] = drSource["DeliveryPlace"];

                        if (IsBundleMode)
                        {
                            if (!Convert.IsDBNull(dr["Quantity"]))
                                if (Convert.ToDecimal(dr["Quantity"]) > 0)
                                    dr["UnitCost"] = Convert.ToDecimal(drSource["PackedUnitCost"]) / Convert.ToDecimal(pack.NumberOfContents);
                            Globals.ComputeCost(ref dr, IsBundleMode: true);

                        }
                        else
                        {
                            Globals.ComputeCost(ref dr);
                        }

                        // dr["ProviderId"] = drSource["ProviderId"];
                        if (poStock.IsDerivedStock)
                        {
                            dr["IsDerivedStock"] = true;
                            Formulation formulation = Formulation.GetByStockId(poStock.StockId);
                            if (formulation != null)
                            {
                                dr["FormulationId"] = formulation.FormulationId;

                                XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulation.FormulationId);

                                foreach (FormulationDetail item in formulationDetails)
                                {
                                    var dr2 = this.enterpriseDataset.StockTransactionDetail1.NewRow();
                                    Stock stock = Stock.GetByStockId(item.StockId);

                                    dr2["OrderNumber"] = dr["OrderNumber"];
                                    dr2["FormulationId"] = item.FormulationId;
                                    dr2["FormulationDetailId"] = item.FormulationDetailId;
                                    if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
                                        dr2["PurchaseOrderStockId"] = dr["PurchaseOrderStockId"];
                                    if (!Convert.IsDBNull(dr["PurchaseOrderId"]))
                                        dr2["PurchaseOrderId"] = dr["PurchaseOrderId"];

                                    if (colIsIncludeFreight.Visible || mcGridColumnIsFreight.Visible)
                                        dr2["IsIncludeFreight"] = true;

                                    dr2["IsSerialized"] = stock.IsItemTracked;
                                    dr2["Quantity"] = qtyOrdered - qtyServed;
                                    dr2["UnitOfMeasure"] = stock.UnitOfMeasure;

                                    dr2["PackageId"] = stock.PackageId;

                                    dr2["StockId"] = item.StockId;

                                    pack = Package.GetByPackageId(Convert.ToInt32(stock.PackageId));
                                    if (pack != null)
                                    {
                                        dr2["StockPackageType"] = pack.StockPackageType;

                                        if (poStock.UnitOfMeasure.Trim().ToLower() == pack.StockPackageType.Trim().ToLower())
                                        {
                                            if (!Convert.IsDBNull(drSource["PackedQty"]))
                                                dr2["PackedQty"] = drSource["PackedQty"];
                                            // dr["Quantity"] = drSource["Quantity"];
                                            //if (Convert.ToDecimal(drSource["UnitCost"]) > 0)
                                            //    dr2["UnitCost"] = Convert.ToDecimal(drSource["UnitCost"]);
                                            //if (Convert.ToDecimal(drSource["UnitCostTaxExcluded"]) > 0)
                                            //    dr2["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource["UnitCostTaxExcluded"]);
                                            //if (Convert.ToDecimal(drSource["UnitCostTaxIncluded"]) > 0)
                                            //    dr2["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource["UnitCostTaxIncluded"]);
                                            //if (Convert.ToDecimal(drSource["TotalCostTaxIncluded"]) > 0)
                                            //    dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                            //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                            //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];
                                            //if (Convert.ToDecimal(drSource["UnitCostTax"]) > 0)
                                            //    dr2["UnitCostTax"] = Convert.ToDecimal(drSource["UnitCostTax"]);

                                            //if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                            //    dr2["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                            //if (!Convert.IsDBNull(drSource["TotalCost"]))
                                            //{
                                            //    //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                            //    dr2["TotalCost"] = drSource["TotalCost"];
                                            //}
                                            //if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                            //{
                                            //    dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                            //    //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                            //}
                                            //if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                            //    dr2["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);
                                            //if (Convert.ToDecimal(drSource["VATAmount"]) > 0)
                                            //{
                                            //    dr2["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                            //    dr2["IsTaxIncluded"] = true;
                                            //    dr2["UnitCostIsTaxIncluded"] = true;
                                            //}
                                            //else
                                            //    dr2["IsTaxIncluded"] = false;

                                        }
                                        else
                                        {
                                            if (!Convert.IsDBNull(drSource["PackedQty"]))
                                                dr2["PackedQty"] = drSource["PackedQty"];
                                            // dr["Quantity"] = drSource["Quantity"];
                                            //if (Convert.ToDecimal(drSource["PackedUnitCost"]) > 0)
                                            //    dr2["PackedUnitCost"] = Convert.ToDecimal(drSource["PackedUnitCost"]);
                                            //if (Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]) > 0)
                                            //    dr2["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]);
                                            //if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                            //    dr2["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]);
                                            // if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                            //    dr["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedTotalCostTaxIncluded"]);
                                            //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                            //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];

                                            // if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                            //if (Convert.ToDecimal(drSource["PackedUnitCostTax"]) > 0)
                                            //     dr2["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                            // if (!Convert.IsDBNull(drSource["TotalCost"]))
                                            // {
                                            //     //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                            //     dr2["TotalCost"] = drSource["TotalCost"];
                                            // }
                                            // if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                            // {
                                            //     dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                            //     //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                            // }
                                            // if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                            //     dr2["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);
                                            //if (Convert.ToDecimal(drSource["VATAmount"]) > 0)
                                            //{
                                            //    // dr2["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                            //    dr2["IsTaxIncluded"] = true;
                                            //    dr2["UnitCostIsTaxIncluded"] = drSource["IsUnitCostTaxIncluded"];
                                            //}
                                            //else
                                            //{
                                            //    dr2["IsTaxIncluded"] = false;
                                            //    dr2["UnitCostIsTaxIncluded"] = false;
                                            //}
                                        }
                                    }

                                    dr2["Description"] = stock.Description;

                                    if (!Convert.IsDBNull(drSource["IsTaxIncluded"]))
                                        dr2["IsTaxIncluded"] = Convert.ToBoolean(drSource["IsTaxIncluded"]);

                                    if (!Convert.IsDBNull(drSource["IsUnitCostTaxIncluded"]))
                                        dr2["UnitCostIsTaxIncluded"] = Convert.ToBoolean(drSource["IsUnitCostTaxIncluded"]);


                                    if (IsBundleMode)
                                    {
                                        if (Convert.ToDecimal(dr2["Quantity"]) > 0)
                                            dr2["UnitCost"] = Convert.ToDecimal(drSource["PackedUnitCost"]) / Convert.ToDecimal(pack.NumberOfContents);
                                        Globals.ComputeCost(ref dr2, IsBundleMode: true);

                                    }
                                    else
                                    {
                                        Globals.ComputeCost(ref dr2);
                                    }
                                    this.enterpriseDataset.StockTransactionDetail1.Rows.Add(dr2);

                                }
                            }
                        }
                        else
                        {
                            dr["IsDerivedStock"] = false;

                        }

                        var costCenterType = drSource["CostCenterId"];
                        var typ = drSource["PurchaseRequestBranchId"];
                        var typV = drSource["PrepaymentVoucherId"];
                        var typPd = drSource["PrepaymentDocumentIds"];
                        var typPRDtlId = drSource["PurchaseRequestDetailId"];

                        if (typ != null)
                            dr["PurchaseRequestBranchId"] = drSource["PurchaseRequestBranchId"];
                        //    if (!Convert.IsDBNull(drSource["IsPurchaseRequestBranchPaid"]))
                        //        dr["IsPurchaseRequestBranchPaid"] = drSource["IsPurchaseRequestBranchPaid"];

                        if (typV != null)
                        {
                            dr["VoucherId"] = drSource["PrepaymentVoucherId"];

                            var ppvoucher = VoucherHeader.GetByVoucherId(Convert.ToInt32(drSource["PrepaymentVoucherId"]));
                            if (ppvoucher != null)
                                dr["PrepaymentDocumentIds"] = ppvoucher.DocumentId.ToString();

                        }
                        if (typPRDtlId != null)
                            dr["PurchaseRequestDetailId"] = drSource["PurchaseRequestDetailId"];

                        if (costCenterType != null)
                            if (!Convert.IsDBNull(drSource["CostCenterId"]))
                                dr["CostCenterId"] = drSource["CostCenterId"];

                        if (typPd != null)
                            dr["PrepaymentDocumentIds"] = drSource["PrepaymentDocumentIds"];

                        this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    }

                }

                var ppDocCount = enterpriseDataset.StockTransactionDetail.AsEnumerable()
     .Count(row => !Convert.IsDBNull(row.Field<string>("PrepaymentDocumentIds")));

                if (ppDocCount == 0)
                {
                    foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
                    {
                        //dr["PrepaymentDocumentIds"] = string
                    }

                }



                this.enterpriseDataset.AcceptChanges();

            }
            if (fs != null)
                fs.Close();
        }


        public void ChangeReferencePONumber(int purchaseOrderId)
        {
            PurchaseOrderIds = new List<int>();
            PurchaseOrderIds.Add(purchaseOrderId);

            //this.gridView1.GroupSummary.Clear();
            //this.colPurchaseOrderId.UnGroup();
            //this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;



            XmlDocument xmlDoc2 = null;
            bool IsXMLExist = false;
            string fileName = Application.UserAppDataPath + "\\SerialNumbers" + ".xml";

            if (poElement == null)
                poElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
            else
            {
                var match1 = xmlDoc.SelectSingleNode("/SerialNumbers/PurchaseOrder[@PurchaseOrderId='" + purchaseOrderId.ToString() + "']");
                if (match1 == null)
                {
                    poElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
                }
            }

            poElement.SetAttribute("PurchaseOrderId", Convert.ToString(purchaseOrderId));
            if (rootElement != null)
                rootElement.AppendChild(poElement);

            if (File.Exists(fileName))
            {
                // FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlDoc2 = new XmlDocument();
                xmlDoc2.Load(fileName);
                IsXMLExist = true;
            }
            var isPOChanged = this.enterpriseDataset.StockTransactionDetail.Columns["IsPOChanged"];

            this.AddColumn("OldPurchaseOrderStockId", typeof(int));
            this.AddColumn("OldPurchaseOrderId", typeof(int));
            this.AddColumn("IsPOChanged", typeof(bool));
            var isPOChangd = this.enterpriseDataset.StockTransactionDetail.Columns["IsPOChanged"];

            // this.SourceXPOobjectName = "PurchaseOrderDetailForStock";

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPODetail) + " FROM PurchaseOrderDetailforStockView ";
            strSQL += " WHERE PurchaseOrderId=" + purchaseOrderId;

            this.xpDataViewPODetail.LoadData(new Session().ExecuteQuery(strSQL));

            if (IsNewEntry)
                this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (this.xpDataViewPODetail.Count > 0)
            {
                foreach (DataViewRecord drSource in this.xpDataViewPODetail)
                {
                    if (this.xpDataViewPODetail.Count == 1)
                        foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
                        {
                            if (!Convert.IsDBNull(drSource["PurchaseOrderStockId"]))
                            {
                                if (drSource["StockId"].Equals(dr["StockId"]))
                                {

                                    int po1 = Convert.ToInt32(drSource["PurchaseOrderId"]);
                                    int po2 = Convert.ToInt32(dr["PurchaseOrderId"]);
                                    if (!po1.Equals(po2))
                                    {
                                        dr["OldPurchaseOrderStockId"] = dr["PurchaseOrderStockId"];
                                        dr["OldPurchaseOrderId"] = dr["PurchaseOrderId"];
                                        dr["PurchaseOrderId"] = drSource["PurchaseOrderId"];
                                        dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                        dr["IsPOChanged"] = true;
                                        dr["IsModified"] = true;
                                        OldPurchaseOrdersList.Add(Convert.ToInt32(dr["OldPurchaseOrderId"]));
                                    }
                                }
                            }

                        }
                    else
                    {
                        if (Convert.ToDecimal(this.colTotalCostTaxIncluded.SummaryItem.SummaryValue) == Convert.ToDecimal(drSource["TotalCostTaxIncluded"]))
                        {
                            foreach (DataRow dr2 in enterpriseDataset.StockTransactionDetail.Rows)
                            {
                                if (!Convert.IsDBNull(drSource["PurchaseOrderStockId"]))
                                {
                                    if (drSource["StockId"].Equals(dr2["StockId"]))
                                    {

                                        int po1 = Convert.ToInt32(drSource["PurchaseOrderId"]);
                                        int po2 = Convert.ToInt32(dr2["PurchaseOrderId"]);
                                        if (!po1.Equals(po2))
                                        {
                                            dr2["OldPurchaseOrderStockId"] = dr2["PurchaseOrderStockId"];
                                            dr2["OldPurchaseOrderId"] = dr2["PurchaseOrderId"];
                                            dr2["PurchaseOrderId"] = drSource["PurchaseOrderId"];
                                            dr2["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                            dr2["IsPOChanged"] = true;
                                            dr2["IsModified"] = true;
                                            OldPurchaseOrdersList.Add(Convert.ToInt32(dr2["OldPurchaseOrderId"]));
                                        }

                                    }
                                }

                            }

                        }

                    }

                }

                this.enterpriseDataset.AcceptChanges();

            }

            if (fs != null)
                fs.Close();
        }

        public List<int> PurchaseOrderIds
        {
            get;
            set;
        }

        public void LoadPO_Items(int[] poItems)
        {
            XmlDocument xmlDoc2 = null;
            bool IsXMLExist = false;
            string fileName = Application.UserAppDataPath + "\\SerialNumbers" + ".xml";

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.Group();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways;

            GridGroupSummaryItem ggsiTotalCostTaxIncluded;
            GridGroupSummaryItem ggsiTotalCost;
            GridGroupSummaryItem ggsiVAT_InputAmount;

            ggsiTotalCost = new GridGroupSummaryItem();
            ggsiTotalCost.SummaryType = SummaryItemType.Sum;
            ggsiTotalCost.FieldName = "TotalCost";
            ggsiTotalCost.DisplayFormat = "{0:n2}";
            ggsiTotalCost.ShowInGroupColumnFooter = colTotalCost;
            this.gridView1.GroupSummary.Add(ggsiTotalCost);

            ggsiTotalCostTaxIncluded = new GridGroupSummaryItem();
            ggsiTotalCostTaxIncluded.SummaryType = SummaryItemType.Sum;
            ggsiTotalCostTaxIncluded.FieldName = "TotalCostTaxIncluded";
            ggsiTotalCostTaxIncluded.DisplayFormat = "{0:n2}";
            ggsiTotalCost.ShowInGroupColumnFooter = colTotalCostTaxIncluded;

            this.gridView1.GroupSummary.Add(ggsiTotalCostTaxIncluded);

            ggsiVAT_InputAmount = new GridGroupSummaryItem();
            ggsiVAT_InputAmount.SummaryType = SummaryItemType.Sum;
            ggsiVAT_InputAmount.FieldName = "VAT_InputAmount";
            ggsiVAT_InputAmount.DisplayFormat = "{0:n2}";
            ggsiTotalCost.ShowInGroupColumnFooter = colVAT_InputAmount;

            this.gridView1.GroupSummary.Add(ggsiVAT_InputAmount);

            if (poItems.Length > 0)
            {
                PurchaseOrderIds = new List<int>();
                foreach (int poItemId in poItems)
                {
                    //if (reportElement == null)
                    //    reportElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
                    //else
                    //{
                    //    var match1 = xmlDoc.SelectSingleNode("/SerialNumbers/PurchaseOrder[@PurchaseOrderId='" + purchaseOrderId.ToString() + "']");
                    //    if (match1 == null)
                    //    {
                    //        reportElement = xmlDoc.CreateElement(string.Empty, "PurchaseOrder", string.Empty);
                    //    }
                    //}

                    ////  reportElement.SetAttribute("PurchaseOrderId", Convert.ToString(purchaseOrderId));
                    //if (rootElement != null)
                    //    rootElement.AppendChild(reportElement);

                    //if (File.Exists(fileName))
                    //{
                    //    // FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    //    xmlDoc2 = new XmlDocument();
                    //    xmlDoc2.Load(fileName);
                    //    IsXMLExist = true;
                    //}

                    PurchaseOrderDetailForStock drSource = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItemId);
                    bool IsNotServed = true;
                    decimal qtyServed = 0;
                    decimal qtyOrdered = Convert.ToDecimal(drSource.Quantity);

                    if (!Convert.IsDBNull(drSource.QuantityServed))
                    {
                        qtyServed = Convert.ToDecimal(drSource.QuantityServed);

                        ICollection<StockReceiptDetailView> rcpts = StockReceiptDetailView.GetByPurchaseOrderStockId(drSource.PurchaseOrderStockId);
                        if (qtyServed < qtyOrdered)
                        {
                            if (rcpts != null)
                            {
                                foreach (StockReceiptDetailView rcptDtl in rcpts)
                                {
                                    MessageBox.Show(rcptDtl.Description + ", " + rcptDtl.QuantityIn.ToString("N1") + " " + rcptDtl.UnitOfMeasure + " Received on " + rcptDtl.TransactionDate.ToShortDateString() + " with " + rcptDtl.DocNo + " Ref: " + rcptDtl.ReferenceDoc);
                                }
                            }
                            if (qtyServed >= qtyOrdered)
                                IsNotServed = false;
                        }

                    }


                    if (IsNotServed)
                    {
                        Stock poStock = null;
                        DataRow dr;
                        Package pack = new Package();
                        dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                        if (colIsIncludeFreight.Visible)
                            dr["IsIncludeFreight"] = true;

                        // dr["Primary_Key"] = drSource.PurchaseOrderStockId;
                        dr["PurchaseOrderStockId"] = drSource.PurchaseOrderStockId;



                        if (drSource.PackageId > 0)
                        {
                            pack = pack.Load(Convert.ToInt32(drSource.PackageId));
                            if (pack != null)
                            {
                                dr["StockPackageType"] = pack.StockPackageType;

                                dr["PackageId"] = pack.PackageId;
                            }
                        }

                        dr["StockId"] = drSource.StockId;
                        var poStockId = drSource.StockId;
                        if (Convert.ToInt32(poStockId) > 0)
                            poStock = Stock.GetByStockId(Convert.ToInt32(poStockId));

                        if (drSource.StockId > 0 && drSource.StockGenericDescriptionId > 0)
                        {
                            //  var genericDesc = StockGenericDescription.GetByStockGenericId(drSource.StockGenericDescriptionId);
                            //  dr["Description"] = genericDesc.StockGenericDescription;
                        }
                        else
                            if (poStock != null)
                            dr["Description"] = poStock.Description;


                        //   if (drSource.StockGenericDescriptionId!=null)
                        //  dr["StockGenericDescriptionId"] = drSource.StockGenericDescriptionId)
                        //   dr["Description"] = drSource.Description)
                        if (poStock != null)
                        {
                            // if (!poStock.IsItemTracked)
                            //dr["Quantity"] = drSource.Quantity)
                            dr["Description"] = poStock.Description;
                            dr["IsSerialized"] = poStock.IsItemTracked;
                            dr["Quantity"] = qtyOrdered - qtyServed;
                            dr["UnitOfMeasure"] = poStock.UnitOfMeasure;

                            if (poStock.IsItemTracked)
                            {
                                XmlNode match = null;
                                if (xmlDoc2 != null)
                                    match = xmlDoc2.SelectSingleNode("/SerialNumbers/PurchaseOrder/PurchaseOrderDetails[@PurchaseOrderStockId='" + dr["PurchaseOrderStockId"].ToString() + "']");
                                if (match != null)
                                {
                                    var sn = match.Attributes["SerialNumbers"].Value;
                                    string[] cnt = sn.Split(',');
                                    dr["SerialNumbers"] = sn;
                                    if (cnt.Length > 0)
                                        dr["Quantity"] = cnt.Length;
                                }
                            }
                            if (pack != null)

                            {
                                if (pack.StockPackageType != null)
                                {
                                    if (poStock.UnitOfMeasure.Trim().ToLower() == pack.StockPackageType.Trim().ToLower())
                                    {
                                        if (drSource.PackedQty > 0)
                                            dr["PackedQty"] = drSource.PackedQty;
                                        // dr["Quantity"] = drSource.Quantity)
                                        if (Convert.ToDecimal(drSource.UnitCost) > 0)
                                            dr["UnitCost"] = Convert.ToDecimal(drSource.UnitCost);
                                        if (Convert.ToDecimal(drSource.UnitCostTaxExcluded) > 0)
                                            dr["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource.UnitCostTaxExcluded);
                                        if (Convert.ToDecimal(drSource.UnitCostTaxIncluded) > 0)
                                            dr["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource.UnitCostTaxIncluded);
                                        if (Convert.ToDecimal(drSource.TotalCostTaxIncluded) > 0)
                                            dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                                        //  dr["PackedUnitCost"] = drSource.PackedUnitCostTaxIncluded)
                                        //   dr["PackedTotalCost"] = drSource.PackedTotalCostTaxIncluded)
                                        if (Convert.ToDecimal(drSource.UnitCostTax) > 0)
                                            dr["UnitCostTax"] = Convert.ToDecimal(drSource.UnitCostTax);

                                        if (!Convert.IsDBNull(drSource.PackedUnitCostTax))
                                            dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource.PackedUnitCostTax);
                                        if (!Convert.IsDBNull(drSource.TotalCost))
                                        {
                                            //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                                            dr["TotalCost"] = drSource.TotalCost;
                                        }
                                        if (!Convert.IsDBNull(drSource.TotalCostTaxIncluded))
                                        {
                                            dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                                            //dr["TotalCost"] = drSource.TotalCostTaxIncluded)
                                        }
                                        if (!Convert.IsDBNull(drSource.TotalCostTaxExcluded))
                                            dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource.TotalCostTaxExcluded);
                                        if (Convert.ToDecimal(drSource.VATAmount) > 0)
                                        {
                                            dr["VAT_InputAmount"] = Convert.ToDecimal(drSource.VATAmount);
                                            dr["IsTaxIncluded"] = true;
                                            dr["UnitCostIsTaxIncluded"] = true;
                                        }
                                        else
                                            dr["IsTaxIncluded"] = false;
                                        //if (Convert.ToDecimal(drSource.PackedQty) > 0)
                                        //{
                                        //    this.colStockPackageType.Visible = false;
                                        //    this.colPackedQty.Visible = false;
                                        //    this.colPackedUnitCost.Visible = false;
                                        //    this.colPackedTotalCost.Visible = false;
                                        //    this.colPackageId.Visible = true;
                                        //}
                                    }
                                    else
                                    {
                                        if (!Convert.IsDBNull(drSource.PackedQty))
                                            dr["PackedQty"] = drSource.PackedQty;
                                        // dr["Quantity"] = drSource.Quantity)
                                        if (Convert.ToDecimal(drSource.PackedUnitCost) > 0)
                                            dr["PackedUnitCost"] = Convert.ToDecimal(drSource.PackedUnitCost);
                                        if (Convert.ToDecimal(drSource.PackedUnitCostTaxExcluded) > 0)
                                            dr["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(drSource.PackedUnitCostTaxExcluded);
                                        if (Convert.ToDecimal(drSource.PackedUnitCostTaxIncluded) > 0)
                                            dr["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(drSource.PackedUnitCostTaxIncluded);
                                        // if (Convert.ToDecimal(drSource.PackedUnitCostTaxIncluded) > 0)
                                        //    dr["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(drSource.PackedTotalCostTaxIncluded);
                                        //  dr["PackedUnitCost"] = drSource.PackedUnitCostTaxIncluded)
                                        //   dr["PackedTotalCost"] = drSource.PackedTotalCostTaxIncluded)
                                        if (Convert.ToDecimal(drSource.PackedUnitCostTax) > 0)
                                            dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource.PackedUnitCostTax);

                                        if (!Convert.IsDBNull(drSource.PackedUnitCostTax))
                                            dr["PackedUnitCostTax"] = Convert.ToDecimal(drSource.PackedUnitCostTax);
                                        if (!Convert.IsDBNull(drSource.TotalCost))
                                        {
                                            //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                                            dr["TotalCost"] = drSource.TotalCost;
                                        }
                                        if (!Convert.IsDBNull(drSource.TotalCostTaxIncluded))
                                        {
                                            dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                                            //dr["TotalCost"] = drSource.TotalCostTaxIncluded)
                                        }
                                        if (!Convert.IsDBNull(drSource.TotalCostTaxExcluded))
                                            dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource.TotalCostTaxExcluded);
                                        if (Convert.ToDecimal(drSource.VATAmount) > 0)
                                        {
                                            dr["VAT_InputAmount"] = Convert.ToDecimal(drSource.VATAmount);
                                            dr["IsTaxIncluded"] = true;
                                        }
                                        else
                                            dr["IsTaxIncluded"] = false;

                                        if (Convert.ToDecimal(drSource.PackedQty) > 0)
                                        {
                                            this.colStockPackageType.Visible = true;
                                            this.colPackedQty.Visible = true;
                                            this.colPackedUnitCost.Visible = true;
                                            this.colPackedTotalCost.Visible = true;
                                            this.colPackageId.Visible = true;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                dr["UnitOfMeasure"] = poStock.UnitOfMeasure;
                                if (!Convert.IsDBNull(drSource.UnitCost))
                                    dr["UnitCost"] = drSource.UnitCost;
                                if (!Convert.IsDBNull(drSource.TotalCostTaxIncluded))
                                    dr["TotalCostTaxIncluded"] = drSource.TotalCostTaxIncluded;
                                if (!Convert.IsDBNull(drSource.UnitCostTaxIncluded))
                                    dr["UnitCostTaxIncluded"] = drSource.UnitCostTaxIncluded;
                                if (!Convert.IsDBNull(drSource.TotalCostTaxIncluded))
                                    dr["TotalCostTaxIncluded"] = drSource.TotalCostTaxIncluded;
                            }

                            // dr["ProviderId"] = drSource["ProviderId"];
                            if (poStock.IsDerivedStock)
                            {
                                Formulation formulation = Formulation.GetByStockId(poStock.StockId);
                                if (formulation != null)
                                {
                                    dr["FormulationId"] = formulation.FormulationId;

                                    XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulation.FormulationId);

                                    foreach (FormulationDetail item in formulationDetails)
                                    {
                                        var dr2 = this.enterpriseDataset.StockTransactionDetail1.NewRow();
                                        Stock stock = Stock.GetByStockId(item.StockId);

                                        dr2["OrderNumber"] = dr["OrderNumber"];
                                        dr2["FormulationId"] = item.FormulationId;
                                        dr2["FormulationDetailId"] = item.FormulationDetailId;
                                        if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
                                            dr["PurchaseOrderStockId"] = dr["PurchaseOrderStockId"];
                                        if (!Convert.IsDBNull(dr["PurchaseOrderId"]))
                                            dr["PurchaseOrderId"] = dr["PurchaseOrderId"];

                                        dr2["IsSerialized"] = stock.IsItemTracked;
                                        dr2["Quantity"] = qtyOrdered - qtyServed;
                                        dr2["UnitOfMeasure"] = stock.UnitOfMeasure;

                                        dr2["PackageId"] = stock.PackageId;

                                        dr2["StockId"] = item.StockId;

                                        pack = Package.GetByPackageId(Convert.ToInt32(stock.PackageId));

                                        if (pack != null)
                                        {
                                            dr2["StockPackageType"] = pack.StockPackageType;

                                            if (poStock.UnitOfMeasure.Trim().ToLower() == pack.StockPackageType.Trim().ToLower())
                                            {
                                                if (!Convert.IsDBNull(drSource.PackedQty))
                                                    dr2["PackedQty"] = drSource.PackedQty;
                                                // dr["Quantity"] = drSource["Quantity"];
                                                //if (Convert.ToDecimal(drSource["UnitCost"]) > 0)
                                                //    dr2["UnitCost"] = Convert.ToDecimal(drSource["UnitCost"]);
                                                //if (Convert.ToDecimal(drSource["UnitCostTaxExcluded"]) > 0)
                                                //    dr2["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource["UnitCostTaxExcluded"]);
                                                //if (Convert.ToDecimal(drSource["UnitCostTaxIncluded"]) > 0)
                                                //    dr2["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource["UnitCostTaxIncluded"]);
                                                //if (Convert.ToDecimal(drSource["TotalCostTaxIncluded"]) > 0)
                                                //    dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                                //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                                //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];
                                                //if (Convert.ToDecimal(drSource["UnitCostTax"]) > 0)
                                                //    dr2["UnitCostTax"] = Convert.ToDecimal(drSource["UnitCostTax"]);

                                                //if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                                //    dr2["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                                //if (!Convert.IsDBNull(drSource["TotalCost"]))
                                                //{
                                                //    //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                                //    dr2["TotalCost"] = drSource["TotalCost"];
                                                //}
                                                //if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                                //{
                                                //    dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                                //    //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                                //}
                                                //if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                                //    dr2["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);
                                                //if (Convert.ToDecimal(drSource["VATAmount"]) > 0)
                                                //{
                                                //    dr2["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                                //    dr2["IsTaxIncluded"] = true;
                                                //    dr2["UnitCostIsTaxIncluded"] = true;
                                                //}
                                                //else
                                                //    dr2["IsTaxIncluded"] = false;

                                            }
                                            else
                                            {
                                                if (!Convert.IsDBNull(drSource.PackedQty))
                                                    dr2["PackedQty"] = drSource.PackedQty;
                                                // dr["Quantity"] = drSource["Quantity"];
                                                //if (Convert.ToDecimal(drSource["PackedUnitCost"]) > 0)
                                                //    dr2["PackedUnitCost"] = Convert.ToDecimal(drSource["PackedUnitCost"]);
                                                //if (Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]) > 0)
                                                //    dr2["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxExcluded"]);
                                                //if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                                //    dr2["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]);
                                                // if (Convert.ToDecimal(drSource["PackedUnitCostTaxIncluded"]) > 0)
                                                //    dr["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(drSource["PackedTotalCostTaxIncluded"]);
                                                //  dr["PackedUnitCost"] = drSource["PackedUnitCostTaxIncluded"];
                                                //   dr["PackedTotalCost"] = drSource["PackedTotalCostTaxIncluded"];

                                                // if (!Convert.IsDBNull(drSource["PackedUnitCostTax"]))
                                                //if (Convert.ToDecimal(drSource["PackedUnitCostTax"]) > 0)
                                                //     dr2["PackedUnitCostTax"] = Convert.ToDecimal(drSource["PackedUnitCostTax"]);
                                                // if (!Convert.IsDBNull(drSource["TotalCost"]))
                                                // {
                                                //     //dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                                //     dr2["TotalCost"] = drSource["TotalCost"];
                                                // }
                                                // if (!Convert.IsDBNull(drSource["TotalCostTaxIncluded"]))
                                                // {
                                                //     dr2["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource["TotalCostTaxIncluded"]);
                                                //     //dr["TotalCost"] = drSource["TotalCostTaxIncluded"];
                                                // }
                                                // if (!Convert.IsDBNull(drSource["TotalCostTaxExcluded"]))
                                                //     dr2["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource["TotalCostTaxExcluded"]);
                                                if (Convert.ToDecimal(drSource.VATAmount) > 0)
                                                {
                                                    // dr2["VAT_InputAmount"] = Convert.ToDecimal(drSource["VATAmount"]);
                                                    dr2["IsTaxIncluded"] = true;
                                                    dr2["UnitCostIsTaxIncluded"] = drSource.IsUnitCostTaxIncluded;
                                                }
                                                else
                                                {
                                                    dr2["IsTaxIncluded"] = false;
                                                    dr2["UnitCostIsTaxIncluded"] = false;
                                                }
                                            }
                                        }

                                        dr2["Description"] = stock.Description;


                                        var typ = drSource.PurchaseRequestBranchId;
                                        var typV = drSource.PrepaymentVoucherId;

                                        if (typ != null)
                                            dr2["PurchaseRequestBranchId"] = drSource.PurchaseRequestBranchId;
                                        //    if (!Convert.IsDBNull(drSource["IsPurchaseRequestBranchPaid"]))
                                        //        dr["IsPurchaseRequestBranchPaid"] = drSource["IsPurchaseRequestBranchPaid"];

                                        if (typV != null)
                                            dr2["VoucherId"] = drSource.PrepaymentVoucherId;


                                        this.enterpriseDataset.StockTransactionDetail1.Rows.Add(dr2);

                                    }
                                }
                            }


                        }

                        dr["PurchaseOrderId"] = drSource.PurchaseOrderId;
                        bool IsPOExist = false;
                        foreach (int poId in PurchaseOrderIds)
                        {
                            if (poId == drSource.PurchaseOrderId)
                            {
                                IsPOExist = true;
                                break;
                            }
                        }

                        if (!IsPOExist)
                            PurchaseOrderIds.Add(drSource.PurchaseOrderId);

                        if (!Convert.IsDBNull(drSource.PackedQty))
                            dr["PackedQty"] = drSource.PackedQty;
                        if (!Convert.IsDBNull(drSource.PackedUnitCost))
                            dr["PackedUnitCost"] = drSource.PackedUnitCost;
                        if (!Convert.IsDBNull(drSource.PackedTotalCost))
                            dr["PackedTotalCost"] = drSource.PackedTotalCost;
                        if (!Convert.IsDBNull(drSource.PurchaseOrderStockId))
                            dr["PurchaseOrderStockId"] = drSource.PurchaseOrderStockId;
                        if (!Convert.IsDBNull(drSource.DeliveryPlace))
                            dr["DeliveryPlace"] = drSource.DeliveryPlace;

                        if (drSource.PurchaseRequestBranchId != null)
                            dr["PurchaseRequestBranchId"] = drSource.PurchaseRequestBranchId;

                        if (drSource.PrepaymentVoucherId != null)
                            dr["VoucherId"] = drSource.PrepaymentVoucherId;

                        if (drSource.PrepaymentDocumentIds != null)
                            dr["PrepaymentDocumentIds"] = drSource.PrepaymentDocumentIds;

                      
                        this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    }

                }

                this.enterpriseDataset.StockTransactionDetail.AcceptChanges();


            }
            if (fs != null)
                fs.Close();

        }

        public void LoadDRStockItems(int deliveryId, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.UnGroup();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;


            this.AddKeyColumn();
            this.SourceXPOobjectName = "DeliveryDetail";
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection DRs = new XPCollection(session, typeof(DeliveryDetail), CriteriaOperator.Parse("DeliveryId=" + deliveryId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (DRs.Count > 0)
            {
                foreach (DeliveryDetail deliveryItem in DRs)
                {
                    bool IsReceiveAsDiscrete = false;
                    Stock stock = (Stock)Stock.GetByStockId(deliveryItem.StockId);
                    if (!IsReceiveAsDiscrete)
                    {
                        DataRow dr;
                        dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                        dr["DeliveryDetailId"] = deliveryItem.DeliveryDetailId;
                        dr["IsSerialized"] = stock.IsItemTracked;

                        if (colIsIncludeFreight.Visible)
                            dr["IsIncludeFreight"] = false;

                        if (deliveryItem.FreightTotalCost > 0)
                        {
                            this.colFreightIn.OptionsColumn.AllowEdit = false;
                            dr["FreightIn"] = deliveryItem.FreightTotalCost;
                            dr["IsIncludeFreight"] = true;

                        }

                        if (deliveryItem.PackageId != null)
                            if (Convert.ToInt32(deliveryItem.PackageId) > 0)
                            {
                                var pack = Package.GetByPackageId(Convert.ToInt32(deliveryItem.PackageId), session:session);
                                dr["StockPackageType"] = pack.StockPackageType;

                                dr["PackageId"] = deliveryItem.PackageId;
                                if (pack.NumberOfContents > 1)
                                {
                                    dr["PackedQty"] = deliveryItem.Quantity;
                                    dr["PackedUnitCost"] = deliveryItem.UnitPrice;
                                    dr["PackedTotalCost"] = deliveryItem.TotalAmount;
                                    dr["UnitOfMeasure"] = deliveryItem.UnitOfMeasure;

                                    dr["Quantity"] = deliveryItem.Quantity * pack.NumberOfContents;
                                    dr["UnitCost"] = deliveryItem.TotalAmount / (deliveryItem.Quantity * pack.NumberOfContents);
                                    dr["TotalCost"] = deliveryItem.TotalAmount;
                                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                    IsBundleMode = true;
                                    BundleMode(IsBundleMode);
                                }
                                else
                                {
                                    dr["Quantity"] = deliveryItem.Quantity;
                                    dr["UnitOfMeasure"] = deliveryItem.UnitOfMeasure;
                                    dr["UnitCost"] = deliveryItem.UnitPrice;
                                    dr["TotalCost"] = deliveryItem.UnitPrice * deliveryItem.Quantity;
                                    dr["UnitCostTaxIncluded"] = deliveryItem.UnitPrice;
                                    dr["TotalCostTaxIncluded"] = deliveryItem.TotalAmount;

                                }

                            }
                        //  dr["Primary_Key"] = item.DeliveryDetailId;

                        if (deliveryItem.WarehouseInventoryId > 0)
                        {
                            if (deliveryItem.PackageId != null)
                            {
                                if (deliveryItem.PackageId == 0)
                                {
                                    var inv = StockInventory.GetByInventoryId((int)deliveryItem.WarehouseInventoryId, session:session);
                                    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)deliveryItem.StockId, (int)inv.PackageId);
                                  
                                }
                                else
                                {                                    
                                    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)deliveryItem.StockId, (int)deliveryItem.PackageId);
                                }
                            }
                            else
                            {
                                var inv = StockInventory.GetByInventoryId((int)deliveryItem.WarehouseInventoryId, session: session);
                                if (inv != null)
                                {
                                  

                                    if (inv.PackageId != null)
                                    {
                                        if (inv.PackageId > 0)
                                            dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)deliveryItem.StockId, (int)inv.PackageId);
                                       
                                    }
                                    else
                                    {
                                        dr["InventoryId"] = inv.StockInventoryId;// (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)inv.PackageId);

                                    }
                                }
                            }
                        }
                        else
                            dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)deliveryItem.StockId);

                        StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"], session: session);
                        if (stockInv != null)
                        {
                            dr["OnHand"] = stockInv.OnHand;
                           
                        }
                        // dr["InventoryId"] = item.InventoryId;
                        //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                        //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                        //else
                        //    dr["Description"] = drSource["Description"];

                        dr["StockId"] = deliveryItem.StockId;
                        if (stock.StockGenericDescriptionId != null)
                            dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;

                        dr["Description"] = stock.Description;

                        if (deliveryItem.ExpiryDate != null)
                        {
                            if (deliveryItem.ExpiryDate != DateTime.MinValue)
                            {
                                dr["ExpiryDate"] = deliveryItem.ExpiryDate;

                                string stockDescription = stock.Description + ", Tag: Expiry Date: " + deliveryItem.ExpiryDate.ToShortDateString();
                                dr["Description"] = stockDescription;
                                dr["TagName"] = "Expiry Date: " + deliveryItem.ExpiryDate.ToShortDateString();
                            }
                        }


                        dr["Quantity"] = deliveryItem.Quantity;
                        dr["UnitOfMeasure"] = deliveryItem.UnitOfMeasure;
                        dr["UnitCost"] = deliveryItem.UnitPrice;
                        dr["TotalCost"] = deliveryItem.UnitPrice * deliveryItem.Quantity;

                        if (deliveryItem.SerialNumbers != null)
                            dr["SerialNumbers"] = deliveryItem.SerialNumbers;


                        if (deliveryItem.PurchaseRequestDetailId != null)
                            dr["PurchaseRequestDetailId"] = deliveryItem.PurchaseRequestDetailId;



                        //   if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))
                        //  dr["TotalCostTaxIncluded"] = dr["TotalPriceCostTaxIncluded"];
                        // if (!Convert.IsDBNull(dr["UnitCostTaxIncluded"]))
                        // dr["UnitCostTaxIncluded"] = item.UnitPrice;
                        //  if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))


                        /// if (Convert.ToDecimal(dr["PackedQty"]) > 0)
                        //if (IsBundleMode)
                        // {
                        //     this.colPackedQty.Visible = true;
                        //     this.colPackedUnitCost.Visible = true;
                        //     this.colPackedTotalCost.Visible = true;
                        //     this.colPackageId.Visible = true;
                        // }

                        //dr["PackedQty"] = item.PackedQty;
                        //dr["PackedUnitCost"] = item.PackedUnitCost;
                        //dr["PackedTotalCost"] = item.PackedTotalCost;
                        //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];

                        Globals.ComputeCost(ref dr, IsBundleMode);

                        this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    }



                    if (stock.IsDerivedStock)
                    {
                        if (MessageBox.Show("Item: " + stock.Description + " is an assembly with defined descrete compoments. Receive as Discrete items?", "Receive as Discrete Dialog", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                        {
                            IsReceiveAsDiscrete = true;
                        }
                    }

                    if (IsReceiveAsDiscrete)
                    {

                        Formulation formulation = Formulation.GetByStockId(deliveryItem.StockId, session: session);
                        if (formulation != null)
                        {

                            XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulation.FormulationId, session: session );

                            foreach (FormulationDetail discreteItem in formulationDetails)
                            {
                                stock = Stock.GetByStockId(discreteItem.StockId, session: session);

                                int invNo = (int)this.GetInventoryIdByStockIdAndPackageId((int)stock.StockId, (int)stock.PackageId);

                                StockInventory stockInv = null;

                                if (invNo > 0)
                                {
                                    stockInv = StockInventory.GetByInventoryId((int)invNo, session: session);
                                }


                                DataRow dr;
                                dr = this.enterpriseDataset.StockTransactionDetail1.NewRow();

                                dr["DeliveryDetailId"] = deliveryItem.DeliveryDetailId;
                                dr["IsSerialized"] = stock.IsItemTracked;

                                if (colIsIncludeFreight.Visible)
                                    dr["IsIncludeFreight"] = true;

                                if (deliveryItem.FreightTotalCost > 0)
                                {
                                    dr["FreightIn"] = deliveryItem.FreightTotalCost;
                                    dr["IsIncludeFreight"] = true;

                                }

                                if (stock.PackageId != null)
                                    if (Convert.ToInt32(stock.PackageId) > 0)
                                    {
                                        var pack = Package.GetByPackageId(Convert.ToInt32(stock.PackageId), session: session);
                                        dr["StockPackageType"] = pack.StockPackageType;

                                        dr["PackageId"] = stock.PackageId;
                                        if (pack.NumberOfContents > 1)
                                        {
                                            //   dr["PackedQty"] = item.Quantity;
                                            //  dr["PackedUnitCost"] = item.UnitPrice;
                                            //  dr["PackedTotalCost"] = item.TotalAmount;
                                            dr["UnitOfMeasure"] = stock.UnitOfMeasure;

                                            //dr["Quantity"] = item.Quantity * pack.NumberOfContents;
                                            //dr["UnitCost"] = item.TotalAmount / (item.Quantity * pack.NumberOfContents);
                                            //dr["TotalCost"] = item.TotalAmount;
                                            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                            IsBundleMode = true;
                                            BundleMode(IsBundleMode);
                                        }
                                        else
                                        {
                                            dr["Quantity"] = deliveryItem.Quantity * discreteItem.Composition;
                                            dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                                            //dr["UnitCost"] = item.UnitPrice;
                                            //dr["TotalCost"] = item.UnitPrice * item.Quantity;
                                            //dr["UnitCostTaxIncluded"] = item.UnitPrice;
                                            //dr["TotalCostTaxIncluded"] = item.TotalAmount;

                                        }

                                    }
                                //  dr["Primary_Key"] = item.DeliveryDetailId;
                                if (deliveryItem.WarehouseInventoryId > 0)
                                {
                                    if (deliveryItem.PackageId != null)
                                    {
                                        if (deliveryItem.PackageId == 0)
                                        {
                                            var inv = StockInventory.GetByInventoryId((int)deliveryItem.WarehouseInventoryId, session: session);
                                            dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)discreteItem.StockId, (int)inv.PackageId);
                                        }
                                        else
                                        {
                                            dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)stock.StockId, (int)stock.PackageId);
                                        }
                                    }
                                    else
                                    {
                                        //var inv = StockInventory.GetByInventoryId((int)discreteItem.WarehouseInventoryId);
                                        //if (inv != null)
                                        //{
                                        //    if (inv.PackageId != null)
                                        //    {
                                        //        if (inv.PackageId > 0)
                                        //            dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)inv.PackageId);
                                        //    }
                                        //    else
                                        //    {
                                        //        dr["InventoryId"] = inv.StockInventoryId;// (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)inv.PackageId);

                                        //    }
                                        //}
                                    }
                                }
                                else
                                    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)discreteItem.StockId);

                                stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"], session: session);
                                if (stockInv != null)
                                    dr["OnHand"] = stockInv.OnHand;

                                // dr["InventoryId"] = item.InventoryId;
                                //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                                //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                                //else
                                //    dr["Description"] = drSource["Description"];

                                dr["StockId"] = discreteItem.StockId;
                                if (stock.StockGenericDescriptionId != null)
                                    dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;

                                dr["Description"] = stock.Description;

                                //if (item.ExpiryDate != null)
                                //{
                                //    if (item.ExpiryDate != DateTime.MinValue)
                                //    {
                                //        dr["ExpiryDate"] = item.ExpiryDate;

                                //        string stockDescription = stock.Description + ", Tag: Expiry Date: " + item.ExpiryDate.ToShortDateString();
                                //        dr["Description"] = stockDescription;
                                //        dr["TagName"] = "Expiry Date: " + item.ExpiryDate.ToShortDateString();
                                //    }
                                //}
                                dr["Quantity"] = deliveryItem.Quantity * discreteItem.Composition;
                                dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                                //  dr["UnitCost"] = item.UnitPrice;
                                //  dr["TotalCost"] = item.UnitPrice * item.Quantity;

                                //if (item.SerialNumbers != null)
                                //    dr["SerialNumbers"] = item.SerialNumbers;


                                if (deliveryItem.PurchaseRequestDetailId != null)
                                    dr["PurchaseRequestDetailId"] = deliveryItem.PurchaseRequestDetailId;



                                //   if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))
                                //  dr["TotalCostTaxIncluded"] = dr["TotalPriceCostTaxIncluded"];
                                // if (!Convert.IsDBNull(dr["UnitCostTaxIncluded"]))
                                // dr["UnitCostTaxIncluded"] = item.UnitPrice;
                                //  if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))


                                /// if (Convert.ToDecimal(dr["PackedQty"]) > 0)
                                //if (IsBundleMode)
                                // {
                                //     this.colPackedQty.Visible = true;
                                //     this.colPackedUnitCost.Visible = true;
                                //     this.colPackedTotalCost.Visible = true;
                                //     this.colPackageId.Visible = true;
                                // }

                                //dr["PackedQty"] = item.PackedQty;
                                //dr["PackedUnitCost"] = item.PackedUnitCost;
                                //dr["PackedTotalCost"] = item.PackedTotalCost;
                                //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];

                                Globals.ComputeCost(ref dr, IsBundleMode);

                                this.enterpriseDataset.StockTransactionDetail1.Rows.Add(dr);

                            }
                        }
                    }


                }
            }
        }
        private int GetInventoryIdByStockIdAndPackageId(int stockId, int packageId = 0)
        {
            int retValue = 0;
            foreach (DataViewRecord rec in this.xpDataViewStockInventoryLookup)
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

       public void AddColumn(string columnName, Type dataType)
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

        public void LoadFormulation(int formulationId, int multiplier = 0, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.UnGroup();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;


            this.AddKeyColumn();
            this.SourceXPOobjectName = "FormulationDetail";

            //DevExpress.XtraGrid.Columns.GridColumn colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();

            //colIsActive.Caption = "Is Giveaway";
            //colIsActive.ColumnEdit = this.repositoryItemCheckEdit1;
            //colIsActive.FieldName = "IsActive";
            //colIsActive.Name = "colIsActive";
            //colIsActive.Width = 115;
            //this.gridView1.Columns.Add(colIsActive);

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            XPCollection DRs = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse("FormulationId=" + formulationId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (DRs.Count > 0)
            {
                foreach (FormulationDetail item in DRs)
                {

                    Stock stock = (Stock)Stock.GetByStockId(item.StockId);
                    DataRow dr;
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
                    dr["IsSerialized"] = stock.IsItemTracked;

                    dr["Primary_Key"] = item.FormulationDetailId;
                    dr["StockId"] = item.StockId;
                    //   dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    //   dr["Description"] = drSource["Description"];
                    dr["Composition"] = item.Composition;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    if (multiplier != 0)
                    {
                        decimal qty = item.Composition * multiplier;
                        dr["Quantity"] = qty;
                        dr["OnHand"] = stockInventory.OnHand;
                        dr["QtyRqstd"] = stockInventory.OnHand / item.Composition;
                    }                    // dr["UnitCost"] = item.UnitCost;
                    //  dr["TotalCost"] = item.UnitCost * item.Quantity;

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

                }
            }

        }

        public void ComputeFormulation(int formulationId, int multiplier = 0, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.AddKeyColumn();

            //DevExpress.XtraGrid.Columns.GridColumn colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();

            //colIsActive.Caption = "Is Giveaway";
            //colIsActive.ColumnEdit = this.repositoryItemCheckEdit1;
            //colIsActive.FieldName = "IsActive";
            //colIsActive.Name = "colIsActive";
            //colIsActive.Width = 115;
            //this.gridView1.Columns.Add(colIsActive);

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            XPCollection DRs = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse("FormulationId=" + formulationId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (DRs.Count > 0)
            {
                foreach (FormulationDetail item in DRs)
                {

                    Stock stock = (Stock)Stock.GetByStockId(item.StockId);
                    DataRow dr;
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

                    dr["Primary_Key"] = item.FormulationDetailId;
                    dr["StockId"] = item.StockId;
                    //   dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    //   dr["Description"] = drSource["Description"];
                    dr["Composition"] = item.Composition;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    if (multiplier != 0)
                    {
                        decimal qty = item.Composition * multiplier;
                        dr["Quantity"] = qty;
                        dr["OnHand"] = stockInventory.OnHand;
                        dr["QtyRqstd"] = stockInventory.OnHand / item.Composition;
                    }                    // dr["UnitCost"] = item.UnitCost;
                    //  dr["TotalCost"] = item.UnitCost * item.Quantity;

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

                }
            }

        }

        private bool IsPrimaryKeySet = false;
        public void LoadFormulation(XPCollection DRs, int multiplier = 0, bool IsAappend = true, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.UnGroup();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;


            this.enterpriseDataset.StockTransactionDetail.Columns["QtyRqstd"].DataType = typeof(decimal);
            if (IsAappend && !IsPrimaryKeySet)
                if (this.enterpriseDataset.StockTransactionDetail.PrimaryKey.ToString() != "InventoryId")
                {
                    this.enterpriseDataset.StockTransactionDetail.Columns["InventoryId"].AllowDBNull = false;
                    this.enterpriseDataset.StockTransactionDetail.Columns["InventoryId"].Unique = true;
                    this.enterpriseDataset.StockTransactionDetail.PrimaryKey = new DataColumn[] { this.enterpriseDataset.StockTransactionDetail.Columns["InventoryId"] };
                    IsPrimaryKeySet = true;
                }
                else
                    this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "FormulationDetail";
            //DevExpress.XtraGrid.Columns.GridColumn colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();

            //colIsActive.Caption = "Is Giveaway";
            //colIsActive.ColumnEdit = this.repositoryItemCheckEdit1;
            //colIsActive.FieldName = "IsActive";
            //colIsActive.Name = "colIsActive";
            //colIsActive.Width = 115;
            //this.gridView1.Columns.Add(colIsActive);



            // XPCollection DRs = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse("FormulationId=" + formulationId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (DRs.Count > 0)
            {
                bool IsInAlready = false;
                foreach (FormulationDetail item in DRs)
                {
                    IsInAlready = false;
                    Stock stock = (Stock)Stock.GetByStockId(item.StockId);
                    DataRow dr = null;
                    StockInventory stockInventory = StockInventory.GetByInventoryId(item.StockInventoryId);
                    if (IsAappend)
                        dr = this.enterpriseDataset.StockTransactionDetail.Rows.Find(item.StockInventoryId);
                    if (dr == null)
                        dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    else
                        IsInAlready = true;
                    //if (item.PackageId != null)
                    //{
                    //    Package pack = new Package()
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

                    dr["Primary_Key"] = item.FormulationDetailId;
                    dr["StockId"] = item.StockId;
                    dr["InventoryId"] = item.StockInventoryId;
                    //   dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    //   dr["Description"] = drSource["Description"];
                    dr["Composition"] = item.Composition;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    dr["IsSerialized"] = stock.IsItemTracked;

                    if (multiplier != 0)
                    {
                        decimal qty = item.Composition * multiplier;
                        if (!Convert.IsDBNull(dr["Quantity"]))
                        {
                            dr["Quantity"] = Convert.ToDecimal(dr["Quantity"]) + qty;
                        }
                        else
                            dr["Quantity"] = qty;
                        dr["TotalCost"] = stockInventory.UnitCost * Convert.ToDecimal(dr["quantity"]);

                        dr["UnitCost"] = stockInventory.UnitCost;
                        dr["OnHand"] = stockInventory.OnHand;
                        var RQty = (decimal)stockInventory.OnHand - qty;
                        dr["QtyRqstd"] = RQty < 0 ? Math.Abs(RQty) : 0;

                        // dr["sUnitCost"] = item.UnitCost;
                        //  dr["TotalCost"] = item.UnitCost * item.Quantity;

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
                        if (!IsInAlready)
                            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    }
                }
            }

        }

        public void ComputeIngredientsUsed(int FormulationId, int warehouseId, int TargetQuantity)
        {
            if (warehouseId == 0)
                warehouseId = Globals.DefaultBranch.WarehouseId;
            XPCollection formulationDetails = FormulationDetail.GetInventoryIDsByFormulationIdAndWarehouseId(FormulationId, warehouseId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            this.LoadFormulation(formulationDetails, TargetQuantity, true);

        }

        public void ComputeFreight(decimal TotalFreightCharge, bool IsFreightIn = true)
        {
            decimal TotalUoMQty = 0;
            decimal TotalItemTypeQty = 0;
            decimal freightCost = 0;
            //get Total Quantity Included in Freight computation
            decimal totalCostForFreight = 0;
            decimal packedTotalCostForFreight = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                GetTotalCostForFreightComputation(drStock, TotalFreightCharge, ref packedTotalCostForFreight, ref TotalItemTypeQty, ref TotalUoMQty, ref totalCostForFreight, IsFreightIn);

            }

            this.gridView1.SelectAll();
            int[] selectedMainRows = this.gridView1.GetSelectedRows();

           
            if (TotalUoMQty > 0)
            {
                freightCost = TotalFreightCharge / TotalUoMQty;

                this.gridView1.SelectAll();
                selectedMainRows = this.gridView1.GetSelectedRows();

                for (int i = 0; i < selectedMainRows.Length; i++)
                {
                    GridView dView = null;
                    DataRowView drStock = this.gridView1.GetRow(selectedMainRows[i]) as DataRowView;

                    decimal packedTotalCost = 0;
                    if (!Convert.IsDBNull(this.colPackedTotalCost.SummaryItem.SummaryValue))
                        packedTotalCost = Convert.ToDecimal(this.colPackedTotalCost.SummaryItem.SummaryValue);
                    ComputeDetailFreight2(drStock, TotalFreightCharge, ref packedTotalCostForFreight, ref TotalItemTypeQty, ref TotalUoMQty, ref totalCostForFreight, packedTotalCost, IsFreightIn);
                }


                for (int i = 0; i < selectedMainRows.Length; i++)
                {
                    GridView dView = null;
                    DataRowView drStock = this.gridView1.GetRow(selectedMainRows[i]) as DataRowView;
            
                    int rowHandle = this.gridView1.FindRowHandleByRowObject(drStock);
         
                    {
                        if (!Convert.IsDBNull(drStock["IsDerivedStock"]))
                            if (Convert.ToBoolean(drStock["IsDerivedStock"]))
                            {
                                if (!Convert.IsDBNull(drStock["FormulationId"]))
                                {
                                    if (this.enterpriseDataset.StockTransactionDetail1.Rows.Count > 0)
                                    {
                                        DataRow[] rows = this.enterpriseDataset.StockTransactionDetail1.Select("FormulationId=" + Convert.ToInt32(drStock["FormulationId"]));
                                        TotalFreightCharge = Convert.ToDecimal(drStock["FreightIn"]);
                                        //    dView.SelectAll();
                                        if (rows.Length > 0)
                                        {
                                            // int[] selectedRows = dView.GetSelectedRows();
                                            totalCostForFreight = 0;
                                            TotalUoMQty = 0;
                                            TotalItemTypeQty = 0;
                                            freightCost = 0;
                                            for (int j = 0; j < rows.Length; j++)
                                            {
                                                DataRow drv = rows[j] as DataRow;
                                                ComputeDetailFreight(drStock: drv, TotalFreightCharge, ref packedTotalCostForFreight, ref TotalItemTypeQty, ref TotalUoMQty, ref totalCostForFreight, IsFreightIn);
                                            }

                                            for (int j = 0; j < rows.Length; j++)
                                            {
                                                DataRow drv = rows[j] as DataRow;
                                                decimal packedTotalCost = 0;
                                                if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                                                    packedTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                                                ComputeDetailFreight2(drStock: drv, TotalFreightCharge, ref packedTotalCostForFreight, ref TotalItemTypeQty, ref TotalUoMQty, ref totalCostForFreight, packedTotalCost, IsFreightIn);
                                         
                                            
                                            }
                                        }
                                    }
                                }
                            }
                    }
                }


                adjustFreight(billedAmount: TotalFreightCharge, IsFreightIn ? "FreightIn" : "FreightOut");



            }

           


        }

        public void GetTotalCostForFreightComputation(DataRowView drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, bool IsFreightIn = true)
        {
            bool IsIncludeFreight = true;

            if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
            {
                IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
            }

            if (!Convert.IsDBNull(drStock["PackedQty"]))
                if (IsIncludeFreight)
                {
                    if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                        packedTotalCostForFreight += Convert.ToDecimal(drStock["PackedTotalCost"]);

                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);

                    if (IsStoreAsItemType)
                        TotalItemTypeQty += Convert.ToDecimal(drStock["PackedQty"]);
                }

            if (!Convert.IsDBNull(drStock["Quantity"]))
                if (IsIncludeFreight)
                {
                    TotalUoMQty += Convert.ToDecimal(drStock["Quantity"]);
                    totalCostForFreight += Convert.ToDecimal(drStock["TotalCost"]);

               }


        }

        public void ComputeDetailFreight2(DataRowView drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, decimal packedTotalCost, bool IsFreightIn = true)
        {
            bool IsIncludeFreight = true;
            if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);

            if (!Convert.IsDBNull(drStock["PackedQty"]))
                if (IsIncludeFreight)
                {
                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);
                    if (Convert.ToDecimal(packedTotalCost) > 0)
                    {
                        // var percentageOfFreightCharge = Convert.ToDecimal(drStock["PackedTotalCost"]) / Convert.ToDecimal(packedTotalCostForFreight);
                        //  var percentageOfFreightCharge = Convert.ToDecimal(drStock["PackedTotalCost"]) / Convert.ToDecimal(TotalFreightCharge) * (decimal)100;
                        var lineTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                        // var totalCost = Convert.ToDecimal(this.colTotalCostTaxIncluded.SummaryItem.SummaryValue);
                        decimal percentageOfFreightCharge = 0;
                        if (Convert.ToDecimal(totalCostForFreight) > 0)
                            percentageOfFreightCharge = Convert.ToDecimal(lineTotalCost) / Convert.ToDecimal(totalCostForFreight);

                        if (IsFreightIn)
                            drStock["FreightIn"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                        else
                            drStock["FreightOut"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                        //drStock["FreightOut"] = Math.Round(freightCost * Convert.ToDecimal(drStock["Quantity"]),2);
                        drStock["IsModified"] = true;
                    }
                }

            if (!Convert.IsDBNull(drStock["Quantity"]))
                if (IsIncludeFreight)
                {
                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);
                    var lineTotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    // var totalCost = Convert.ToDecimal(this.colTotalCostTaxIncluded.SummaryItem.SummaryValue);
                    decimal percentageOfFreightCharge = 0;
                    if (Convert.ToDecimal(totalCostForFreight) > 0)
                      percentageOfFreightCharge = Convert.ToDecimal(lineTotalCost) / Convert.ToDecimal(totalCostForFreight);
                    // var percentageOfFreightCharge = linepercentage   / Convert.ToDecimal(TotalFreightCharge);


                    if (IsFreightIn)
                        drStock["FreightIn"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                    else
                        drStock["FreightOut"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);

                    drStock["IsModified"] = true;
                }

        }


        public void ComputeDetailFreight(DataRow drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, bool IsFreightIn = true)
        {
            bool IsIncludeFreight = true;

            if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
            {
                IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);
            }

            if (!Convert.IsDBNull(drStock["PackedQty"]))
                if (IsIncludeFreight)
                {
                    if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                        packedTotalCostForFreight += Convert.ToDecimal(drStock["PackedTotalCost"]);
                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);
                    if (IsStoreAsItemType)
                        TotalItemTypeQty += Convert.ToDecimal(drStock["PackedQty"]);
                }

            if (!Convert.IsDBNull(drStock["Quantity"]))
                if (IsIncludeFreight)
                {
                    TotalUoMQty += Convert.ToDecimal(drStock["Quantity"]);
                    totalCostForFreight += Convert.ToDecimal(drStock["TotalCost"]);

                }


        }

        public void ComputeDetailFreight2(DataRow drStock, decimal TotalFreightCharge, ref decimal packedTotalCostForFreight, ref decimal TotalItemTypeQty, ref decimal TotalUoMQty, ref decimal totalCostForFreight, decimal packedTotalCost, bool IsFreightIn = true)
        {
            bool IsIncludeFreight = true;
            if (!Convert.IsDBNull(drStock["IsIncludeFreight"]))
                IsIncludeFreight = Convert.ToBoolean(drStock["IsIncludeFreight"]);

            if (!Convert.IsDBNull(drStock["PackedQty"]))
                if (IsIncludeFreight)
                {
                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);
                    if (Convert.ToDecimal(packedTotalCost) > 0)
                    {
                        // var percentageOfFreightCharge = Convert.ToDecimal(drStock["PackedTotalCost"]) / Convert.ToDecimal(packedTotalCostForFreight);
                        //  var percentageOfFreightCharge = Convert.ToDecimal(drStock["PackedTotalCost"]) / Convert.ToDecimal(TotalFreightCharge) * (decimal)100;
                        var lineTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                        decimal percentageOfFreightCharge = 0;
                        if (Convert.ToDecimal(totalCostForFreight) > 0)
                            // var totalCost = Convert.ToDecimal(this.colTotalCostTaxIncluded.SummaryItem.SummaryValue);
                            percentageOfFreightCharge = Convert.ToDecimal(lineTotalCost) / Convert.ToDecimal(totalCostForFreight);

                        if (IsFreightIn)
                            drStock["FreightIn"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                        else
                            drStock["FreightOut"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                        //drStock["FreightOut"] = Math.Round(freightCost * Convert.ToDecimal(drStock["Quantity"]),2);
                        drStock["IsModified"] = true;
                    }
                }

            if (!Convert.IsDBNull(drStock["Quantity"]))
                if (IsIncludeFreight)
                {
                    bool IsStoreAsItemType = false;
                    if (!Convert.IsDBNull(drStock["StoreAsPacked"]))
                        IsStoreAsItemType = Convert.ToBoolean(drStock["StoreAsPacked"]);
                    var lineTotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    decimal percentageOfFreightCharge = 0;
                    if (Convert.ToDecimal(totalCostForFreight) > 0)
                        // var totalCost = Convert.ToDecimal(this.colTotalCostTaxIncluded.SummaryItem.SummaryValue);
                        percentageOfFreightCharge = Convert.ToDecimal(lineTotalCost) / Convert.ToDecimal(totalCostForFreight);
                    // var percentageOfFreightCharge = linepercentage   / Convert.ToDecimal(TotalFreightCharge);


                    if (IsFreightIn)
                        drStock["FreightIn"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);
                    else
                        drStock["FreightOut"] = Math.Round(percentageOfFreightCharge * TotalFreightCharge, 2);

                    drStock["IsModified"] = true;
                }

        }


        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            this.TotalQty = Convert.ToDecimal(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDecimal(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDecimal(colTotalPrice.SummaryItem.SummaryValue);
            this.TotalComposition = Convert.ToDecimal(colComposition.SummaryItem.SummaryValue);
            this.TotalFreightIn = Convert.ToDecimal(colFreightIn.SummaryItem.SummaryValue);


            DataRowView drv = e.Row as DataRowView;
            if (drv != null)
            {
                //Flag row if modified, to be used when saving

                drv["IsModified"] = true;

                if (!Convert.IsDBNull(drv["Quantity"]))
                    if (Convert.ToDecimal(drv["Quantity"]) > 0)
                        RaiseOnItemUpdatedEvent();
            }
        }

        public void adjustFreight(decimal billedAmount, string columnFieldName)
        {
            decimal totalValue = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (Convert.ToDecimal(drStock[columnFieldName]) > 0)
                {
                    totalValue += Convert.ToDecimal(drStock[columnFieldName]);
                }
            }

            decimal diff = billedAmount - totalValue;

            if (diff != 0)
            {
                foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
                {
                    if (Convert.ToDecimal(drStock[columnFieldName]) > 0)
                    {
                        decimal cellValue = Convert.ToDecimal(drStock[columnFieldName]);
                        decimal newCellValue = cellValue + Convert.ToDecimal(diff);
                        drStock[columnFieldName] = newCellValue;
                        break;
                    }
                }
            }

            if (columnFieldName== "FreightIn")
                this.TotalFreightIn = billedAmount;
            else
                this.TotalFreightOut = billedAmount;
        }

        public void SaveAsBeginningBalance(StockBeginningBalanceHeader stockReceipt, Int32 transactionId, int? WarehouseID = null, bool IsDoNotUpdateInventory = false, Session session = null, bool IsEdit=false)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = new Session();
            }


            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.ResetBackColor();
            progressBarControl1.ResetForeColor();
            progressBarControl1.Refresh();

            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;


            StockBeginningBalanceDetail stockBegBal;
            StockCategory stockCategory;
            Package package;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                string serialNumbers = "";

                if (Convert.IsDBNull(drStock["PackedQty"]))
                    drStock["PackedQty"] = 0;
                if (Convert.IsDBNull(drStock["Quantity"]))
                    drStock["Quantity"] = 0;



                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));

                if (!Convert.IsDBNull(drStock["PackageId"]))
                {
                    package = new Package();
                    package = package.Load(Convert.ToInt32(drStock["PackageId"]));
                }
                stockBegBal = null;
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        stockBegBal = StockBeginningBalanceDetail.GetByStockBeginningBalanceDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                if (stockBegBal == null)
                    stockBegBal = new Types.GeneratedTypes.XPO.StockBeginningBalanceDetail();


                //stockBegBal = new StockBeginningBalanceDetail();
                stockInventory = new StockInventory();
                XPCollection stockInventoryList = null;
                stockBegBal.StockBeginningBalanceHeaderId = stockReceipt.StockBeginningBalanceHeaderId;
                //stockBegBal.ReceiptDate = stockReceipt.TransactionDate;
                stockBegBal.ReceiptDate = Convert.ToDateTime(stockReceipt.TransactionDate);
                stockBegBal.StockId = Convert.ToInt32(drStock["StockId"]);
                // stockReceiptDetail.PackageId =
                //if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                //    stockBegBal.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockId"]);

                if (stock.IsItemTracked)
                {
                    if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                        serialNumbers = drStock["SerialNumbers"].ToString();
                }

                if (Convert.ToBoolean(drStock["StoreAsPacked"]))
                {
                    if (!Convert.IsDBNull(drStock["PackageId"]))
                        stockBegBal.PackageId = Convert.ToInt32(drStock["PackageId"]);
                    if (!Convert.IsDBNull(drStock["PackedQty"]))
                        stockBegBal.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                    if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                    {
                        stockBegBal.UnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                        stockBegBal.TotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                    }
                    else
                    {
                        stockBegBal.UnitCost = 0;
                        stockBegBal.TotalCost = 0;

                    }
                    stockBegBal.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                }
                else
                {
                    stockBegBal.PackageId = stock.PackageId;
                    if (!Convert.IsDBNull(drStock["Quantity"]))
                        stockBegBal.QuantityIn = Convert.ToDecimal(drStock["Quantity"]);
                    else
                        stockBegBal.QuantityIn = Convert.ToDecimal(drStock["PackedQty"]);
                    if (!Convert.ToBoolean(drStock["IsGiveAway"]))
                    {
                        if (!Convert.IsDBNull(drStock["UnitCost"]))
                        {
                            stockBegBal.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                            stockBegBal.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                        }
                    }
                    else
                    {
                        stockBegBal.UnitCost = 0;
                        stockBegBal.TotalCost = 0;
                    }

                    stockBegBal.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                }
                if (stockBegBal.QuantityIn > 0)
                {
                    stockBegBal.Save();
                    stockBegBal.Reload();
                }
                if (!Convert.ToBoolean(stockReceipt.IsConsignment))   // If not consignment
                {
                    string criteria = "StockId=" + stockBegBal.StockId.ToString();
                    //stockInventory.WhereClause.StockId =Convert.ToInt32(stockReceiptDetail.StockId);
                    if (!Convert.IsDBNull((drStock["PackageId"])))
                    {
                        if (stockBegBal.PackageId != null)
                            criteria += " AND PackageId=" + stockBegBal.PackageId.ToString();
                    }
                    else
                        criteria += " AND PackageId IS NULL ";

                    if (!Convert.IsDBNull((drStock["TagName"])))
                    {
                        criteria += " AND Tag='" + Convert.ToString(drStock["TagName"]) + "'";
                    }
                    else
                        criteria += " AND Tag IS NULL ";

                    criteria += " AND  WarehouseId=" + WarehouseID;


                    // stockInventory.WhereClause.MyTop = "TOP 100";
                    stockInventoryList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

                    //// stockInventory.WhereClause.MyTop = "TOP 100";
                    //stockInventoryList = stockInventory.Find();
                    if (stockInventoryList.Count > 0)
                    {
                        foreach (StockInventory item in stockInventoryList)
                        {
                            if (item.WarehouseId != Convert.ToInt32(WarehouseID))
                            {
                                //item.Delete();
                            }
                        }
                    }
                }
                if (Globals.IsEnableInventory && !IsDoNotUpdateInventory)
                    stockBegBal.InventoryId = stockInventory.Update(stockBegBal, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["RetailPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]));


                if (stock.IsItemTracked)
                {
                    if (!Convert.IsDBNull(drStock["SerialNumbers"]))
                        stockBegBal.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                }
                stockBegBal.Save();
                stockBegBal.Reload();
                //stockReceiptDetail.Save();
                if (stock.IsItemTracked)
                    Enterprise.Controls.Globals.SaveToItemTracking(stock, StockInventory.GetByInventoryId((int)stockBegBal.InventoryId, session), serialNumbers, stockReceipt, stockBegBal, session: session, this.IsEditMode);

                if (!stock.IsActive)
                {
                    stock.IsActive = true;
                    stock.Save();
                    stock.Reload();
                }
                if (stock.StockCategoryId != null)
                {
                    stockCategory = new StockCategory();
                    stockCategory = stockCategory.Load(Convert.ToInt32(stock.StockCategoryId));
                    if (stockCategory != null)
                        if (!stockCategory.IsActive)
                        {
                            stockCategory.IsActive = true;
                            stockCategory.Save();
                            stockCategory.Reload();
                        }
                    stockCategory = null;
                }

                stockInventory = null;
                stock = null;

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;
        }

        public void SaveToFormulation(Formulation formulationHeader)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Beige;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                FormulationDetail formulationDetail = null;
                //Get stock definition details 
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        formulationDetail = FormulationDetail.GetByFormulationDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                if (formulationDetail == null)
                    formulationDetail = new Types.GeneratedTypes.XPO.FormulationDetail();

                formulationDetail.FormulationId = formulationHeader.FormulationId;
                //issue..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                //formulationDetail.BaseUnitOfMeasure = stock.UnitOfMeasure;
                // formulationDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                formulationDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                formulationDetail.Composition = Convert.ToDecimal(drStock["Composition"]);
                formulationDetail.Save();
                formulationDetail.Reload();

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        FormulationDetail fd = null;
                        if (!Convert.IsDBNull(item))
                            fd = FormulationDetail.GetByFormulationDetailId(Convert.ToInt32(item));
                        if (fd != null)
                            fd.Delete();
                    }
                    new Session().PurgeDeletedObjects();
                }
            progressBarControl1.Visible = false;
            // RaiseOnIssuanceDetailSavedEvent();
        }

        public void LoadStockBegBalItems(int stockBeginningBalanceHeaderId)
        {
            StockBeginningBalanceDetail StockBeginningBalanceDetail = new StockBeginningBalanceDetail();
            _StockBeginningBalanceDetailList = StockBeginningBalanceDetail.GetByStockBeginningBalanceHeaderId(stockBeginningBalanceHeaderId);

            this.gridView1.GroupSummary.Clear();
            this.colPurchaseOrderId.UnGroup();
            this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden;


            this.AddKeyColumn();
            this.SourceXPOobjectName = "StockBeginningBalanceDetail";

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            if (this.StockBeginningBalanceDetailList.Count > 0)
            {
                progressBarControl1.Visible = true;
                progressBarControl1.Reset();
                progressBarControl1.Properties.Step = 1;
                progressBarControl1.Properties.PercentView = true;
                progressBarControl1.Properties.Maximum = this.StockBeginningBalanceDetailList.Count;
                progressBarControl1.Properties.Minimum = 0;
                foreach (StockBeginningBalanceDetail drSource in StockBeginningBalanceDetailList)
                {
                    DataRow dr;
                    Package pack = new Package();
                    Stock stock = new Stock();
                    stock = stock.Load(Convert.ToInt32(drSource.StockId));
                    pack = pack.Load(Convert.ToInt32(drSource.PackageId));
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    dr["Primary_Key"] = drSource.StockBeginningBalanceDetailId;
                    dr["StockId"] = drSource.StockId;
                    dr["InventoryId"] = drSource.InventoryId;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    dr["IsSerialized"] = stock.IsItemTracked;

                    dr["Description"] = stock.Description;
                    if (pack != null)
                    {
                        dr["StockPackageType"] = pack.StockPackageType;

                        dr["PackageId"] = pack.PackageId;

                        if (pack.NumberOfContents > 1)
                        {
                            colStoreAsPacked.Visible = true;
                            this.colPackedQty.Visible = true;
                            this.colPackedUnitCost.Visible = true;
                            this.colPackedTotalCost.Visible = true;
                            this.colPackageId.Visible = true;
                            dr["PackedQty"] = drSource.QuantityIn;
                            dr["PackedUnitCost"] = drSource.UnitCost;
                            dr["PackedTotalCost"] = drSource.TotalCost;
                            dr["Quantity"] = drSource.QuantityIn * pack.NumberOfContents;
                            if (drSource.TotalCost > 0)
                            {
                                dr["UnitCost"] = Convert.ToDecimal(drSource.TotalCost / (drSource.QuantityIn * pack.NumberOfContents));
                                dr["TotalCost"] = drSource.TotalCost;
                            }
                            //dr["PurchaseOrderStockId"] = drSource.PurchaseOrderStockId;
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

                    dr["SerialNumbers"] = drSource.SerialNumbers;

                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }
                progressBarControl1.Visible = false;

            }

        }

        public void LoadRRStockItems(int stockReceiptId, bool IsClearRows = true, bool IsAddKeyColumn = true)
        {

            this.TotalFreightIn = 0;
            this.TotalCost = 0;
            this.TotalComposition = 0;
            this.TotalPrice = 0;
            this.TotalQty = 0;
            StockReceiptDetail stockReceiptDetail = new StockReceiptDetail();
            _StockReceiptDetailList = stockReceiptDetail.GetByStockReceiptId(stockReceiptId);
         
            this.AddKeyColumn();
            this.SourceXPOobjectName = "StockReceiptDetail";

            this.AddColumn("APDocumentIds", typeof(string));

            if (IsClearRows)
                this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            if (StockReceiptDetailList.Count > 0)
            {
                progressBarControl1.Visible = true;
                progressBarControl1.Reset();
                progressBarControl1.Properties.Step = 1;
                progressBarControl1.Properties.PercentView = true;
                progressBarControl1.Properties.Maximum = this.StockReceiptDetailList.Count;
                progressBarControl1.Properties.Minimum = 0;

                PurchaseOrderIds = new List<int>();

                foreach (StockReceiptDetail drSource in StockReceiptDetailList)
                {

                    DataRow dr;
                    Package pack = new Package();
                    Stock stock = new Stock();
                    stock = stock.Load(Convert.ToInt32(drSource.StockId));

                    if (drSource.InventoryId != null)
                        stockInventory = StockInventory.GetByInventoryId((int)drSource.InventoryId);

                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                    pack = pack.Load(Convert.ToInt32(drSource.PackageId));
                    if (pack == null)
                    {
                        if (drSource.UnitOfMeasure == null)
                        {
                            MessageBox.Show("No UoM specified in stock: " + stock.Description);
                            pack = pack.Load((int)stock.PackageId);
                        }
                        else
                        {
                            pack = new Package();
                            pack = pack.GetByUnitOfMeasureAndContents(drSource.UnitOfMeasure, 1);
                        }
                    }

                    if (pack.StockPackageType != null)
                        if (drSource.UnitOfMeasure != pack.StockPackageType)
                        {
                            IsBundleMode = true;
                            BundleMode(IsBundleMode);
                            dr["StoreAsPacked"] = true;
                        }
                    

                    dr["Primary_Key"] = drSource.StockReceiptDetailId;
                    dr["StockReceiptDetailId"] = drSource.StockReceiptDetailId;
                    dr["StockReceiptId"] = drSource.StockReceiptId;

                    if (drSource.StockMovementId != null)
                        dr["StockMovementId"] = drSource.StockMovementId;

                    if (drSource.PurchaseOrderStockId != null)
                    {
                        dr["PurchaseOrderStockId"] = drSource.PurchaseOrderStockId;
                        var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)drSource.PurchaseOrderStockId);
                        if (poItem != null)
                        {
                            if (poItem.PrepaymentVoucherId != null)
                                dr["VoucherId"] = poItem.PrepaymentVoucherId;
                            if (poItem.PurchaseRequestBranchId != null)
                                dr["PurchaseRequestBranchId"] = poItem.PurchaseRequestBranchId;
                        }
                        poItem = null;
                    }
                    if (colIsIncludeFreight.Visible)
                        dr["IsIncludeFreight"] = true;

                    dr["IsModified"] = false;
                    dr["IsSerialized"] = stock.IsItemTracked;
                    if (drSource.InventoryId != null)
                        dr["InventoryId"] = drSource.InventoryId;
                    dr["StockId"] = drSource.StockId;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    dr["Description"] = stock.Description;
                    if (stockInventory != null)
                        dr["OnHand"] = stockInventory.OnHand;

                    if (pack != null)
                    {
                        dr["StockPackageType"] = pack.StockPackageType;

                        dr["PackageId"] = pack.PackageId;

                        if (pack.NumberOfContents > 1)
                        {
                            colStoreAsPacked.Visible = true;
                            this.colPackedQty.Visible = true;
                            this.colPackedUnitCost.Visible = true;
                            this.colPackedTotalCost.Visible = true;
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

                            // dr["UnitCostTax"] = Convert.ToDecimal(drSource.UnitCostTax);
                            dr["PackedUnitCostTaxExcluded"] = Convert.ToDecimal(drSource.PackedUnitCostTaxExcluded);
                            dr["PackedUnitCostTaxIncluded"] = Convert.ToDecimal(drSource.PackedUnitCostTaxIncluded);
                            dr["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(drSource.PackedTotalCostTaxIncluded);
                            dr["PackedTotalCostTaxExcluded"] = Convert.ToDecimal(drSource.PackedTotalCostTaxExcluded);
                            if (drSource.VATAmount != null)
                            {
                                if (Convert.ToDecimal(drSource.VATAmount) > 0)
                                {
                                    dr["VAT_InputAmount"] = Convert.ToDecimal(drSource.VATAmount);
                                    dr["IsTaxIncluded"] = true;
                                    dr["UnitCostIsTaxIncluded"] = drSource.IsUnitCostTaxIncluded;

                                }
                            }
                            else
                                dr["IsTaxIncluded"] = false;


                        }
                        else
                        {
                            colStoreAsPacked.Visible = false;

                            dr["Quantity"] = drSource.QuantityIn;
                            dr["UnitOfMeasure"] = drSource.UnitOfMeasure;
                            dr["UnitCost"] = drSource.UnitCost;
                            dr["TotalCost"] = drSource.TotalCost;
                            dr["UnitCostTax"] = Convert.ToDecimal(drSource.UnitCostTax);
                            dr["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource.UnitCostTaxExcluded);
                            dr["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource.UnitCostTaxIncluded);
                            dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                            dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource.TotalCostTaxExcluded);

                            if (drSource.VATAmount != null)
                            {
                                if (Convert.ToDecimal(drSource.VATAmount) > 0)
                                {
                                    dr["VAT_InputAmount"] = Convert.ToDecimal(drSource.VATAmount);
                                    dr["IsTaxIncluded"] = true;
                                    dr["UnitCostIsTaxIncluded"] = drSource.IsUnitCostTaxIncluded;

                                }
                            }
                            else
                                dr["IsTaxIncluded"] = false;
                        }
                    }
                    else
                    {
                        dr["Quantity"] = drSource.QuantityIn;
                        dr["UnitOfMeasure"] = drSource.UnitOfMeasure;
                        dr["UnitCost"] = drSource.UnitCost;
                        dr["TotalCost"] = drSource.TotalCost;

                        dr["UnitCostTax"] = Convert.ToDecimal(drSource.UnitCostTax);
                        dr["UnitCostTaxExcluded"] = Convert.ToDecimal(drSource.UnitCostTaxExcluded);
                        dr["UnitCostTaxIncluded"] = Convert.ToDecimal(drSource.UnitCostTaxIncluded);
                        dr["TotalCostTaxIncluded"] = Convert.ToDecimal(drSource.TotalCostTaxIncluded);
                        dr["TotalCostTaxExcluded"] = Convert.ToDecimal(drSource.TotalCostTaxExcluded);
                        if (drSource.VATAmount != null)
                        {
                            if (Convert.ToDecimal(drSource.VATAmount) > 0)
                            {
                                dr["VAT_InputAmount"] = Convert.ToDecimal(drSource.VATAmount);
                                dr["IsTaxIncluded"] = true;
                                dr["UnitCostIsTaxIncluded"] = drSource.IsUnitCostTaxIncluded;
                            }
                        }
                        else
                            dr["IsTaxIncluded"] = false;
                    }

                    dr["SerialNumbers"] = drSource.SerialNumbers;
                    if (drSource.FreightCharge > 0)
                    {
                        dr["FreightIn"] = drSource.FreightCharge;
                        dr["IsIncludeFreight"] = true;
                        this.TotalFreightIn += Convert.ToDecimal(drSource.FreightCharge);

                    }
                    if (drSource.FreightOutCharge > 0)
                    {
                        dr["FreightOut"] = drSource.FreightOutCharge;
                        dr["IsIncludeFreight"] = true;
                    }
                    if (drSource.Discount > 0)
                        dr["Discount"] = drSource.Discount;

                    if (drSource.PurchaseOrderStockId != null)
                    {
                        bool IsPOExist = false;
                        var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)drSource.PurchaseOrderStockId);

                        if (poItem != null)
                        {
                            dr["PurchaseOrderId"] = poItem.PurchaseOrderId;
                            foreach (int poId in PurchaseOrderIds)
                            {
                                if (poId == poItem.PurchaseOrderId)
                                {
                                    IsPOExist = true;
                                    break;
                                }
                            }

                            if (poItem.PrepaymentDocumentIds != null)
                                dr["PrepaymentDocumentIds"] = poItem.PrepaymentDocumentIds;

                            if (poItem.PrepaymentVoucherId != null)
                            {
                                dr["VoucherId"] = poItem.PrepaymentVoucherId;
                                dr["PrepaymentDocumentIds"] = VoucherHeader.GetByVoucherId((int)poItem.PrepaymentVoucherId).DocumentId;
                            }

                            if (!IsPOExist)
                                PurchaseOrderIds.Add(poItem.PurchaseOrderId);
                        }
                    }

                    //if (drSource.PrepaymentDocumentIds != null)
                    //    dr["PrepaymentDocumentIds"] = drSource.PrepaymentDocumentIds;

                    if (drSource.LiquidationVoucherId != null)
                        if (!string.IsNullOrEmpty(drSource.LiquidationVoucherId.ToString()))
                            dr["LiquidationVoucherId"] = drSource.LiquidationVoucherId;

                    if (drSource.LiquidationDocumentIds != null)
                        if (!string.IsNullOrEmpty(drSource.LiquidationDocumentIds))
                            dr["LiquidationDocumentIds"] = drSource.LiquidationDocumentIds;

                    if (drSource.FormulationId != null)
                    {
                        dr["FormulationId"] = drSource.FormulationId;
                    }
                    if (drSource.PrepaymentVoucherId != null)
                        dr["VoucherId"] = drSource.PrepaymentVoucherId;
                    if (drSource.LiquidationVoucherId != null)
                        dr["LiquidationVoucherId"] = drSource.LiquidationVoucherId;
                    if (stock.IsExpiry)
                    {
                        if (drSource.ExpiryDate != null)
                            if (drSource.ExpiryDate != DateTime.MinValue)
                            {
                                dr["ExpiryDate"] = drSource.ExpiryDate;
                                dr["TagName"] = "Expiry Date: " + drSource.ExpiryDate.ToShortDateString();
                            }
                    }
                    if (drSource.CostCenterId != null)
                        dr["CostCenterId"] = drSource.CostCenterId;
                    if (!string.IsNullOrEmpty(drSource.APDocumentIds))
                        dr["APDocumentIds"] = drSource.APDocumentIds;


                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

                if (PurchaseOrderIds.Count > 1)
                {
                    this.gridView1.GroupSummary.Clear();
                    this.colPurchaseOrderId.Group();
                    this.gridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways;

                    GridGroupSummaryItem ggsiTotalCostTaxIncluded;
                    GridGroupSummaryItem ggsiTotalCost;
                    GridGroupSummaryItem ggsiVAT_InputAmount;

                    ggsiTotalCost = new GridGroupSummaryItem();
                    ggsiTotalCost.SummaryType = SummaryItemType.Sum;
                    ggsiTotalCost.FieldName = "TotalCost";
                    ggsiTotalCost.DisplayFormat = "{0:n2}";
                    ggsiTotalCost.ShowInGroupColumnFooter = colTotalCost;
                    this.gridView1.GroupSummary.Add(ggsiTotalCost);

                    ggsiTotalCostTaxIncluded = new GridGroupSummaryItem();
                    ggsiTotalCostTaxIncluded.SummaryType = SummaryItemType.Sum;
                    ggsiTotalCostTaxIncluded.FieldName = "TotalCostTaxIncluded";
                    ggsiTotalCostTaxIncluded.DisplayFormat = "{0:n2}";
                    ggsiTotalCost.ShowInGroupColumnFooter = colTotalCostTaxIncluded;

                    this.gridView1.GroupSummary.Add(ggsiTotalCostTaxIncluded);

                    ggsiVAT_InputAmount = new GridGroupSummaryItem();
                    ggsiVAT_InputAmount.SummaryType = SummaryItemType.Sum;
                    ggsiVAT_InputAmount.FieldName = "VAT_InputAmount";
                    ggsiVAT_InputAmount.DisplayFormat = "{0:n2}";
                    ggsiTotalCost.ShowInGroupColumnFooter = colVAT_InputAmount;

                    this.gridView1.GroupSummary.Add(ggsiVAT_InputAmount);
                }

                this.gridView1.OptionsBehavior.Editable = true;


                progressBarControl1.Visible = false;

            }

        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            //  StockInventory stockInventory = new StockInventory();
            //   stockInventory=stockInventory.Load(Convert.ToInt32(lok.EditValue ));
            //Package package = new Package() ;
            SetStockInventoryId(Convert.ToInt32(lok.EditValue));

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

        private void repositoryItemSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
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
  
                
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsSerialized"], stock.IsItemTracked);
          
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


        private void GetExpiryDate(Stock focusedStock,object expiryDate=null)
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
        private string GetSerialNumbers(Stock stock, string serialNumbers, out int itemCount, out string[]toBeSeparateSerialNumbers, bool IsEdit = true, int itemQty = 1, int QuantityLimit=0)
        {
            return Enterprise.Controls.Globals.GetSerialNumbers(stock, serialNumbers, itemQty, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, IsEdit: IsEdit,QuantityLimit: QuantityLimit);
        }

        private void repositoryItemLookUpEditPackage_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            if (e.DisplayValue.ToString() != "")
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
                            package.Reload();
                            // this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, drs["StockPackageType"].ToString());
                            this.xpDataViewPackage1.LoadData();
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
                if (drTrans != null)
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
            if (drTrans != null)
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


        System.Xml.XmlDocument xmlDoc = null;
        XmlElement rootElement = null;
        FileStream fs = null;
        public string filename = Application.UserAppDataPath.ToString() + "\\SerialNumbers" + ".xml";

        XmlElement poElement = null;
        private void zctlStockTransactionDetails_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                Globals.AddColumn(ref this.enterpriseDataset, "AdjustmentVoucherId", typeof(int));

                LoadCostCenter();
                this.WarehouseID = Globals.DefaultBranch.WarehouseId;
                //this.gridControl1.SetDefaultOptions(this, this.gridView1);
                AddIsModifiedColumn();
                OldPurchaseOrdersList = new List<int>();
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
                XmlElement root = xmlDoc.DocumentElement;
                xmlDoc.InsertBefore(xmlDeclaration, root);
                XmlElement rootElement = xmlDoc.CreateElement(string.Empty, "SerialNumbers", string.Empty);
                if (poElement != null)
                    rootElement.AppendChild(poElement);
                // if (File.Exists(fileName))
                //     writerStream = new FileStream(fileName, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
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
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
                RaiseOnItemUpdatedEvent();
            }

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
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
                RaiseOnItemUpdatedEvent();
            }

        }
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            {
                this.colPackedQty.Visible = true;
                this.colPackedUnitCost.Visible = true;
                this.colPackedTotalCost.Visible = true;
                this.colStockPackageType.Visible = true;
                this.colPackageId.Visible = true;

                this.colQuantity.Visible = true;
                this.colUnitCost.Visible = true;
                this.colTotalCost.Visible = true;
            }
        }

        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            formName = name;
            if (IsBundleMode)
            {
                RestoreGridLayout(formName: name + "_ws", IsRestoreFromCommon: IsRestoreFromCommon, focusedView: this.gridControl1.FocusedView);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            }
            else
            {
                RestoreGridLayout(formName: name + "_rt", IsRestoreFromCommon: IsRestoreFromCommon, focusedView: this.gridControl1.FocusedView);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            }
        }

        public void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            formName = name;
            if (IsBundleMode)
            {
                SaveGridLayout(formName: name + "_ws", IsSaveToCommon: IsSaveToCommon, focusedView: this.gridControl1.FocusedView as GridView);

                // McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
            else
            {
                SaveGridLayout(formName: name + "_rt", IsSaveToCommon: IsSaveToCommon, focusedView: this.gridControl1.FocusedView as GridView);
                //McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }

        }

        public void RestoreGridLayout(string formName, bool IsRestoreFromCommon = false, BaseView focusedView = null)
        {
            //   McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            if (focusedView == null)
                focusedView = this.gridControl1.FocusedView;

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name: formName + focusedView.LevelName, grd: (GridView)focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(formName + focusedView.LevelName, (GridView)focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(formName + focusedView.LevelName, (GridView)focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        public void SaveGridLayout(string formName, bool IsSaveToCommon = false, GridView focusedView = null)
        {
            //  McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName, this);
            if (focusedView == null)
                focusedView = (GridView)this.gridControl1.FocusedView;

            McREAD.Utilities.CFunctions.SaveLayoutToXML(name: formName + focusedView.LevelName, focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(formName + focusedView.LevelName, focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(formName + focusedView.LevelName, focusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        //public void RestoreLayout(string name)
        //{
        //    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //   // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //   // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        //}

        //public void SaveLayout(string name)
        //{

        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //  //  McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //  //  McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        //}

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            GridView dView;
            dView = this.gridControl1.FocusedView as GridView;
            //dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;


            CheckIfItemTypeHasValue(e.RowHandle);
            DataRow row = dView.GetFocusedDataRow();
            if (row != null)
            {
                if (!Convert.IsDBNull(row["PackageId"]))
                {
                    Package pack = Package.GetByPackageId(Convert.ToInt32(row["PackageId"]));

                    if (pack != null)
                    {
                        if (pack.StockPackageType != null)
                        {
                            if (pack.StockPackageType.Trim().ToLower() == Convert.ToString(row["UnitOfMeasure"]).Trim().ToLower())
                            {
                                //this.colPackageId.Visible = false;
                                //this.colPackedQty.Visible = false;
                                //this.colPackedUnitCost.Visible = false;
                                //this.colPackedTotalCost.Visible = false;
                            }
                            else
                            {
                                this.colPackageId.Visible = true;
                                this.colPackedQty.Visible = true;
                                this.colPackedUnitCost.Visible = true;
                                this.colPackedTotalCost.Visible = true;
                            }
                        }
                        else
                        {
                            this.colPackageId.Visible = true;
                            this.colPackedQty.Visible = true;
                            this.colPackedUnitCost.Visible = true;
                            this.colPackedTotalCost.Visible = true;
                        }

                    }
                    else
                    {
                        this.colPackageId.Visible = true;
                        this.colPackedQty.Visible = true;
                        this.colPackedUnitCost.Visible = true;
                        this.colPackedTotalCost.Visible = true;
                    }
                }
                this.colQuantity.OptionsColumn.AllowEdit = true;


                if (e.Column.FieldName == "SerialNumbers" || e.Column.FieldName == "Quantity")
                {
                    FocusedStock = Stock.GetByStockId((int)row["StockId"]);
                    if (FocusedStock != null)
                    {
                        if (FocusedStock.IsItemTracked)
                            if (!IsDoNotAskForSerialNumber)
                            {
                                this.colQuantity.OptionsColumn.AllowEdit = false;
                                int itemCount = 0;
                                var serialNumbers = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["SerialNumbers"]) as string;
                                if (serialNumbers != string.Empty && serialNumbers != null)
                                {
                                    var serialNumber = serialNumbers.Split(',');
                                    itemCount = serialNumber.Length;
                                }
                                var receiptDetailId = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["StockReceiptDetailId"]);

                                var deliveryDetailId = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["DeliveryDetailId"]);
                               
                                var salesDetailId = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["SalesDetailId"]);
                                var inventoryId = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["InventoryId"]);
                                var quantity = dView.GetRowCellValue(dView.FocusedRowHandle, dView.Columns["Quantity"]);

                                string[] toBeSeparateSerialNumbers = null;

                                if (Convert.ToInt32(this.CustomerId) > 0)
                                {
                                    //if (!Convert.IsDBNull(deliveryDetailId))
                                    decimal unitPrice = 0;
                                    decimal unitCost = 0;
                                    //serialNumbers = string.Empty;
                                    //if (!Convert.IsDBNull(testValueSN))
                                    //    serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                                    decimal freightCost = 0;

                                    // serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stockInItem.stock, stockInItem.stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, IsEdit: true, salesDetailId: stockInItem.SalesDetailId);

                                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(FocusedStock, StockInventoryId: Convert.ToInt32(inventoryId), serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, IsEdit: true, salesDetailId: Convert.ToInt32(salesDetailId));

                                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                    //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                                    //if (this.currentBranch != null)
                                    //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);

                                }
                                else
                                {
                                    decimal qtyNotServed = 0;
                                    var hasPO = !Convert.IsDBNull(focusedRow["PurchaseOrderStockId"]);
                                    if (hasPO)
                                    {
                                        var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(focusedRow["PurchaseOrderStockId"]));
                                        if (poItem != null)
                                        {
                                            decimal qtyUoM = 0;
                                            var poStock = Stock.GetByStockId(poItem.StockId);
                                            decimal poQty = Convert.ToDecimal(focusedRow["Quantity"]);
                                            if (!Convert.IsDBNull(poQty))
                                                qtyUoM = Convert.ToDecimal(poQty);

                                            qtyNotServed = poItem.Quantity - (poItem.QuantityServed == null ? 0 : Convert.ToDecimal(poItem.QuantityServed));
                                            //if (qtyUoM > qtyNotServed)
                                            //{
                                            //    var excessQty = qtyUoM - qtyNotServed;

                                            //    if (MessageBox.Show($"PO Quantity exceeded by {excessQty}, Cannot validate this entry. Excess Qty should be a separate entry, Proceed?", "Excess Qty", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                            //    {
                                            //        // Defer cloning logic
                                            //        BeginInvoke(new Action(() =>
                                            //        {
                                            //            this.CloneRowforExcessPOqty(dView, row, excessQty);
                                            //        }));
                                            //    }
                                            //}


                                        }
                                    }

                                    if (receiptDetailId != null)
                                    {
                                        serialNumbers = GetSerialNumbers(FocusedStock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, IsEdit: Convert.IsDBNull(receiptDetailId) ? true : !(Convert.ToInt32(quantity) == itemCount), QuantityLimit: Convert.ToInt32(qtyNotServed));
                                    }
                                    else
                                        serialNumbers = GetSerialNumbers(FocusedStock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, IsEdit: Convert.IsDBNull(deliveryDetailId) ? true : !(Convert.ToInt32(quantity) == itemCount), QuantityLimit: Convert.ToInt32(qtyNotServed));
                                }
                                dView.SetRowCellValue(dView.FocusedRowHandle, dView.Columns["SerialNumbers"], serialNumbers);
                                dView.SetRowCellValue(dView.FocusedRowHandle, dView.Columns["Quantity"], itemCount);
                                row["IsModified"] = true;
                                gridView1.PostEditor();
                                focusedRow = dView.GetFocusedRow() as DataRowView;
                                if (focusedRow != null)
                                {
                                    bool isBundleMode = false;
                                    if (dView.GetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"]) == null)
                                        Globals.ComputeCost(ref focusedRow);
                                    else
                                    {
                                        isBundleMode = Convert.ToBoolean(dView.GetRowCellValue(e.RowHandle, dView.Columns["StoreAsPacked"]));
                                        Globals.ComputeCost(ref focusedRow, isBundleMode);
                                    }
                                }

                                if (toBeSeparateSerialNumbers != null)
                                    if (toBeSeparateSerialNumbers.Length > 0)
                                        if (MessageBox.Show($"PO Quantity exceeded by {toBeSeparateSerialNumbers.Length}, Cannot validate this entry. Excess Qty should be a separate entry, Proceed?", "Excess Qty", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                        {
                                            // Defer cloning logic
                                            BeginInvoke(new Action(() =>
                                            {
                                                this.CloneRowforExcessPOqty(view:dView, originalRow: row,excessQty: toBeSeparateSerialNumbers.Length, serialNumbers: string.Join(",", toBeSeparateSerialNumbers));
                                            }));
                                        }

                            }
                            else
                                this.colQuantity.OptionsColumn.AllowEdit = true;
                    }
                }

                if (e.Column.FieldName == "Description" && FocusedStock.IsExpiry)
                {
                    var expiry = row["ExpiryDate"];
                    GetExpiryDate(FocusedStock, expiryDate: row["ExpiryDate"]);
                    if (!expiry.Equals(row["ExpiryDate"]))
                        row["IsModified"] = true;
                }

            }

        }

        private void gridView1_ColumnChanged(object sender, EventArgs e)
        {
            if (!this.colStockPackageType.Visible)
            {
                this.colPackageId.Visible = false;
                this.colPackedQty.Visible = false;
                this.colPackedUnitCost.Visible = false;
                this.colPackedTotalCost.Visible = false;


            }
            else
            {
                this.colPackageId.Visible = true;
                this.colPackedQty.Visible = true;
                this.colPackedUnitCost.Visible = true;
                this.colPackedTotalCost.Visible = true;

            }
        }


        public void LoadStockList()
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Gold;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.xpDataViewStockViewbyDescription.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataViewRecord dr in xpDataViewStockViewbyDescription)
            {
                if (!CheckIfExist("StockId", dr["StockId"].ToString()))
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

            progressBarControl1.Visible = false;

            enterpriseDataset.StockTransactionDetail.AcceptChanges();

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
            GridView dView = this.gridControl1.DefaultView as GridView;
            // = this.gridView1.GetDetailView(e.RowHandle, (sender as GridView).GetVisibleDetailRelationIndex(e.RowHandle)) as GridView;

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
                    var dr = drs[i] as DataRow;
                    //if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                    //{
                    //    var vdtl = new VoucherDetail();
                    //    vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                    //    vdtl.Delete();
                    //    vdtl.Session.PurgeDeletedObjects();
                    //}
                    dr.Delete();
                }
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }


        }

        private bool IsPrimaryKeyInserted = false;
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
            RaiseOnItemUpdatedEvent();
        }

        private void removeItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
            {
                //dView = this.gridControl1.DefaultView as GridView;


                foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
                {
                    // DataRow dr = drs[i] as DataRow;
                    if (deletedRows == null)
                        deletedRows = new List<int>();
                    if (this.enterpriseDataset.StockTransactionDetail.Columns.Contains("Primary_Key"))
                        if (!Convert.IsDBNull(dr["Primary_Key"]))
                            deletedRows.Add(Convert.ToInt32(dr["Primary_Key"]));
                }

                enterpriseDataset.StockTransactionDetail.Rows.Clear();
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                RaiseOnItemUpdatedEvent();
            }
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

        private void initInventoryItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InitInventoryItems(WarehouseID);
        }

        private void repositoryItemLookUpEditPackageType_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the PACKING TYPE list ", "Update Packing Type List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //stockBrand = new Brand();
                PackageType.AddIfNotExist(e.DisplayValue.ToString());

                //brandBindingSource.DataSource = brand.ToList();
                //this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
                this.xpDataViewPackageType1.LoadData();

                e.Handled = true;

            }
        }

        public void ChangeCaptionOfUoMQty(string caption)
        {
            this.colQuantity.Caption = caption;
        }

        public void ChangeCaptionOfPackedQty(string caption)
        {
            this.colPackedQty.Caption = caption;
        }

        public void ChangeCaptionRqstdQty(string caption)
        {
            this.colQtyRqstd.Caption = caption;
        }
        public void ChangeCaptionQtyPerItem(string caption)
        {
            this.colQtyPerItem.Caption = caption;
        }

        private void CloneRowforExcessPOqty(
    DevExpress.XtraGrid.Views.Grid.GridView view,
    DataRow originalRow,
    decimal excessQty, string serialNumbers =  null)
        {
            view.BeginUpdate();

            try
            {
                DataTable table = originalRow.Table;
                DataRow sourceRow = this.gridView1.GetFocusedDataRow();

                // 1️⃣ Fix original row to PO quantity
                //originalRow["Quantity"] = (decimal)originalRow["Quantity"] - excessQty;
                Enterprise.Controls.Globals.ComputeCost(ref originalRow);
                Enterprise.Controls.Globals.ComputePrice(ref originalRow);

                bool exists = table.AsEnumerable().Any(r =>
                    r != originalRow &&
                    r.Field<int?>("PurchaseOrderStockId") == null &&
                    r.Field<int>("StockId") == originalRow.Field<int>("StockId")
                    );

                if (exists)
                {
                    // Instead of inserting, update existing excess row
                    DataRow existing = table.AsEnumerable()
                        .First(r =>
                            r.Field<int?>("PurchaseOrderStockId") == null &&
                            r.Field<int>("StockId") == originalRow.Field<int>("StockId"));

                    //existing["Quantity"] =  existing.Field<decimal>("Quantity") + excessQty;
                    existing["Quantity"] =  excessQty;

                    return;
                }
                if (!exists)
                {

                      //DataTable table = sourceRow.Table;

                    if (sourceRow == null)
                        return;

                    DataRow newRow = table.NewRow();
                    newRow.ItemArray = (object[])sourceRow.ItemArray.Clone();

                    newRow["Quantity"] = excessQty;
                    newRow["PurchaseOrderStockId"] = DBNull.Value; // critical
                    newRow["PurchaseOrderId"] = DBNull.Value; // critical
                    newRow["PurchaseRequestDetailId"] = DBNull.Value; // critical
                    newRow["PrepaymentDocumentIds"] = DBNull.Value; // critical
                    newRow["LiquidationDocumentIds"] = DBNull.Value; // critical
                    newRow["LiquidationVoucherId"] = DBNull.Value; // critical

                    if (serialNumbers != null)
                        newRow["SerialNumbers"] = serialNumbers;

                    table.Rows.Add(newRow);


                    // 4️⃣ Optional: focus new row
                    int newHandle = view.GetRowHandle(table.Rows.Count - 1);
                    view.FocusedRowHandle = newHandle;
                    Boolean IsNullUnitCost = Convert.IsDBNull(view.GetRowCellValue(newHandle, view.Columns["UnitCost"]));
                    decimal qty = 0;
                    if (!Convert.IsDBNull(view.GetRowCellValue(newHandle, view.Columns["Quantity"])))
                        qty = Convert.ToDecimal(view.GetRowCellValue(newHandle, view.Columns["Quantity"]));

                    if (!IsNullUnitCost && this.StockItem == null)
                    {
                        Decimal cellValue = Convert.ToDecimal(view.GetRowCellValue(newHandle, view.Columns["UnitCost"]));
                        view.SetRowCellValue(newHandle, view.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(qty) * cellValue));
                    }
                    else
                        if (this.StockItem != null)
                        if (Convert.ToDecimal(qty) > 0)
                            view.SetRowCellValue(newHandle, view.Columns["UnitCost"], Convert.ToDecimal(view.GetRowCellValue(newHandle, view.Columns["TotalCost"])) / Convert.ToDecimal(Convert.ToDecimal(qty)));
                    var row = (DataRow)view.GetFocusedDataRow();
                    Enterprise.Controls.Globals.ComputeCost(ref row );
                    Enterprise.Controls.Globals.ComputePrice(ref row);

                }
            }
            finally
            {
                view.EndUpdate();
            }
        }


        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            GridView dView = ((GridView)this.gridControl1.FocusedView);
            DataRow row = dView.GetDataRow(e.RowHandle) as DataRow;
            //dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;

            bool isGiveAway = Convert.ToBoolean(((GridView)this.gridControl1.FocusedView).GetRowCellValue(e.RowHandle, gridView1.Columns["IsGiveAway"]));

            int? inventoryId = null;
            if (!Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["InventoryId"])))
             inventoryId =Convert.ToInt32(dView.GetRowCellValue(e.RowHandle, dView.Columns["InventoryId"]));

            Decimal unitcost = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["UnitCost"]));
            Decimal qtyUoM = 0;
            Decimal packUnitCost = 0;
            if (!Convert.IsDBNull(dView.Columns["Quantity"]))
            {
                var tt = dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"]);
                if (!Convert.IsDBNull(tt))
                    qtyUoM = Convert.ToDecimal(tt);
            }

            var hasPO = !Convert.IsDBNull(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"]));
            if (hasPO)
            {
                var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(dView.GetRowCellValue(e.RowHandle, dView.Columns["PurchaseOrderStockId"])));
                if (poItem != null)
                {
                    qtyUoM = 0;
                    var poStock = Stock.GetByStockId(poItem.StockId);
                    var tt = dView.GetRowCellValue(e.RowHandle, dView.Columns["Quantity"]);
                    if (!Convert.IsDBNull(tt))
                        qtyUoM = Convert.ToDecimal(tt);

                    decimal qtyNotServed = poItem.Quantity - (poItem.QuantityServed == null ? 0 : Convert.ToDecimal(poItem.QuantityServed));
                    if (qtyUoM > qtyNotServed && qtyNotServed != 0  && !IsEditMode)
                    {
                        var excessQty = qtyUoM - qtyNotServed;
                        e.Valid = false;
                        e.ErrorText = $"PO Quantity exceeded by {excessQty.ToString("N0")}, Cannot validate this entry. Excess Qty should be a separate entry";
                       
                        if (MessageBox.Show($"PO Quantity exceeded by {excessQty}, Cannot validate this entry. Excess Qty should be a separate entry, Proceed?", "Excess Qty", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            row["Quantity"] = qtyNotServed;
                            e.Valid = true;
                            // Defer cloning logic
                            BeginInvoke(new Action(() =>
                            {
                                this.CloneRowforExcessPOqty(view:dView, originalRow: row,excessQty: excessQty);
                            }));
                        }
                    }
                    else
                        e.Valid = true;


                    if (unitcost != poItem.UnitCost && !poStock.IsDerivedStock)
                    {
                        decimal diffValue = unitcost - poItem.UnitCost;

                        if (diffValue != 0)
                        {
                            DialogResult res = MessageBox.Show("New Unit Cost value is different than the PO Unit Cost which is " + poItem.UnitCost.ToString("N2") + " Is PO cost already discounted?[If cost is lower](Yes) OR there has been a price change?(No) ", "Mismatch Values", MessageBoxButtons.YesNoCancel);
                            if (res == DialogResult.Yes)
                            {
                                if (diffValue > 0)
                                {
                                    MessageBox.Show("New Unit Cost cannot be greater than PO Unit Cost when discounted. Please verify.");
                                    e.Valid = false;
                                }
                                else
                                {
                                    dView.SetRowCellValue(e.RowHandle, dView.Columns["Discount"], diffValue * qtyUoM);
                                    if (!colDiscount.Visible)
                                        colDiscount.Visible = true;
                                }
                                // e.Valid = true;                                    
                            }
                            else if (res == DialogResult.No)
                            {
                                string strUnitCost = unitcost.ToString("N2");
                                string strPOUnitCost = poItem.UnitCost.ToString("N2");
                                string strDiffValue = diffValue.ToString("N2");

                                string remarks = $"Cost change: PO UCost:{strPOUnitCost} => Invoice Cost:{strUnitCost} >> Diff:{strDiffValue}";
                                dView.SetRowCellValue(e.RowHandle, dView.Columns["Remarks"], remarks);
                                //Price change
                                //Do nothing
                            }
                            else if (res == DialogResult.Cancel)
                            {
                                e.Valid = false;
                            }

                        }

                        //else
                        //{
                        //    if (MessageBox.Show("Unit Cost not the same as PO Unit Cost which is" + poItem.UnitCost.ToString("N2") + " Is the unit cost reduced?", "Unit Cost Mismatch", MessageBoxButtons.YesNo) == DialogResult.No)
                        //        e.Valid = false;
                        //}
                    }



                }
            }



            if (IsEditMode)
                if (!Enterprise.Controls.Globals.IsIgnoreCosting && !this.IsIgnoreCosting)
                {
                    if (!Convert.IsDBNull(dView.Columns["PackedUnitCost"]))
                        packUnitCost = Convert.ToDecimal(dView.GetRowCellValue(e.RowHandle, dView.Columns["PackUnitCost"]));

                    if (unitcost <= 0 && packUnitCost <= 0 && !isGiveAway)
                    {
                        MessageBox.Show("Unit Cost Cannot be less or equal to 0");
                        e.Valid = false;
                    }
                }

            if (CustomerId != null)
                if (inventoryId != null)
                {
                    //XPCollection soldItems = SalesDetailView.GetByCustomerIdAndStockInventoryId(Convert.ToInt32(this.CustomerId), Convert.ToInt32(inventoryId));
                    //if (soldItems.Count == 0)
                    //{
                    //    MessageBox.Show("This customer did not bought this item. No sales record found.");
                    //    e.Valid = false;
                    //}
                }

        }
        public void RecomputeCost()
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;

            dView.SelectAll();
            if (dView.SelectedRowsCount > 0)
            {
                int[] selectedRows = dView.GetSelectedRows();
                for (int i = 0; i < selectedRows.Length; i++)
                {
                    DataRow dr = dView.GetRow(selectedRows[i]) as DataRow;
                    //to be continued

                }
            }
        }

        public void AppendStock(int stockId, int? stockInventoryId = null)
        {
            DataRow dr;
            stock = Stock.GetByStockId(stockId);
            if (stockInventoryId != null)
            {
                dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                this.gridView1.MoveLast();
                SetStockInventoryId((int)stockInventoryId);
            }
            else
            {
                dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                dr["StockId"] = stockId;

                dr["Description"] = stock.Description;
                dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                if (stock.PackageId != null)
                    dr["PackageId"] = stock.PackageId;
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                this.gridView1.MoveLast();
                this.colQuantity.OptionsColumn.AllowEdit = true;

                stock = Stock.GetByStockId(stockId);

                if (stock.IsItemTracked)
                {
                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    string[] toBeSeparateSerialNumbers;
                    var serialnumbers = GetSerialNumbers(stock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialnumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                    this.colQuantity.OptionsColumn.AllowEdit = false;
                }

            }
        }


        public void AppendStock(StockInItem stockInItem)
        {
            DataRow dr;

            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

            dr["StockId"] = stockInItem.stock.StockId;

            dr["InventoryId"] = stockInItem.stockInventory.StockInventoryId;

            dr["Description"] = stockInItem.stock.Description;

            if (stockInItem.stockInventory.PackageId != null)
            {
                dr["UnitOfMeasure"] = stockInItem.stockInventory.GetUoM();
                if (stockInItem.stockInventory.PackageId != null)
                    dr["PackageId"] = stockInItem.stockInventory.PackageId;
            }

            dr["VoucherId"] = stockInItem.VoucherId;
            dr["SerialNumbers"] = stockInItem.SerialNumbers;
            dr["UnitPrice"] = stockInItem.UnitPrice;
            dr["Quantity"] = stockInItem.Quantity;
            dr["UnitOfMeasure"] = stockInItem.stock.UnitOfMeasure;
            //if (stockInItem.UnitCost > 0)
            dr["UnitCost"] = stockInItem.UnitCost;
            //stockInItem.TransDate = salesDetail.TransactionDate.ToShortDateString();
            if (stockInItem.TotalPriceTaxExcluded != null)
                dr["TotalPriceTaxExcluded"] = stockInItem.TotalPriceTaxExcluded;
            if (stockInItem.TotalSalesTax > 0)
                dr["VAT_OutputAmount"] = stockInItem.TotalSalesTax;
            if (stockInItem.TotalPriceTaxIncluded != null)
                dr["TotalPriceTaxIncluded"] = stockInItem.TotalPriceTaxIncluded;
            dr["TotalCost"] = stockInItem.TotalCost;
            if (stockInItem.SalesDetailId > 0)
                dr["SalesDetailId"] = stockInItem.SalesDetailId;
            if (stockInItem.SalesHeaderId > 0)
                dr["SalesHeaderId"] = stockInItem.SalesHeaderId;

            dr["IsTaxIncluded"] = stockInItem.IsTaxIncluded;
            dr["UnitPriceIsTaxIncluded"] = stockInItem.IsUnitPriceTaxIncluded;
            dr["IsZeroRated"] = stockInItem.IsZeroRate;


            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            this.gridView1.MoveLast();
            this.colQuantity.OptionsColumn.AllowEdit = true;

            if (stockInItem.stock.IsItemTracked)
            {
                decimal unitPrice = 0;
                decimal unitCost = 0;
                decimal freightCost = 0;
                int itemCount = 0;
                string serialNumbers = "";
                serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stockInItem.stock, stockInItem.stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, IsEdit: true, salesDetailId: stockInItem.SalesDetailId);

                //var serialnumbers = GetSerialNumbers(stockInItem.stock, serialNumbers, out itemCount, IsEdit: true);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                this.colQuantity.OptionsColumn.AllowEdit = false;

            }

            Globals.ComputeCost(ref dr, IsBundleMode: IsBundleMode);
            Globals.ComputePrice(ref dr);

        }


        public void SetColumnsEditable(bool editable)
        {
            foreach (GridColumn column in gridView1.Columns)
            {
                EnableColumnEdit(column, editable);
            }

            //colQuantity.OptionsColumn.AllowEdit = !editable;
        }

        public void EnableColumnEdit(GridColumn column, bool IsEnable)
        {
            column.OptionsColumn.AllowEdit = IsEnable;
        }


        private void CheckIfItemTypeHasValue(int rowHandle)
        {
            string ItemType = Convert.ToString(gridView1.GetRowCellValue(rowHandle, gridView1.Columns["StockPackageType"]));
            if (ItemType == string.Empty || ItemType == "")
            {
                this.colPackedQty.OptionsColumn.AllowEdit = false;
                this.colPackedUnitCost.OptionsColumn.AllowEdit = false;
                ((GridView)this.gridControl1.FocusedView).SetRowCellValue(rowHandle, gridView1.Columns["PackQty"], 0);
                ((GridView)this.gridControl1.FocusedView).SetRowCellValue(rowHandle, gridView1.Columns["PackUnitCost"], 0);

            }
            else
            {
                this.colPackedQty.OptionsColumn.AllowEdit = true;
                this.colPackedUnitCost.OptionsColumn.AllowEdit = true;
            }

        }

        private void repositoryItemSearchLookUpEditStock_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemSearchLookUpEditStockView.Name, view);
            }
        }

        private void repositoryItemSearchLookUpEditStock_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemSearchLookUpEditStockView.Name, view);
        }

        private void repositoryItemSearchLookUpEditInventory_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemSearchLookUpEditInventoryView.Name, view);
            }
        }

        private void repositoryItemSearchLookUpEditInventory_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemSearchLookUpEditInventoryView.Name, view);

        }

        private void repositoryItemLookUpEditStock_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemLookUpEditStock.Name, view);

            }
        }

        private void repositoryItemLookUpEditStock_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemLookUpEditStock.Name, view);

        }

        private void repositoryItemLookUpEditStockInventory_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            if (Enterprise.Controls.Globals.IsConfigure)
            {
                GridView view = (sender as SearchLookUpEdit).Properties.View;
                view.FindFilterText = null;
                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.repositoryItemLookUpEditStockInventory.Name, view);

            }
        }

        private void repositoryItemLookUpEditStockInventory_Popup(object sender, EventArgs e)
        {
            GridView view = (sender as SearchLookUpEdit).Properties.View;
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.repositoryItemLookUpEditStockInventory.Name, view);

        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        public int? FocusedStockInventoryId
        { get; set; }
        public Stock FocusedStock
        { get; set; }

        public DataRowView focusedRow;
        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            // GridView view = sender as GridView;
            GridView view = ((GridView)this.gridControl1.FocusedView);
            //view = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (view == null)
                view = this.gridControl1.DefaultView as GridView;

            focusedRow = view.GetFocusedRow() as DataRowView;
            if (focusedRow != null)
            {

                if (!Convert.IsDBNull(focusedRow["InventoryId"]))
                {
                    FocusedStockInventoryId = Convert.ToInt32(focusedRow["InventoryId"]);
                }
                if (!Convert.IsDBNull(focusedRow["StockId"]))
                {
                    FocusedStock = Stock.GetByStockId(Convert.ToInt32(focusedRow["StockId"]));
                }
            }
      
        }

        public bool CancelRREntries(int transactionId, bool isUndoOperation = false)
        {
            if (isUndoOperation)
                this.AddIsModifiedColumn();
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockInventory = null;

                var invId = drStock["InventoryId"];
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        var fd = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                        if (fd.InventoryId != null)
                        {
                            stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                            if (stockInventory != null)
                            {
                                var origRcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(fd.StockReceiptDetailId);
                                stockInventory.ReverseEntry(origRcptDtl, Stock.GetByStockId((int)fd.StockId), StockReceipt.GetByStockReceiptId(Convert.ToInt32(fd.StockReceiptId)), null, transactionId);
                            }

                            if (stock.IsItemTracked)
                            {
                                if (isUndoOperation)
                                    Enterprise.Controls.Globals.UndoItemTracking(fd);
                                else
                                    Enterprise.Controls.Globals.SaveToItemTracking(stock: stock, stockInventory: stockInventory, serialNumbers: "", session: null, stockHeader: StockReceipt.GetByStockReceiptId((int)fd.StockReceiptId), stockDetail: fd, IsEdit: this.IsEditMode);
                            }
                        }

                        if (fd.PurchaseOrderStockId != null)
                        {
                            PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)fd.PurchaseOrderStockId);
                            if (poStock != null)
                            {
                                if (poStock.QuantityServed > 0)
                                {
                                    poStock.QuantityServed -= fd.QuantityIn;
                                    if (poStock.QuantityServed == 0)
                                        poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
                                    else
                                    {
                                        if (poStock.QuantityServed < poStock.Quantity)
                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
                                    }
                                    poStock.Save();
                                    poStock.Reload();

                                }
                            }
                        }



                        fd.IsCancelled = true;
                        fd.Save();
                        fd.Reload();
                    }
            }
            return true;
        }

        /*
        public bool UndoRREntries(int transactionId, bool isUndoOperation = false)
        {
            if (isUndoOperation)
                this.AddIsModifiedColumn();

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockInventory = null;

                var invId = drStock["InventoryId"];
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        var fd = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                        if (fd.InventoryId != null)
                        {
                            if (fd.PurchaseOrderStockId != null)
                            {
                                PurchaseOrderDetailForStock poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)fd.PurchaseOrderStockId);
                                if (poStock != null)
                                {
                                    if (poStock.QuantityServed > 0)
                                    {
                                        poStock.QuantityServed -= fd.QuantityIn;
                                        if (poStock.QuantityServed == 0)
                                            poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
                                        else
                                        {
                                            if (poStock.QuantityServed < poStock.Quantity)
                                                poStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
                                        }

                                        poStock.Save();
                                        poStock.Reload();

                                    }
                                }
                            }                            

                            stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                            if (stockInventory != null)
                            {
                                if (stockInventory.LastStockMovementId == fd.StockMovementId)
                                { }
                               // var origRcptDtl = StockReceiptDetail.GetByStockReceiptDetailId(fd.StockReceiptDetailId);
                                stockInventory.UndoEntry(fd, Stock.GetByStockId((int)fd.StockId), StockReceipt.GetByStockReceiptId(Convert.ToInt32(fd.StockReceiptId)), null, transactionId);
                                stockInventory.Reload();
                            }

                            if (stock.IsItemTracked)
                            {
                                if (isUndoOperation)
                                    Enterprise.Controls.Globals.UndoStockReceiptDetail(fd);
                                //else
                                //    Enterprise.Controls.Globals.SaveToItemTracking(stock: stock, stockInventory: stockInventory, serialNumbers: "", session: null, stockReceipt: StockReceipt.GetByStockReceiptId((int)fd.StockReceiptId), stockReceiptDetail: fd, IsEdit: this.IsEditMode);
                            }

                            if (stockInventory.LastStockMovementId == null || stockInventory.LastStockMovementId == 0)
                                stockInventory.Delete();
                        }

                        fd.Delete();
                        
                    }
            }
            return true;
        }
        */


        public void SetGridEditMode(bool status)
        {
            this.gridView1.OptionsBehavior.Editable = status;
        }

        private void gridView1_RowStyle(object sender, RowStyleEventArgs e)
        {
            GridView View = sender as GridView;
            if (e.RowHandle >= 0)
            {
                bool isApproved = Convert.ToBoolean(View.GetRowCellValue(e.RowHandle, View.Columns["IsApproved"]));
                //System.Data.DataRow row = gridView1.GetDataRow(e.RowHandle );

                // if (Convert.ToBoolean(row["IsApproved"]))
                if (Convert.ToBoolean(isApproved))
                {
                    e.Appearance.BackColor = Color.LawnGreen;
                    e.Appearance.BackColor2 = Color.PeachPuff;
                }


                ////var isHold = Convert.ToBoolean(View.GetRowCellValue(e.RowHandle, View.Columns["IsHold"]));
                //// if (isHold!=null)
                // if (Convert.ToDateTime(row["CheckDate"]) > DateTime.Now.Date )
                // {
                //     e.Appearance.BackColor = Color.Orange;
                //     e.Appearance.BackColor2 = Color.PaleGreen;
                // }
            }
        }

        private void gridView1_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Value == typeof(Decimal))
            {

                if (Convert.ToDecimal(e.Value) == 0)
                {
                    e.DisplayText = "-";
                }

            }
        }

        private void repositoryItemCalcEditQty_Click(object sender, EventArgs e)
        {
            // CheckIfItemTypeHasValue(e.RowHandle);
            GridView dView = ((GridView)this.gridControl1.FocusedView);
            DataRow row = ((GridView)this.gridControl1.FocusedView).GetFocusedDataRow();
            if (row != null)
            {
                if (!Convert.IsDBNull(row["PackageId"]))
                {
                    Package pack = Package.GetByPackageId(Convert.ToInt32(row["PackageId"]));
                    if (pack != null)
                    {
                        if (pack.StockPackageType != null)
                        {
                            if (pack.StockPackageType.Trim().ToLower() == Convert.ToString(row["UnitOfMeasure"]).Trim().ToLower())
                            {
                                this.colPackageId.Visible = false;
                                this.colPackedQty.Visible = false;
                                this.colPackedUnitCost.Visible = false;
                                this.colPackedTotalCost.Visible = false;
                            }
                            else
                            {
                                this.colPackageId.Visible = true;
                                this.colPackedQty.Visible = true;
                                this.colPackedUnitCost.Visible = true;
                                this.colPackedTotalCost.Visible = true;
                            }
                        }
                        else
                        {
                            this.colPackageId.Visible = true;
                            this.colPackedQty.Visible = true;
                            this.colPackedUnitCost.Visible = true;
                            this.colPackedTotalCost.Visible = true;
                        }
                    }
                    else
                    {
                        this.colPackageId.Visible = true;
                        this.colPackedQty.Visible = true;
                        this.colPackedUnitCost.Visible = true;
                        this.colPackedTotalCost.Visible = true;
                    }
                }
                this.colQuantity.OptionsColumn.AllowEdit = true;

                //   if (e.Column.FieldName == "SerialNumbers" || e.Column.FieldName == "Quantity")
                {
                    ((GridView)this.gridControl1.FocusedView).PostEditor();
                    ((GridView)this.gridControl1.FocusedView).UpdateCurrentRow();
                    focusedRow = ((GridView)this.gridControl1.FocusedView).GetFocusedRow() as DataRowView;
                    if (focusedRow != null)
                    {
                        var stockId = focusedRow["StockId"];
                        if (!Convert.IsDBNull(stockId))
                        {
                            FocusedStock = Stock.GetByStockId(Convert.ToInt32(stockId));
                            if (FocusedStock != null)
                            {
                                if (FocusedStock.IsItemTracked && IsGetSerials)
                                {
                                    this.colQuantity.OptionsColumn.AllowEdit = false;
                                    int itemCount = 0;
                                    var serialNumbers = ((GridView)this.gridControl1.FocusedView).GetRowCellValue(((GridView)this.gridControl1.FocusedView).FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                                    if (serialNumbers != string.Empty)
                                    {
                                        if (serialNumbers != null)
                                        {
                                            var serialNumber = serialNumbers.Split(',');
                                            itemCount = serialNumber.Length;
                                        }
                                    }
                                    var deliveryDetailId = ((GridView)this.gridControl1.FocusedView).GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["DeliveryDetailId"]);
                                    //if (!Convert.IsDBNull(deliveryDetailId))

                                    decimal qtyNotServed = 0;
                                    var hasPO = !Convert.IsDBNull(focusedRow["PurchaseOrderStockId"]);
                                    if (hasPO)
                                    {
                                        var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(focusedRow["PurchaseOrderStockId"]));
                                        if (poItem != null)
                                        {
                                            decimal qtyUoM = 0;
                                            var poStock = Stock.GetByStockId(poItem.StockId);
                                            decimal poQty = Convert.ToDecimal(focusedRow["Quantity"]);
                                            if (!Convert.IsDBNull(poQty))
                                                qtyUoM = Convert.ToDecimal(poQty);

                                            qtyNotServed = poItem.Quantity - (poItem.QuantityServed == null ? 0 : Convert.ToDecimal(poItem.QuantityServed));
                                            //if (qtyUoM > qtyNotServed)
                                            //{
                                            //    var excessQty = qtyUoM - qtyNotServed;

                                            //    if (MessageBox.Show($"PO Quantity exceeded by {excessQty}, Cannot validate this entry. Excess Qty should be a separate entry, Proceed?", "Excess Qty", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                            //    {
                                            //        // Defer cloning logic
                                            //        BeginInvoke(new Action(() =>
                                            //        {
                                            //            this.CloneRowforExcessPOqty(dView, row, excessQty);
                                            //        }));
                                            //    }
                                            //}


                                        }
                                    }



                                    string[] toBeSeparateSerialNumbers;
                                    serialNumbers = GetSerialNumbers(FocusedStock, serialNumbers, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, Convert.IsDBNull(deliveryDetailId) ? true : false, QuantityLimit: Convert.ToInt32(qtyNotServed));
                                    gridView1.SetRowCellValue(((GridView)this.gridControl1.FocusedView).FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                    gridView1.SetRowCellValue(((GridView)this.gridControl1.FocusedView).FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                    row["IsModified"] = true;

                                    //if (MessageBox.Show($"PO Quantity exceeded by {excessQty}, Cannot validate this entry. Excess Qty should be a separate entry, Proceed?", "Excess Qty", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                    //    {
                                    //        // Defer cloning logic
                                    if (toBeSeparateSerialNumbers != null)
                                        if (toBeSeparateSerialNumbers.Length > 0)
                                        {
                                            decimal excessQty = toBeSeparateSerialNumbers.Length;
                                            BeginInvoke(new Action(() =>
                                            {
                                                this.CloneRowforExcessPOqty(view:dView,  originalRow:row, excessQty: excessQty, serialNumbers: string.Join(",", toBeSeparateSerialNumbers));
                                            }));
                                        }

                                }
                                else
                                    this.colQuantity.OptionsColumn.AllowEdit = true;
                            }
                        }
                    }
                }
            }

        }

        private void repositoryItemSearchLookUpEditStockView_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEditInventoryView_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = sender as McGridView;

            if (e.Menu != null)
            {
                DXMenuItem dx;
                if (!IsBundleMode)
                    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode ON", toolStripToggleBundleModeItem_Click));
                else
                    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode OFF", toolStripToggleBundleModeItem_Click));


                if (e.HitInfo.InDataRow)
                {
                    dx = new DXMenuItem("Remove Selected Item/s", removeFromListToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Delete From Source Selected Item/s", removeFromSourceToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    dx.Enabled = Globals.IsConfigure;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Clear All Items", clearItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;

                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Clear All From Source", removeItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    dx.Enabled = Globals.IsConfigure;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Reload Stock Items", reloadStockItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    if (focusedRow != null)
                        if (FocusedStock != null)
                        {
                            dx = new DXMenuItem("Clone Row/s", duplicateRowEntryToolStripMenuItem_Click);
                            dx.Appearance.FontStyleDelta = FontStyle.Italic;
                            e.Menu.Items.Add(dx);


                            if (!FocusedStock.IsItemTracked)
                            {
                                dx = new DXMenuItem("Set Stock Item As Serialized", setItemForTrackingToolStripMenuItem_Click);
                                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                                e.Menu.Items.Add(dx);
                            }
                            else
                            {
                                dx = new DXMenuItem("Set Stock Item As Unserialized", unsetItemForTrackingToolStripMenuItem_Click);
                                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                                e.Menu.Items.Add(dx);
                            }
                        }

                }

                dx = new DXMenuItem("Refresh Reference Stock Items List", refreshReferenceStockItemsListToolStripMenuItem_Click);
                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                e.Menu.Items.Add(dx);
                e.Menu.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));

            }
      
        }


        private void mcGridView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = sender as McGridView;

            if (e.Menu != null)
            {
                DXMenuItem dx;
                if (!IsBundleMode)
                    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode ON", toolStripToggleBundleModeItem_Click));
                else
                    e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode OFF", toolStripToggleBundleModeItem_Click));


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

                    dx = new DXMenuItem("Clear All From Source", removeItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Reload Stock Items", reloadStockItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    dx = new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click);
                    dx.Appearance.FontStyleDelta = FontStyle.Italic;
                    e.Menu.Items.Add(dx);

                    if (focusedRow != null)
                        if (FocusedStock != null)
                        {
                            dx = new DXMenuItem("Clone Row/s", duplicateRowEntryToolStripMenuItem_Click);
                            dx.Appearance.FontStyleDelta = FontStyle.Italic;
                            e.Menu.Items.Add(dx);


                            if (!FocusedStock.IsItemTracked)
                            {
                                dx = new DXMenuItem("Set Stock Item As Serialized", setItemForTrackingToolStripMenuItem_Click);
                                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                                e.Menu.Items.Add(dx);
                            }
                            else
                            {
                                dx = new DXMenuItem("Set Stock Item As Unserialized", unsetItemForTrackingToolStripMenuItem_Click);
                                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                                e.Menu.Items.Add(dx);
                            }
                        }

                }

                dx = new DXMenuItem("Refresh Reference Stock Items List", refreshReferenceStockItemsListToolStripMenuItem_Click);
                dx.Appearance.FontStyleDelta = FontStyle.Italic;
                e.Menu.Items.Add(dx);
                e.Menu.Items.Add(new DXMenuItem("Load Grid Layout", loadGridLayout));

            }

            view.McGridView_PopupMenuShowing(sender, e);
        }
        public string LoadGridLayout()
        {
            OpenFileDialog txtFileDialog = new OpenFileDialog();
            txtFileDialog.Multiselect = false;
            txtFileDialog = McREAD.Utilities.CFunctions.OpenFile("Load from XML file", "XML Files|*.xml");
            if (txtFileDialog != null)
                if (txtFileDialog.FileName != null)
                {
                    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
                    options.StoreAppearance = true;
                    options.StoreVisualOptions = true;
                    options.StoreAllOptions = true;
                    options.StoreFormatRules = true;

                    string filepath1 = txtFileDialog.FileName;

                    if (System.IO.File.Exists(filepath1))
                    {
                        return filepath1;
                    }

                }
            return null;
        }


        private void loadGridLayout(object sender, EventArgs e)
        {
            var file = this.LoadGridLayout();
            if (file != null)
            {
                GridView dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(file, dView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }
            // bool isRestored = McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_rtD", dView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //if (!isRestored)
            //{
            //    string file = LoadGridLayout();
            //}

        }

        private void toolStripToggleBundleModeItem_Click(object sender, EventArgs e)
        {
            IsBundleMode = !IsBundleMode;
            BundleMode(IsBundleMode);
        }
        private void BundleMode(bool IsBundleMode)
        {
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_ws", this.gridControl1.FocusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_rt", this.gridControl1.FocusedView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void refreshReferenceStockItemsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to Refresh Stock Reference List", "Refresh Stock Items List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                this.LoadRef();
        }

        private void setItemForTrackingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!FocusedStock.IsItemTracked)
                if (MessageBox.Show("About to set stock item as Serialized", "Set Item as Serialized", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    FocusedStock.IsItemTracked = true;
                    FocusedStock.Save();
                    FocusedStock.Reload();
                }
        }
        private void unsetItemForTrackingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("About to set stock item as Unserialized", "Set Item as Unserialized", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                FocusedStock.IsItemTracked = false;
                FocusedStock.Save();
                FocusedStock.Reload();
            }
        }
        private void repositoryItemSearchLookUpEditInventoryView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            GridView View = sender as GridView;
            if (Convert.ToBoolean(View.GetRowCellValue(e.RowHandle, View.Columns["IsSerialized"])))
            {
                if (e.Column.FieldName == "Description" || e.Column.FieldName == "ShortDescription")
                {
                    e.Appearance.BackColor2 = Color.Cyan;
                    e.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
                }
            }

            if (Convert.IsDBNull(View.GetRowCellValue(e.RowHandle, View.Columns["PurchaseOrderStockId"])))
            {               
                e.Appearance.BackColor = Color.LightGreen;
                e.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;

            }

        }

        public bool IsValid(int? providerId = null, bool IsNotify = true)
        {
            bool IsValid = true;
            PurchaseOrder po = null;
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail)
            {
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
                        if (po != null)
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
                        if (po != null)
                        {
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



            }

            if (this.enterpriseDataset.StockTransactionDetail1.Rows.Count > 0)
                foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail1)
                {
                    if (dr.RowState == DataRowState.Deleted)
                    { }
                    else
                    {
                        if (Convert.IsDBNull(dr["UnitOfMeasure"]))
                        {
                            MessageBox.Show(" No Unit Of Measure [UoM] in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]));
                            IsValid = false;
                        }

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


        public string GetPOReference(bool IsWithCost = false)
        {
            string particulars = string.Empty;
            for (int i = -1; this.gridView1.IsValidRowHandle(i); i--)
                if (this.gridView1.IsGroupRow(i))
                {
                    // bool IsCashPurchase = false;
                    DataRow groupRow = (DataRow)this.gridView1.GetDataRow(this.gridView1.GetDataRowHandleByGroupRowHandle(i));

                    GridGroupSummaryItem ggsiTotalCostTaxIncluded;
                    GridGroupSummaryItem ggsiTotalCost;
                    GridGroupSummaryItem ggsiTotalVAT_Input;

                    decimal totalCost = 0;
                    decimal totalCostTaxIncluded = 0;
                    decimal totalVAT_Input = 0;

                    foreach (GridGroupSummaryItem ggsi in this.gridView1.GroupSummary)
                    {
                        if (ggsi.FieldName.Equals("VAT_InputAmount"))
                        {
                            ggsiTotalVAT_Input = ggsi;
                            totalVAT_Input = Convert.ToDecimal(this.gridView1.GetGroupSummaryValue(i, ggsi));
                        }
                        if (ggsi.FieldName.Equals("TotalCostTaxIncluded"))
                        {
                            ggsiTotalCostTaxIncluded = ggsi;
                            totalCostTaxIncluded = Convert.ToDecimal(this.gridView1.GetGroupSummaryValue(i, ggsi));
                        }
                        if (ggsi.FieldName.Equals("TotalCost"))
                        {
                            ggsiTotalCost = ggsi;
                            totalCost = Convert.ToDecimal(this.gridView1.GetGroupSummaryValue(i, ggsi));
                        }
                    }

                    if (!Convert.IsDBNull(groupRow["PurchaseOrderId"]))
                    {
                        var poId = Convert.ToInt32(groupRow["PurchaseOrderId"]);

                        PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId(poId);
                        var poItemLog = DocumentInfoView.GetByDocumentId((int)po.DocumentId);

                        particulars += (particulars == string.Empty ? "" : ", ") + poItemLog.DocNo + (IsWithCost == true ? totalCostTaxIncluded.ToString("{0:n2}") : string.Empty);

                        poId = 0;
                        poItemLog = null;
                        po = null;
                    }
                }

            return particulars;
        }

        private void repositoryItemCheckEditIsTaxIncluded_CheckedChanged(object sender, EventArgs e)
        {
            ((GridView)this.gridControl1.FocusedView).PostEditor();
        }

        private void repositoryItemCheckEditIsUnitCostTaxIncluded_CheckedChanged(object sender, EventArgs e)
        {

            ((GridView)this.gridControl1.FocusedView).PostEditor();
        }

        private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            switch (e.Column.FieldName)
            {
                case "UnitCost":
                    {


                        break;
                    }
            }
        }
        private void repositoryItemSearchLookUpEditStock_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xdlgStock dlg = new xdlgStock();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockViewbyDescription) + " FROM StockViewByDescription ";
                SelectedData viewData = new Session().ExecuteQuery(strSQL);
                this.xpDataViewStockViewbyDescription.LoadData(viewData);
                viewData = null;

                // SelectedData result = Session.ExecuteQuery("Select Description,StockId from Stock");
                // this.xpDataViewStock.LoadData(result);
                //SelectedData result2 = Session.ExecuteQuery("Select StockGenericDescription,StockGenericDescriptionId from StockGenericDescriptionView order by StockGenericDescription");
                //this.xpDataViewGenericDescription.LoadData(result2);
                e.NewValue = dlg.StockId;
            }

        }

        private void gridControl1_ViewRegistered(object sender, ViewOperationEventArgs e)
        {

            McGridView view = (McGridView)e.View;
            view.PopupMenuShowing += new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.mcGridView_PopupMenuShowing);
            view.CellValueChanging += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            view.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            view.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            view.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.gridView1_RowUpdated);
            view.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            view.Layout += DetailView_Layout;
            view.Disposed += DetailView_Disposed;

            view.Columns.Clear();
            view.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn5,
            this.mcGridColumn6,
            this.mcGridColumn7,
            this.mcGridColumn8,
            this.mcGridColumn9,
            this.mcGridColumn10,
            this.mcGridColumn11,
            this.mcGridColumn12,
            this.mcGridColumn13,
            this.mcGridColumn14,
            this.mcGridColumn15,
            this.mcGridColumn16,
            this.mcGridColumn17,
            this.mcGridColumn18,
            this.mcGridColumn19,
            this.mcGridColumn20,
            this.mcGridColumn21,
            this.mcGridColumn22,
            this.mcGridColumn23,
            this.mcGridColumn24,
            this.mcGridColumn25,
            this.mcGridColumn26,
            this.mcGridColumn27,
            this.mcGridColumn28,
            this.mcGridColumn29,
            this.mcGridColumn30,
            this.mcGridColumn31,
            this.mcGridColumn32,
            this.mcGridColumn33,
            this.mcGridColumn34,
            this.mcGridColumn35,
            this.mcGridColumn36,
            this.mcGridColumn37,
            this.mcGridColumn38,
            this.mcGridColumn39,
            this.mcGridColumnIsFreight,
            this.mcGridColumn41,
            this.mcGridColumn42,
            this.mcGridColumn43,
            this.mcGridColumn44,
            this.mcGridColumn45,
            this.mcGridColumn46,
            this.mcGridColumn47,
            this.mcGridColumn48,
            this.mcGridColumn49,
            this.mcGridColumn50,
            this.mcGridColumn51,
            this.mcGridColumn52,
            this.mcGridColumn53,
            this.mcGridColumn54,
            this.mcGridColumn55,
            this.mcGridColumn56,
            this.mcGridColumn57,
            this.mcGridColumn58,
            this.mcGridColumn59,
            this.mcGridColumn60,
            this.mcGridColumn61,
            this.mcGridColumn62,
            this.mcGridColumn63,
            this.mcGridColumn64,
            this.mcGridColumn65,
            this.mcGridColumn66,
            this.mcGridColumn67,
            this.mcGridColumn68,
            this.mcGridColumn69,
            this.mcGridColumn70,
            this.mcGridColumn71,
            this.mcGridColumn72,
            this.mcGridColumn73,
            this.mcGridColumn74,
            this.mcGridColumn75,
            this.mcGridColumn76,
            this.mcGridColumn77,
            this.mcGridColumn78,
            this.mcGridColumn79,
            this.mcGridColumn80,
            this.mcGridColumn81,
            this.mcGridColumn82});

            view.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView1_RowCellClick);
           // formName = name;
            if (IsBundleMode)
            {
                RestoreGridLayout(formName: formName + "_ws", IsRestoreFromCommon: false, focusedView:view);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            }
            else
            {
                RestoreGridLayout(formName: formName + "_rt", IsRestoreFromCommon: false, focusedView:view);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            }
        }


        private void DetailView_Disposed(object sender, EventArgs e)
        {
            McGridView detailView = sender as McGridView;
            detailView.Layout -= DetailView_Layout;
            detailView.Disposed -= DetailView_Disposed;
        }

        private void DetailView_Layout(object sender, EventArgs e)
        {
            McGridView view = sender as McGridView;
            if (IsBundleMode)
            {
                SaveGridLayout(formName: formName + "_ws", IsSaveToCommon: false, focusedView: this.gridControl1.FocusedView as GridView);

                // McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
            else
            {
                SaveGridLayout(formName: formName + "_rt", IsSaveToCommon: false, focusedView: this.gridControl1.FocusedView as GridView);
                //McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
        }
        private void gridControl1_ViewRemoved(object sender, ViewOperationEventArgs e)
        {
            McGridView view = (McGridView)e.View;
            view.PopupMenuShowing -= new DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventHandler(this.mcGridView_PopupMenuShowing);
            view.CellValueChanging -= new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanging);
            view.CellValueChanged -= new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.gridView1_CellValueChanged);
            view.ValidateRow -= new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridView1_ValidateRow);
            view.RowUpdated -= new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.gridView1_RowUpdated);
            view.FocusedRowChanged -= new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);

        }

        private void gridView1_MasterRowCollapsing(object sender, MasterRowCanExpandEventArgs e)
        {
            GridView dView = this.gridView1.GetDetailView(e.RowHandle, (sender as GridView).GetVisibleDetailRelationIndex(e.RowHandle)) as GridView;

            McREAD.Utilities.CFunctions.SaveLayoutToXML(formName + "_rtD", dView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void gridView1_MasterRowExpanding(object sender, MasterRowCanExpandEventArgs e)
        {

        }
        List<int> expandedRows = new List<int>();
        private void gridView1_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            GridView dView = this.gridView1.GetDetailView(e.RowHandle, (sender as GridView).GetVisibleDetailRelationIndex(e.RowHandle)) as GridView;

            bool isRestored = McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_rtD", dView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            dView.RefreshData();
            if (!isRestored)
            {
                string file = LoadGridLayout();
                if (file != null)
                    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(file, dView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }
            GridView view = (sender as GridView);
            int dataSourceRowIndex = view.GetDataSourceRowIndex(e.RowHandle);

            expandedRows.Add(dataSourceRowIndex);
        }

        private void gridView1_MasterRowCollapsed(object sender, CustomMasterRowEventArgs e)
        {
            GridView view = (sender as GridView);
            int dataSourceRowIndex = view.GetDataSourceRowIndex(e.RowHandle);
            int v = expandedRows.Find(item => item == dataSourceRowIndex);
            expandedRows.Remove(v);
        }

        public StockReceivingCostingInfo GetCurrentLiquidation(VoucherHeader prePaymentVoucher)
        {
            int prepaymentVoucherId = prePaymentVoucher.VoucherId;

            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                    row["PrepaymentDocumentIds"] = string.Empty;

                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                    row["StockReceiptDetailId"] = 0;

                if (Convert.IsDBNull(row["LiquidationVoucherId"]))
                    row["LiquidationVoucherId"] = 0;

                if (Convert.IsDBNull(row["LiquidationDocumentIds"]))
                    row["LiquidationDocumentIds"] = string.Empty;

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && (StockTransactionDetail.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(StockTransactionDetail.Field<string>("PrepaymentDocumentIds")))
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseOrderStockId,
                             StockTransactionDetail.PurchaseOrderId,
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                             StockTransactionDetail.PrepaymentDocumentIds,
                             StockTransactionDetail.LiquidationDocumentIds,
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseOrderStockId = c.Key.PurchaseOrderStockId,
                PurchaseOrderId =c.Key.PurchaseOrderId,
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
                LiquidationDocumentIds = c.Key.LiquidationDocumentIds,
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                StockReceiptDetailIds = string.Join(", ", c.Select(x => string.Format("{0:#######}", x.Field<int>("StockReceiptDetailId")))),
                LiquidationVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("LiquidationVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var prQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.PurchaseOrderId,StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseOrderId, itemDescription.PurchaseRequestBranchId,  itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && (StockTransactionDetail.Field<int>("VoucherId") == prepaymentVoucherId || StockTransactionDetail.Field<string>("PrepaymentDocumentIds").Contains(prePaymentVoucher.DocumentId.ToString()))
                          group StockTransactionDetail by new
                          {
                              itemDescription.PurchaseOrderStockId,
                              itemDescription.PurchaseOrderId,
                              itemDescription.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              StockTransactionDetail.VoucherId,
                              StockTransactionDetail.PrepaymentDocumentIds,
                              StockTransactionDetail.LiquidationDocumentIds,
                              itemDescription.Description2,
                              itemDescription.StockReceiptDetailIds,                            
                          }
                          into g
                          select new
                          {
                              PurchaseOrderStockId = g.Key.PurchaseOrderStockId,
                              PurchaseOrderId = g.Key.PurchaseOrderId,
                              PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              PrepaymentVoucherId = g.Key.VoucherId,
                              PrepaymentDocumentIds = g.Key.PrepaymentDocumentIds,
                              LiquidationDocumentIds = g.Key.LiquidationDocumentIds,
                              ItemDescription = g.Key.Description2,
                              StockReceiptDetailIds = g.Key.StockReceiptDetailIds,
                              LiquidationAmount = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              VAT_InputAmount = g.Sum(order => order.Field<decimal>("VAT_InputAmount"))
                          };

            var liq = new StockReceivingCostingInfo();
            bool IsPresent = false;
            foreach (var rrItem in prQuery)
            {
                IsPresent = true;
                liq.PurchaseOrderStockId = rrItem.PurchaseOrderStockId;
                liq.PurchaseOrderId = rrItem.PurchaseOrderId;
                liq.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                liq.CostCenterId= rrItem.CostCenterId;
                liq.VoucherId = rrItem.PrepaymentVoucherId;
                liq.PrepaymentDocumentIds = rrItem.PrepaymentDocumentIds;
                liq.ItemDescription = rrItem.ItemDescription;
                liq.TotalCostTaxIncluded = rrItem.LiquidationAmount;
                liq.VAT_InputAmount = rrItem.VAT_InputAmount;
                liq.StockReceiptDetailIds = rrItem.StockReceiptDetailIds;
                liq.LiquidationDocumentIds = rrItem.LiquidationDocumentIds;
                break;
            }

            return IsPresent ? liq : null;

        }



        public StockReceivingCostingInfo GetCurrentAdjustment(int salesVoucherId)
        {
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                    row["StockReceiptDetailId"] = 0;

                if (Convert.IsDBNull(row["SalesReturnDetailId"]))
                    row["SalesReturnDetailId"] = 0;

                if (Convert.IsDBNull(row["AdjustmentVoucherId"]))
                    row["AdjustmentVoucherId"] = 0;

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.SalesHeaderId,
                             //StockTransactionDetail.SalesReturnDetailId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                SalesHeaderId = c.Key.SalesHeaderId,
                //PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                SalesDetailIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("SalesDetailId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                SalesReturnDetailIds = string.Join(", ", c.Select(x => string.Format("{0:#######}", x.Field<int>("SalesReturnDetailId")))),
                AdjustmentVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("AdjustmentVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "Sales Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("SalesDetailId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var srQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.SalesHeaderId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.SalesHeaderId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("VoucherId") == salesVoucherId
                          group StockTransactionDetail by new
                          {
                              itemDescription.SalesHeaderId,
                              //itemDescription.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              StockTransactionDetail.VoucherId,
                              itemDescription.Description2,
                              //itemDescription.SalesReturnDetailIds,
                              itemDescription.AdjustmentVoucherIds
                          }
                          into g
                          select new
                          {
                              SalesHeaderId = g.Key.SalesHeaderId,
                              //PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              SalesVoucherId = g.Key.VoucherId,
                              ItemDescription = g.Key.Description2,
                              // SalesReturnDetailIds = g.Key.SalesReturnDetailIds,
                              AdjustmentVoucherIds = g.Key.AdjustmentVoucherIds,
                              TotalPriceTaxIncluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxIncluded")),
                              TotalPriceTaxExcluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxExcluded")),
                              VAT_OutputAmount = g.Sum(order => order.Field<decimal>("VAT_OutputAmount"))
                          };

            var returnItem = new StockReceivingCostingInfo();
            bool IsPresent = false;
            foreach (var srItem in srQuery)
            {
                IsPresent = true;
                returnItem.SalesHeaderId = srItem.SalesHeaderId;
                //liq.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                returnItem.CostCenterId = srItem.CostCenterId;
                returnItem.VoucherId = srItem.SalesVoucherId;
                returnItem.ItemDescription = srItem.ItemDescription;
                returnItem.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                returnItem.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                returnItem.VAT_OutputAmount = srItem.VAT_OutputAmount;
                //returnItem.SalesReturnDetailIds = srItem.SalesReturnDetailIds;
                returnItem.AdjustmentVoucherIds = srItem.AdjustmentVoucherIds;
                break;
            }

            return IsPresent ? returnItem : null;

        }




        public List<StockReceivingCostingInfo> GetNoPrepayment()
        {

            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["PurchaseOrderId"]))
                {
                    row["PurchaseOrderId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                    row["CostCenterId"] = 0;


                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                    row["PrepaymentDocumentIds"] = string.Empty;

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && (StockTransactionDetail.Field<int>("VoucherId") == 0 || StockTransactionDetail.Field<string>("PrepaymentDocumentIds") == string.Empty )
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseOrderId,
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                             StockTransactionDetail.PrepaymentDocumentIds
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseOrderId = c.Key.PurchaseOrderId,
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:#######}", x.Field<int>("PurchaseOrderStockId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:######}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var prQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.PurchaseOrderId, StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseOrderId, itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId}
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && (StockTransactionDetail.Field<int>("VoucherId") == 0 || StockTransactionDetail.Field<string>("PrepaymentDocumentIds") == string.Empty)
                          group StockTransactionDetail by new
                          {
                              StockTransactionDetail.PurchaseOrderId,
                              StockTransactionDetail.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              StockTransactionDetail.VoucherId,
                              StockTransactionDetail.PrepaymentDocumentIds,
                              itemDescription.PurchaseOrderStockIds,
                              itemDescription.Description2,
                          }
                          into g
                          select new
                          {
                              PurchaseOrderId = g.Key.PurchaseOrderId,
                              PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              VoucherId = g.Key.VoucherId,
                              PrepaymentDocumentIds = g.Key.PrepaymentDocumentIds,
                              PurchaseOrderStockIdAndPrepaymentVoucherId = g.Key.PurchaseOrderStockIds,
                              ItemDescription = g.Key.Description2,
                              TotalCost = g.Sum(order => order.Field<decimal>("TotalCost")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              VAT_InputAmount = g.Sum(order => order.Field<decimal>("VAT_InputAmount")),
                              Discount = g.Sum(order => order.Field<decimal>("Discount")),
                              FreightIn = g.Sum(order => order.Field<decimal>("FreightIn"))
                          };

            var costingInfo = new List<StockReceivingCostingInfo>();
            bool IsPresent = false;
            foreach (var rrItem in prQuery)
            {
                var costingItemInfo = new StockReceivingCostingInfo();
                IsPresent = true;
                costingItemInfo.PurchaseOrderId = rrItem.PurchaseOrderId;
                costingItemInfo.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                costingItemInfo.CostCenterId = rrItem.CostCenterId;
                costingItemInfo.VoucherId = rrItem.VoucherId;
                costingItemInfo.PrepaymentDocumentIds = rrItem.PrepaymentDocumentIds;
                costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = rrItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                costingItemInfo.ItemDescription = rrItem.ItemDescription;
                costingItemInfo.TotalCost = rrItem.TotalCost;
                costingItemInfo.TotalCostTaxExcluded = rrItem.TotalCostTaxExcluded;
                costingItemInfo.TotalCostTaxIncluded = rrItem.TotalCostTaxIncluded;
                costingItemInfo.VAT_InputAmount = rrItem.VAT_InputAmount;
                costingItemInfo.Discount = rrItem.Discount;
                costingItemInfo.FreightIn = rrItem.FreightIn;
                costingInfo.Add(costingItemInfo);
            }

            return IsPresent ? costingInfo : null;

        }

        public List<StockReceivingCostingInfoWithPO> GetTotalByPurchaseOrder()
        {
            var count = enterpriseDataset.StockTransactionDetail.Rows.Count;
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                {
                    row["VoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["VoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["VoucherId"] = 0;
                        }
                }

                if (Convert.IsDBNull(row["PurchaseOrderId"]))
                {
                    row["PurchaseOrderId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }
                if (Convert.IsDBNull(row["LiquidationVoucherId"]))
                {
                    row["LiquidationVoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["LiquidationVoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["LiquidationVoucherId"] = 0;
                        }
                }
                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }
                if (Convert.IsDBNull(row["VAT_InputAmount"]))
                {
                    row["VAT_InputAmount"] = 0;
                }
                if (Convert.IsDBNull(row["Discount"]))
                {
                    row["Discount"] = 0;
                }
                if (Convert.IsDBNull(row["FreightIn"]))
                {
                    row["FreightIn"] = 0;
                }
                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                {
                    row["StockReceiptDetailId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                {
                    row["PrepaymentDocumentIds"] = string.Empty;
                }
            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseOrderId,
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                             StockTransactionDetail.PrepaymentDocumentIds,
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseOrderId = c.Key.PurchaseOrderId,
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + string.Format("{0:#########}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                StockReceiptDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("StockReceiptDetailId")))),
                LiquidationVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("LiquidationVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:######}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            var prQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.PurchaseOrderId, StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseOrderId, itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId}
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0// && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                          group StockTransactionDetail by new
                          {
                              StockTransactionDetail.PurchaseOrderId,
                              StockTransactionDetail.PurchaseRequestBranchId,
                              StockTransactionDetail.CostCenterId,
                              itemDescription.VoucherId,
                              itemDescription.PrepaymentDocumentIds,
                              itemDescription.PurchaseOrderStockIds,
                              itemDescription.Description2,
                              itemDescription.StockReceiptDetailIds,
                              itemDescription.LiquidationVoucherIds
                          }
                          into g
                          select new
                          {
                              PurchasePrderId = g.Key.PurchaseOrderId,
                              PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                              CostCenterId = g.Key.CostCenterId,
                              VoucherId = g.Key.VoucherId,
                              PrepaymentDocumentIds = g.Key.PrepaymentDocumentIds,
                              PurchaseOrderStockIdAndPrepaymentVoucherId = g.Key.PurchaseOrderStockIds,
                              StockReceiptDetailIds = g.Key.StockReceiptDetailIds,
                              LiquidationVoucherIds = g.Key.LiquidationVoucherIds,
                              ItemDescription = g.Key.Description2,
                              TotalCost = g.Sum(order => order.Field<decimal>("TotalCost")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              VAT_InputAmount = g.Sum(order => order.Field<decimal>("VAT_InputAmount")),
                              Discount = g.Sum(order => order.Field<decimal>("Discount")),
                              FreightIn = g.Sum(order => order.Field<decimal>("FreightIn"))
                          };

            var costingInfo = new List<StockReceivingCostingInfo>();
            bool IsPresent = false;

            int prCount = 0;
            foreach (var rrItem in prQuery)
            {
                var costingItemInfo = new StockReceivingCostingInfo();
                IsPresent = true;
                costingItemInfo.PurchaseOrderId = rrItem.PurchasePrderId;
                costingItemInfo.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = rrItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                costingItemInfo.StockReceiptDetailIds = rrItem.StockReceiptDetailIds;
                costingItemInfo.LiquidationVoucherIds = rrItem.LiquidationVoucherIds;
                costingItemInfo.ItemDescription = rrItem.ItemDescription;
                costingItemInfo.TotalCost = rrItem.TotalCost;
                costingItemInfo.TotalCostTaxExcluded = rrItem.TotalCostTaxExcluded;
                costingItemInfo.TotalCostTaxIncluded = rrItem.TotalCostTaxIncluded;
                costingItemInfo.VAT_InputAmount = rrItem.VAT_InputAmount;
                costingItemInfo.Discount = rrItem.Discount;
                costingItemInfo.FreightIn = rrItem.FreightIn;
                costingItemInfo.CostCenterId = rrItem.CostCenterId;
                costingItemInfo.VoucherId = rrItem.VoucherId;
                costingItemInfo.PrepaymentDocumentIds = rrItem.PrepaymentDocumentIds;
                costingInfo.Add(costingItemInfo);
                prCount++;
            }

            var rrPOQuery = from costingPOItemInfo in costingInfo
                            group costingPOItemInfo by new
                            {
                                costingPOItemInfo.PurchaseOrderId,
                                costingPOItemInfo.PurchaseRequestBranchId,
                                costingPOItemInfo.CostCenterId,
                                costingPOItemInfo.VoucherId,
                                costingPOItemInfo.PrepaymentDocumentIds
                            }
                            into h
                            select new
                            {
                                PurchaseOrderId = h.Key.PurchaseOrderId,
                                PurchaseRequestBranchId = h.Key.PurchaseRequestBranchId,
                                CostCenterId = h.Key.CostCenterId,
                                VoucherId = h.Key.VoucherId,
                                PrepaymentDocumentIds = h.Key.PrepaymentDocumentIds,
                                TotalCost = h.Sum(order => order.TotalCost),
                                TotalCostTaxExcluded = h.Sum(order => order.TotalCostTaxExcluded),
                                TotalCostTaxIncluded = h.Sum(order => order.TotalCostTaxIncluded),
                                VAT_InputAmount = h.Sum(order => order.VAT_InputAmount),
                                Discount = h.Sum(order => order.Discount),
                                FreightIn = h.Sum(order => order.FreightIn)
                            };

            var costingPOInfoList = new List<StockReceivingCostingInfoWithPO>();

            foreach (var rrPOitem in rrPOQuery)
            {
                var costingPOInfo = new StockReceivingCostingInfoWithPO();
                costingPOInfo.PurchaseOrderId = rrPOitem.PurchaseOrderId;
                costingPOInfo.PurchaseRequestBranchId = rrPOitem.PurchaseRequestBranchId;

                costingPOInfo.TotalCost = rrPOitem.TotalCost;
                costingPOInfo.TotalCostTaxExcluded = rrPOitem.TotalCostTaxExcluded;
                costingPOInfo.TotalCostTaxIncluded = rrPOitem.TotalCostTaxIncluded;
                costingPOInfo.VAT_InputAmount = rrPOitem.VAT_InputAmount;
                costingPOInfo.Discount = rrPOitem.Discount;
                costingPOInfo.FreightIn = rrPOitem.FreightIn;
                costingPOInfo.CostCenterId = rrPOitem.CostCenterId;
                costingPOInfo.VoucherId= rrPOitem.VoucherId;
                costingPOInfo.PrepaymentDocumentIds = rrPOitem.PrepaymentDocumentIds;

                var costingInfo2 = new List<StockReceivingCostingInfo>();
                //bool IsPresent = false;

                foreach (var rrItem in costingInfo)
                {
                    if (rrItem.PurchaseOrderId == rrPOitem.PurchaseOrderId && rrItem.PurchaseRequestBranchId == rrPOitem.PurchaseRequestBranchId && rrItem.CostCenterId== rrPOitem.CostCenterId && rrItem.VoucherId== rrPOitem.VoucherId )
                    {
                        var costingItemInfo = new StockReceivingCostingInfo();
                        IsPresent = true;
                        costingItemInfo.PurchaseOrderId = rrItem.PurchaseOrderId;
                        costingItemInfo.PurchaseRequestBranchId = rrItem.PurchaseRequestBranchId;
                        costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = rrItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                        costingItemInfo.StockReceiptDetailIds = rrItem.StockReceiptDetailIds;
                        costingItemInfo.LiquidationVoucherIds = rrItem.LiquidationVoucherIds;
                        costingItemInfo.ItemDescription = rrItem.ItemDescription;
                        costingItemInfo.TotalCost = rrItem.TotalCost;
                        costingItemInfo.TotalCostTaxExcluded = rrItem.TotalCostTaxExcluded;
                        costingItemInfo.TotalCostTaxIncluded = rrItem.TotalCostTaxIncluded;
                        costingItemInfo.VAT_InputAmount = rrItem.VAT_InputAmount;
                        costingItemInfo.Discount = rrItem.Discount;
                        costingItemInfo.FreightIn = rrItem.FreightIn;
                        costingItemInfo.VoucherId = rrItem.VoucherId;
                        costingItemInfo.PrepaymentDocumentIds = rrItem.PrepaymentDocumentIds;
                        costingItemInfo.CostCenterId = rrItem.CostCenterId;

                        costingInfo2.Add(costingItemInfo);
                    }
                }

                costingPOInfo.StockPOItems = costingInfo2;
                costingPOInfoList.Add(costingPOInfo);
            }

            return IsPresent ? costingPOInfoList : null;
        }


        public List<StockReceivingCostingInfoBySalesInvoice> GetTotalBySalesInvoice()
        {
            var count = enterpriseDataset.StockTransactionDetail.Rows.Count;
            foreach (DataRow row in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                {
                    row["VoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["VoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["VoucherId"] = 0;
                        }
                }

                if (Convert.IsDBNull(row["SalesHeaderId"]))
                {
                    row["SalesHeaderId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }


                if (Convert.IsDBNull(row["AdjustmentVoucherId"]))
                {
                    row["AdjustmentVoucherId"] = 0;
                }
                else
                {
                    var vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(row["AdjustmentVoucherId"]));
                    if (vHeader != null)
                        if (vHeader.IsCancelled)
                        {
                            row["AdjustmentVoucherId"] = 0;
                        }
                }

              

                if (Convert.IsDBNull(row["Quantity"]))
                {
                    row["Quantity"] = 0;
                }

                if (Convert.IsDBNull(row["VAT_InputAmount"]))
                {
                    row["VAT_InputAmount"] = 0;
                }

                if (Convert.IsDBNull(row["VAT_OutputAmount"]))
                {
                    row["VAT_OutputAmount"] = 0;
                }

                if (Convert.IsDBNull(row["Discount"]))
                {
                    row["Discount"] = 0;
                }

                if (Convert.IsDBNull(row["FreightIn"]))
                {
                    row["FreightIn"] = 0;
                }

                if (Convert.IsDBNull(row["FreightOut"]))
                {
                    row["FreightOut"] = 0;
                }

                if (Convert.IsDBNull(row["StockReceiptDetailId"]))
                {
                    row["StockReceiptDetailId"] = 0;
                }

                if (Convert.IsDBNull(row["SalesReturnDetailId"]))
                {
                    row["SalesReturnDetailId"] = 0;
                }

                if (Convert.IsDBNull(row["SalesDetailId"]))
                {
                    row["SalesDetailId"] = 0;
                }


                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
            }

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Decimal>("Quantity") > 0 && StockTransactionDetail.Field<int>("SalesHeaderId") > 0
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.SalesHeaderId,
                             StockTransactionDetail.SalesReturnDetailId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId
                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                SalesHeaderId  = c.Key.SalesHeaderId,
               // PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                SalesDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("SalesDetailId")) + ":" + string.Format("{0:#########}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                SalesReturnDetailIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("SalesReturnDetailId")))),
                SalesVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("VoucherId")))),
                AdjustmentVoucherIds = string.Join(", ", c.Select(x => string.Format("{0:00000000}", x.Field<int>("AdjustmentVoucherId")))),
                Description2 = string.Join(", ", c.Select(x => "Sales Item ID" +
                "#" + string.Format("{0:######}", x.Field<int>("SalesDetailId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))  + " Total Price: " + string.Format("{0:n2}", x.Field<decimal>("TotalPriceTaxIncluded"))))
            });

            var srQuery = from StockTransactionDetail in enterpriseDataset.StockTransactionDetail.AsEnumerable()
                          join itemDescription in query1 on new { StockTransactionDetail.SalesHeaderId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId } equals new { itemDescription.SalesHeaderId, itemDescription.CostCenterId, itemDescription.VoucherId }
                          where StockTransactionDetail.Field<Decimal>("Quantity") > 0// && StockTransactionDetail.Field<int>("PurchaseOrderId") > 0
                          group StockTransactionDetail by new
                          {
                              StockTransactionDetail.SalesHeaderId,
                              StockTransactionDetail.CostCenterId,
                              itemDescription.VoucherId,
                              itemDescription.SalesDetailIds,
                              itemDescription.Description2,
                              itemDescription.SalesReturnDetailIds,
                              itemDescription.SalesVoucherIds,
                              itemDescription.AdjustmentVoucherIds,
                              
                          }
                          into g
                          select new
                          {
                              SalesHeaderId = g.Key.SalesHeaderId,
                              SalesReturnDetailIds = g.Key.SalesReturnDetailIds,
                              CostCenterId = g.Key.CostCenterId,
                              VoucherId = g.Key.VoucherId,
                              SalesDetailIds = g.Key.SalesDetailIds,
                              AdjustmentVoucherIds = g.Key.AdjustmentVoucherIds,
                              ItemDescription = g.Key.Description2,
                              TotalCost = g.Sum(order => order.Field<decimal>("TotalCost")),
                              TotalCostTaxExcluded = g.Sum(order => order.Field<decimal>("TotalCostTaxExcluded")),
                              TotalCostTaxIncluded = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                              TotalPrice = g.Sum(order => order.Field<decimal>("TotalPrice")),
                              TotalPriceTaxExcluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxExcluded")),
                              TotalPriceTaxIncluded = g.Sum(order => order.Field<decimal>("TotalPriceTaxIncluded")),
                              VAT_OutputAmount = g.Sum(order => order.Field<decimal>("VAT_OutputAmount")),
                              Discount = g.Sum(order => order.Field<decimal>("Discount")),
                              FreightOut = g.Sum(order => order.Field<decimal>("FreightOut"))
                          };

            var costingInfo = new List<StockReceivingCostingInfo>();
            bool IsPresent = false;

            int prCount = 0;
            foreach (var srItem in srQuery)
            {
                var costingItemInfo = new StockReceivingCostingInfo();
                IsPresent = true;
                costingItemInfo.SalesHeaderId = srItem.SalesHeaderId;
                costingItemInfo.SalesReturnDetailIds = srItem.SalesReturnDetailIds;
                //costingItemInfo.AR_VoucherIds = rrItem.AR_VoucherIds;
                costingItemInfo.SalesDetailIds = srItem.SalesDetailIds;
                costingItemInfo.AdjustmentVoucherIds = srItem.AdjustmentVoucherIds;
                costingItemInfo.ItemDescription = srItem.ItemDescription;
                costingItemInfo.TotalCost = srItem.TotalCost;
                costingItemInfo.TotalCostTaxExcluded = srItem.TotalCostTaxExcluded;
                costingItemInfo.TotalCostTaxIncluded = srItem.TotalCostTaxIncluded;
                costingItemInfo.TotalPrice = srItem.TotalPrice;
                costingItemInfo.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                costingItemInfo.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                costingItemInfo.VAT_OutputAmount = srItem.VAT_OutputAmount;
                costingItemInfo.Discount = srItem.Discount;
                costingItemInfo.FreightOut = srItem.FreightOut;
                costingItemInfo.CostCenterId = srItem.CostCenterId;
                costingItemInfo.VoucherId = srItem.VoucherId;
                costingInfo.Add(costingItemInfo);
                prCount++;
            }

            var rrSalesReturnQuery = from costingSalesItemInfo in costingInfo
                            group costingSalesItemInfo by new
                            {
                                costingSalesItemInfo.SalesHeaderId,
                               // costingSalesItemInfo,.PurchaseRequestBranchId,
                                costingSalesItemInfo.CostCenterId,
                                costingSalesItemInfo.VoucherId
                            }
                            into h
                            select new
                            {
                                SalesHeaderId = h.Key.SalesHeaderId,
                                //PurchaseRequestBranchId = h.Key.PurchaseRequestBranchId,
                                CostCenterId = h.Key.CostCenterId,
                                VoucherId = h.Key.VoucherId,
                                TotalCost = h.Sum(order => order.TotalCost),
                                TotalCostTaxExcluded = h.Sum(order => order.TotalCostTaxExcluded),
                                TotalCostTaxIncluded = h.Sum(order => order.TotalCostTaxIncluded),
                                TotalPrice = h.Sum(order => order.TotalPrice),
                                TotalPriceTaxExcluded = h.Sum(order => order.TotalPriceTaxExcluded),
                                TotalPriceTaxIncluded = h.Sum(order => order.TotalPriceTaxIncluded),
                                VAT_OutputAmount = h.Sum(order => order.VAT_OutputAmount),
                                Discount = h.Sum(order => order.Discount),
                                FreightOut = h.Sum(order => order.FreightOut)
                            };

            var costingSalesInfoList = new List<StockReceivingCostingInfoBySalesInvoice>();

            foreach (var srSalesItem in rrSalesReturnQuery)
            {
                var costingSalesInfo = new StockReceivingCostingInfoBySalesInvoice();
                costingSalesInfo.SalesHeaderId = srSalesItem.SalesHeaderId;
                //costingSalesInfo.PurchaseRequestBranchId = srSalesItem.PurchaseRequestBranchId;

                costingSalesInfo.TotalCost = srSalesItem.TotalCost;
                costingSalesInfo.TotalCostTaxExcluded = srSalesItem.TotalCostTaxExcluded;
                costingSalesInfo.TotalCostTaxIncluded = srSalesItem.TotalCostTaxIncluded;
                costingSalesInfo.TotalPrice = srSalesItem.TotalPrice;
                costingSalesInfo.TotalPriceTaxExcluded = srSalesItem.TotalPriceTaxExcluded;
                costingSalesInfo.TotalPriceTaxIncluded = srSalesItem.TotalPriceTaxIncluded;
                costingSalesInfo.VAT_OutputAmount = srSalesItem.VAT_OutputAmount;
                costingSalesInfo.Discount = srSalesItem.Discount;
                costingSalesInfo.FreightOut = srSalesItem.FreightOut;
                costingSalesInfo.CostCenterId = srSalesItem.CostCenterId;
                costingSalesInfo.VoucherId = srSalesItem.VoucherId;

                var costingInfo2 = new List<StockReceivingCostingInfo>();
                //bool IsPresent = false;

                foreach (var srItem in costingInfo)
                {
                    if (srItem.SalesHeaderId == srSalesItem.SalesHeaderId && srItem.CostCenterId == srSalesItem.CostCenterId && srItem.VoucherId == srSalesItem.VoucherId)
                    {
                        var costingItemInfo = new StockReceivingCostingInfo();
                        IsPresent = true;
                        costingItemInfo.SalesHeaderId = srItem.SalesHeaderId;
                        //costingItemInfo.PurchaseRequestBranchId = srItem.PurchaseRequestBranchId;
                        //costingItemInfo.PurchaseOrderStockIdAndPrepaymentVoucherId = srItem.PurchaseOrderStockIdAndPrepaymentVoucherId;
                        costingItemInfo.SalesDetailIds = srItem.SalesDetailIds;
                        costingItemInfo.CreditMemoVoucherIds = srItem.CreditMemoVoucherIds;
                        costingItemInfo.ItemDescription = srItem.ItemDescription;
                        costingItemInfo.TotalCost = srItem.TotalCost;
                        costingItemInfo.TotalCostTaxExcluded = srItem.TotalCostTaxExcluded;
                        costingItemInfo.TotalCostTaxIncluded = srItem.TotalCostTaxIncluded;
                        costingItemInfo.TotalPrice = srItem.TotalPrice;
                        costingItemInfo.TotalPriceTaxExcluded = srItem.TotalPriceTaxExcluded;
                        costingItemInfo.TotalPriceTaxIncluded = srItem.TotalPriceTaxIncluded;
                        costingItemInfo.VAT_OutputAmount = srItem.VAT_OutputAmount;
                        costingItemInfo.Discount = srItem.Discount;
                        costingItemInfo.FreightOut = srItem.FreightOut;
                        costingItemInfo.VoucherId = srItem.VoucherId;
                        costingItemInfo.CostCenterId = srItem.CostCenterId;

                        costingInfo2.Add(costingItemInfo);
                    }
                }

                costingSalesInfo.StockSalesItems = costingInfo2;
                costingSalesInfoList.Add(costingSalesInfo);
            }

            return IsPresent ? costingSalesInfoList : null;
        }



        private void duplicateRowEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridView dView;
            dView = this.gridView1.GetDetailView(this.gridView1.FocusedRowHandle, this.gridView1.GetVisibleDetailRelationIndex(this.gridView1.FocusedRowHandle)) as GridView;
            if (dView == null)
                dView = this.gridControl1.DefaultView as GridView;

            if (dView.SelectedRowsCount > 0)
            {
                var selectedRows = dView.GetSelectedRows();

               // var drs = new ArrayList();

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = dView.GetDataRow(selectedRows[i]);
                  //  drs.Add(drv);
                    enterpriseDataset.StockTransactionDetail.ImportRow(drv);
                }
                enterpriseDataset.StockTransactionDetail.AcceptChanges();

               // drs = null;
                selectedRows = null;
            }
        }

        private void repositoryItemCheckEditIsIncludeFreight_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chkItem = (CheckEdit)sender;
            if (chkItem.Checked)
            {

            }
            ((GridView)this.gridControl1.FocusedView).PostEditor();

        }

        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }
        public int? CustomerId { get; set; }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
               // this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
             //   this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }

            this.xpDataViewCostCenter.LoadData();
  
        }

        private void repositoryItemMcSearchLookUpEditCostCenter_BeforePopup(object sender, EventArgs e)
        {
            focusedRow = this.gridView1.GetFocusedRow() as DataRowView;
            if (focusedRow != null)
            {
                if (!Convert.IsDBNull(focusedRow["PurchaseRequestBranchId"]))
                {
                    var filterCriteria1 = new BinaryOperator("HostBranchId", Convert.ToInt32(focusedRow["PurchaseRequestBranchId"]), BinaryOperatorType.Equal);
                    var filterCriteria2 = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);
                    xpDataViewCostCenter.Filter = GroupOperator.And(filterCriteria1, filterCriteria2);
                }
                else
                {
                    var filterCriteria1 = new BinaryOperator("HostBranchId", Convert.ToInt32(Globals.DefaultBranch.BranchId), BinaryOperatorType.Equal);
                    var filterCriteria2 = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);

                    xpDataViewCostCenter.Filter = GroupOperator.And(filterCriteria1, filterCriteria2);
                }
            }
        }

      
    }

}
