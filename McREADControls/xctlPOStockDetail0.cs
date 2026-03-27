using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
//using Enterprise.Types.GeneratedTypes;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using DevExpress.Xpo.DB ;
//usingDB = Enterprise.DB;
using xp = Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Coop;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Drawing;
using Enterprise.Controls.Helpers;
using DevExpress.DataProcessing;
using DevExpress.Utils.Menu;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Linq;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.SMSMessaging;
using System.Collections;
using DevExpress.Web.Internal.XmlProcessor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Enterprise.Controls.DerivedClasses;
using DevExpress.XtraSpreadsheet.Model;
using DevExpress.Spreadsheet;
using DevExpress.XtraTreeList.Data;
using System.Globalization;
using McREAD.GlobalClasses;
using DevExpress.XtraDiagram.Base;
//using Microsoft.Office.Interop.Outlook;
using DevExpress.XtraScheduler.Native;
using Enterprise.Types.Generated.XPO.HelperClasses;
//using Enterprise.DB;

namespace Enterprise.Controls
{
    public partial class xctlPOStockDetail : DevExpress.XtraEditors.XtraUserControl
    {
        bool isUnitCostTaxIncluded;
        bool isTaxIncluded;
        private Boolean _HasPOItems = false;
        private Session _Session = new Session();

        bool isTaxInclude;
        xp.Provider currentProvider;
        xp.Personnel currentPersonnel;
        xp.Contact currentContact;
        xp.Branch currentBranch;
        Member currentMember;
        xp.Customer currentCustomer;
        private List<int> deletedRows = null;

        xp.PurchaseOrderDetailForStock purchaseOrderDetailForStock;

        xp.Brand brandName;

        private xp.Package package;
        private List<xp.Package> _PackageList;


        public Boolean IsSaved
        {
            get;
            set;
        }
        public int StockCount
        {
            get;
            set;
        }

        public bool IsBundleMode
        {
            get;
            set;
        }

        public string formName
        {
            get;
            set;
        }

        #region "Seller Info"
        public xp.Customer CurrentCustomer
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


        public xp.Branch CurrentBranch
        {
            get { return currentBranch; }
            set
            {
                currentBranch = value;
            }
        }


        public xp.Contact CurrentContact
        {
            get { return currentContact; }
            set
            {
                currentContact = value;
            }
        }


        public xp.Personnel CurrentPersonnel
        {
            get { return currentPersonnel; }
            set
            {
                currentPersonnel = value;
            }
        }

        public xp.Provider CurrentProvider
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

        #endregion


        public bool IsTaxIncluded
        {
            get { return isTaxIncluded; }
            set
            {
                isTaxIncluded = value;
            }
        }


        public bool IsUnitCostTaxIncluded
        {
            get { return isUnitCostTaxIncluded; }
            set
            {
                isUnitCostTaxIncluded = value;
            }
        }


        //    AutoHeightHelper helper;

        public List<xp.Package> PackageList
        {
            get { return _PackageList; }
            set { _PackageList = value; }
        }

        private Decimal _TotalAmount;
        public Decimal TotalAmount
        {
            get { return _TotalAmount; }
            set
            {
                _TotalAmount = value;
            }
        }


        public Boolean HasPOItems
        {
            get { return _HasPOItems; }
            set
            {
                _HasPOItems = value;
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

        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }

        RepositoryItemTextEdit repositoryItemTextEditReadOnly = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
        bool IsPackaged = false;


        //    RepositoryItemTextEdit repositoryItemPackageIdEditReadOnly = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();


        public xctlPOStockDetail()
        {
            InitializeComponent();
            repositoryItemTextEditReadOnly.Name = "repositoryItemTextEditReadOnly";
            repositoryItemTextEditReadOnly.ReadOnly = true;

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
                Globals.ComputeCost(ref dr);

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

                Globals.ComputeCost(ref dr);

            }

        }

        public void RemovePrimaryKeys()
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["Primary_Key"]))
                {
                    drStock["Primary_Key"] = DBNull.Value;
                }
            }
        }

        public bool IsValid()
        {
            bool isValid = true;
            string message = string.Empty;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (Convert.IsDBNull(drStock["StockId"]))
                {
                    message = "Stock Id# is required";
                    isValid = false;
                    break;
                }
                if (Convert.IsDBNull(drStock["UnitCost"]))
                {
                    message = "Unit Cost is required";
                    isValid = false;
                    break;
                }
                if (Convert.IsDBNull(drStock["Quantity"]))
                {
                    message = "Quantity is required";
                    isValid = false;
                    break;
                }
                if (Convert.IsDBNull(drStock["UnitOfMeasure"]))
                {
                    message = "Unit of Measure is required";
                    isValid = false;
                    break;
                }

            }
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return isValid;
        }


        public void SaveToPODetailsforStock(Int32 purchaseOrderID, Session session)
        {
            decimal totalAmount = 0;

            this.enterpriseDataset.AcceptChanges();
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                purchaseOrderDetailForStock = new xp.PurchaseOrderDetailForStock(session);
                if (drStock["Primary_Key"] != null)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        var id = drStock["Primary_Key"];
                        purchaseOrderDetailForStock = purchaseOrderDetailForStock.Load(Convert.ToInt32(drStock["Primary_Key"]));
                    }
                // purchaseOrderDetailForStock.QuantityServed = 0;

                if (!Convert.IsDBNull(drStock["IsSelected"]))
                {
                    if (Convert.ToBoolean(drStock["IsSelected"]))
                    {
                        if (Convert.IsDBNull(drStock["StockId"]))
                        {
                            //Get stock definition details 
                            xp.Stock stock = new xp.Stock(session);
                            Int32 nBrandId = 0;
                            string strSpecs = "";
                            if (!Convert.IsDBNull(drStock["Specs"]))
                                strSpecs = drStock["Specs"].ToString();
                            if (!Convert.IsDBNull(drStock["BrandId"]))
                                nBrandId = Convert.ToInt32(drStock["BrandId"]);
                            Int32 newStockId;
                            if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                                newStockId = AddIfNotExist(nBrandId, drStock["UnitOfMeasure"].ToString(), strSpecs, Convert.ToInt32(drStock["StockGenericDescriptionId"]));
                            else
                                newStockId = AddIfNotExist(nBrandId, drStock["UnitOfMeasure"].ToString(), strSpecs, Convert.ToString(drStock["Description"]));

                            if (newStockId != 0)
                                drStock["StockId"] = newStockId;
                            stock = null;
                        }

                        purchaseOrderDetailForStock.PurchaseOrderId = purchaseOrderID;

                        // to identify total prepayment for each branch
                        if (!Convert.IsDBNull(drStock["PurchaseRequestBranchId"]))
                            purchaseOrderDetailForStock.PurchaseRequestBranchId = Convert.ToInt32(drStock["PurchaseRequestBranchId"]);

                        if (!Convert.IsDBNull(drStock["IsPurchaseRequestBranchPaid"]))
                            purchaseOrderDetailForStock.IsPurchaseRequestBranchPaid = Convert.ToBoolean(drStock["IsPurchaseRequestBranchPaid"]);

                        if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                            purchaseOrderDetailForStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);


                        if (!Convert.IsDBNull(drStock["StockQuotationId"]))
                            purchaseOrderDetailForStock.StockQuotationId = Convert.ToInt32(drStock["StockQuotationId"]);

                        if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                            purchaseOrderDetailForStock.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                        if (!Convert.IsDBNull(drStock["StockId"]))
                            purchaseOrderDetailForStock.StockId = Convert.ToInt32(drStock["StockId"]);
                        if (!Convert.IsDBNull(drStock["UnitOfMeasure"]))
                            purchaseOrderDetailForStock.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                        if (!Convert.IsDBNull(drStock["BrandId"]))
                            purchaseOrderDetailForStock.StockBrandId = Convert.ToInt32(drStock["BrandId"]);
                        if (!Convert.IsDBNull(drStock["PackageId"]))
                            purchaseOrderDetailForStock.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        if (!Convert.IsDBNull(drStock["RetailPrice"]))
                            purchaseOrderDetailForStock.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                        if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                            purchaseOrderDetailForStock.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);
                        if (!Convert.IsDBNull(drStock["UnitCost"]))
                            purchaseOrderDetailForStock.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        if (!Convert.IsDBNull(drStock["UnitCostTax"]))
                            purchaseOrderDetailForStock.UnitCostTax = Convert.ToDecimal(drStock["UnitCostTax"]);
                        if (!Convert.IsDBNull(drStock["UnitCostIsTaxIncluded"]))
                            purchaseOrderDetailForStock.UnitCostIsTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["UnitCostTaxIncluded"]))
                            purchaseOrderDetailForStock.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["UnitCostTaxExcluded"]))
                            purchaseOrderDetailForStock.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                        if (!Convert.IsDBNull(drStock["Quantity"]))
                            purchaseOrderDetailForStock.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                        if (!Convert.IsDBNull(drStock["TotalCost"]))
                            purchaseOrderDetailForStock.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                        if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                            purchaseOrderDetailForStock.PackedUnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                        if (!Convert.IsDBNull(drStock["PackedUnitCostTax"]))
                            purchaseOrderDetailForStock.PackedUnitCostTax = Convert.ToDecimal(drStock["PackedUnitCostTax"]);
                        if (!Convert.IsDBNull(drStock["PackedUnitCostTaxExcluded"]))
                            purchaseOrderDetailForStock.PackedUnitCostTaxExcluded = Convert.ToDecimal(drStock["PackedUnitCostTaxExcluded"]);
                        if (!Convert.IsDBNull(drStock["PackedUnitCostTaxIncluded"]))
                            purchaseOrderDetailForStock.PackedUnitCostTaxIncluded = Convert.ToDecimal(drStock["PackedUnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                            purchaseOrderDetailForStock.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["TotalCostTaxExcluded"]))
                            purchaseOrderDetailForStock.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                        if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                            purchaseOrderDetailForStock.PackedTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);

                        if (!Convert.IsDBNull(drStock["PackedQty"]))
                        {
                            purchaseOrderDetailForStock.PackedQty = Convert.ToInt32(drStock["PackedQty"]);
                            if (purchaseOrderDetailForStock.PackedQty >= 1)
                            {
                                if (!Convert.IsDBNull(drStock["PackedTotalCostTaxIncluded"]) && !Convert.IsDBNull(drStock["PackedQty"]))
                                    purchaseOrderDetailForStock.TotalCostTaxIncluded = Convert.ToDecimal(drStock["PackedUnitCostTaxIncluded"]) * Convert.ToDecimal(drStock["PackedQty"]);
                                if (!Convert.IsDBNull(drStock["PackedTotalCostTaxExcluded"]) && !Convert.IsDBNull(drStock["PackedQty"]))
                                    purchaseOrderDetailForStock.TotalCostTaxExcluded = Convert.ToDecimal(drStock["PackedUnitCostTaxExcluded"]) * Convert.ToDecimal(drStock["PackedQty"]);

                            }
                        }

                        if (!Convert.IsDBNull(drStock["VAT_InputAmount"]))
                            purchaseOrderDetailForStock.VATAmount = Convert.ToDecimal(drStock["VAT_InputAmount"]);
                        if (!Convert.IsDBNull(drStock["DeliveryPlace"]))
                            purchaseOrderDetailForStock.DeliveryPlace = Convert.ToString(drStock["DeliveryPlace"]);
                        if (!Convert.IsDBNull(drStock["Remarks"]))
                            purchaseOrderDetailForStock.Remarks = Convert.ToString(drStock["Remarks"]);

                        if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                            purchaseOrderDetailForStock.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["UnitCostIsTaxIncluded"]))
                            purchaseOrderDetailForStock.IsUnitCostTaxIncluded = Convert.ToBoolean(drStock["UnitCostIsTaxIncluded"]);
                        if (purchaseOrderDetailForStock.PackedQtyServed >= purchaseOrderDetailForStock.PackedQty || purchaseOrderDetailForStock.QuantityServed >= purchaseOrderDetailForStock.Quantity)
                        purchaseOrderDetailForStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served );
                        if ((purchaseOrderDetailForStock.PackedQtyServed > 0 && purchaseOrderDetailForStock.PackedQtyServed < purchaseOrderDetailForStock.PackedQty ) || ( purchaseOrderDetailForStock.Quantity  > 0 && purchaseOrderDetailForStock.QuantityServed < purchaseOrderDetailForStock.Quantity))
                            purchaseOrderDetailForStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
                        if (purchaseOrderDetailForStock.PackedQtyServed == 0 || purchaseOrderDetailForStock.QuantityServed == 0)
                            purchaseOrderDetailForStock.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

                        if (!Convert.IsDBNull(drStock["CostCenterId"]))
                            purchaseOrderDetailForStock.CostCenterId = Convert.ToInt32(drStock["CostCenterId"]);



                        purchaseOrderDetailForStock.Save();
                        purchaseOrderDetailForStock.Reload();

                        drStock["PurchaseOrderStockId"] = purchaseOrderDetailForStock.PurchaseOrderStockId;


                        if (purchaseOrderDetailForStock.PurchaseRequestDetailId != null)
                        {
                            xp.PurchaseRequestDetail prDetail = xp.PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(purchaseOrderDetailForStock.PurchaseRequestDetailId), session: session);
                            prDetail.LastPurchaseDetailForStockId = purchaseOrderDetailForStock.PurchaseOrderStockId;
                            prDetail.Save();
                            prDetail.Reload();
                            prDetail = null;
                        }

                        totalAmount += Convert.ToDecimal(purchaseOrderDetailForStock.TotalCostTaxIncluded);

                        IsSaved = true;

                    }
                    else // if not selected, clear reference to purchase request and delete PO item
                    {
                        if (purchaseOrderDetailForStock.PurchaseOrderStockId > 0)
                        {
                            if (purchaseOrderDetailForStock.PurchaseRequestDetailId != null)
                            {
                                purchaseOrderDetailForStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                                xp.PurchaseRequestDetail prDetail = xp.PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(purchaseOrderDetailForStock.PurchaseRequestDetailId), session: session);
                                prDetail.LastPurchaseDetailForStockId = null;
                                prDetail.LastPrepaymentVoucherId = null;
                                prDetail.Save();
                                prDetail.Reload();
                            }
                            purchaseOrderDetailForStock.Delete();
                            purchaseOrderDetailForStock.Session.PurgeDeletedObjects();
                        }
                    }
                }
                else
                {
                    if (purchaseOrderDetailForStock.PurchaseOrderStockId > 0)
                    {
                        if (purchaseOrderDetailForStock.PurchaseRequestDetailId != null)
                        {
                            purchaseOrderDetailForStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                            xp.PurchaseRequestDetail prDetail = xp.PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(purchaseOrderDetailForStock.PurchaseRequestDetailId), session: session);
                            prDetail.LastPurchaseDetailForStockId = null;
                            prDetail.LastPrepaymentVoucherId = null;
                            prDetail.Save();
                            prDetail.Reload();
                        }

                        purchaseOrderDetailForStock.Delete();
                        purchaseOrderDetailForStock.Session.PurgeDeletedObjects();
                    }
                }
            }

            this.TotalAmount = totalAmount;
        }


        public object GeneratePrepaymentVoucher(EnterpriseDataset dataset, PurchaseOrder purchaseOrder, Session session, out string vouchersAffected)
        {
            vouchersAffected = string.Empty;

            DocumentLog docLog = new DocumentLog(session);
            int? prepaymentVoucherDocumentId = null;
            Provider provider = Provider.GetByProviderId((int)purchaseOrder.ProviderId, session);
            //PurchaseOrder purchaseOrder;
            DocumentInfoView PODocInfo = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId, session);
            TransactionLog transLog;
            transLog = new TransactionLog(session);

            DocumentLog docLogCV = null;

            string previousPrepaymentVoucherDocumentIds = purchaseOrder.CheckVoucherDocumentIds == null ? string.Empty : purchaseOrder.CheckVoucherDocumentIds;
            purchaseOrder.CheckVoucherDocumentIds = null;
            int lastPurchaseRequestBranchId = 0;
            int lastPrepaymentVoucherId = 0;


            foreach (DataRow row in dataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;
                if (Convert.IsDBNull(row["IsPrepayment"]))
                    row["IsPrepayment"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                    row["VoucherId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseOrderStockId"]))
                {
                    row["PurchaseOrderStockId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
            }

            #region "PRBranch Voucher"
            //Remove voucherId from po Items that pre pre payments were deactivated and possibly cancel the the prepayment voucher if not used by other Po items
            var poItemsWithPrepaymentQuery = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                             where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && StockTransactionDetail.Field<int>("VoucherId") > 0 && StockTransactionDetail.Field<bool>("IsPrepayment") == false
                                             group StockTransactionDetail by new
                                             {
                                                 StockTransactionDetail.PurchaseRequestBranchId,
                                                 StockTransactionDetail.CostCenterId,
                                                 StockTransactionDetail.VoucherId,
                                             };

            var POItemsWithPrepaymentRows = poItemsWithPrepaymentQuery.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,

            });

            var poItemsWithPrepaymentLinkToMasterQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                         join child in POItemsWithPrepaymentRows on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId } //parent.PurchaseRequestBranchId equals child.PurchaseRequestBranchId
                                                         where parent.Field<Boolean>("IsSelected") && parent.Field<int>("VoucherId") > 0 && parent.Field<bool>("IsPrepayment") == false
                                                         select new { parent, child };

            //remove voucherid
            foreach (var item in poItemsWithPrepaymentLinkToMasterQuery)
            {

                item.parent.VoucherId = 0;
                var poItmId = Convert.ToInt32(item.parent.PurchaseOrderStockId);
                var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);
                if (poItem == null)
                    if (poItem.PrepaymentVoucherId != null)
                    {
                        var qry = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                  where StockTransactionDetail.Field<int>("VoucherId") == poItem.PrepaymentVoucherId && StockTransactionDetail.Field<bool>("IsPrepayment") == true
                                  select StockTransactionDetail;

                        bool IsPrepaymentUsed = false;
                        foreach (var poItemWithTheSaveVoucherId in qry)
                        {
                            IsPrepaymentUsed = true;
                            break;
                        }

                        if (!IsPrepaymentUsed)
                        {
                            xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));
                            if (!voucherAffectedByBranchRemoval.IsCancelled)
                            {
                                decimal PrepaymentAmount = 0;
                                var docPrePaymentCVInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);

                                CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherAffectedByBranchRemoval.VoucherId);
                                if (prePaymentChk != null)
                                    PrepaymentAmount = prePaymentChk.CheckAmount;

                                if (prePaymentChk.CheckNumber == null)
                                    prePaymentChk.CheckNumber = string.Empty;
                                if (voucherAffectedByBranchRemoval.IsChecked || voucherAffectedByBranchRemoval.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                {
                                    //do not Cancel prepayment Voucher which has check number already supplied
                                    vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                                }
                                else //Cancel Prepayment voucher which not yet processed
                                {
                                    Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Prepayment removed from " + PODocInfo.DocNo);
                                    purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherAffectedByBranchRemoval.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                    purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                }
                            }
                        }


                        poItem.PrepaymentVoucherId = null;
                        poItem.CostCenterId = null;
                        poItem.Save();
                        poItem.Reload();
                    }
            }

            //assign the same prepayment voucher for items newly added
            var poItemsWithNoPreviousPrepaymentCV = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                                    where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && StockTransactionDetail.Field<int>("VoucherId") > 0 && StockTransactionDetail.Field<bool>("IsPrepayment") == true
                                                    group StockTransactionDetail by new
                                                    {
                                                        StockTransactionDetail.PurchaseRequestBranchId,
                                                        StockTransactionDetail.CostCenterId,
                                                        StockTransactionDetail.VoucherId
                                                    };

            var poItemRowsWithNoPreviousPrepaymentCV = poItemsWithNoPreviousPrepaymentCV.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,

            });

            //  in query1 on new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseRequestBranchId, itemDescription.VoucherId }



            var voucherToBeCreatedQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                          join child in poItemRowsWithNoPreviousPrepaymentCV on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId }
                                          where parent.Field<Boolean>("IsSelected") && parent.Field<int>("VoucherId") == 0
                                          select new { parent, child };

            //assign same voucherId from other items with the same PR BranchId
            foreach (var item in voucherToBeCreatedQuery)
            {
                if (item.parent.IsPrePayment)
                    item.parent.VoucherId = Convert.ToInt32(item.child.VoucherId);

            }

            var poItemsWithPreviouslyAssignedPrepaymentCV = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                            where parent.Field<Boolean>("IsSelected") && parent.Field<int>("VoucherId") > 0
                                                            select new { parent };


            //assign same voucherId from other items with the same PR BranchId
            int previousVoucherId = 0;
            foreach (var item in poItemsWithPreviouslyAssignedPrepaymentCV)
            {
                int voucherId = Convert.ToInt32(item.parent.VoucherId);
                //if current voucher hostbranch is not equal to assign requesting branch
                if (xp.VoucherHeader.GetByVoucherId(voucherId, session).HostBranchId != item.parent.PurchaseRequestBranchId)
                {
                    bool isVoucherPresent = false;
                    foreach (var itm in poItemsWithPreviouslyAssignedPrepaymentCV)
                    {
                        if (item.parent.PurchaseRequestBranchId == itm.parent.PurchaseRequestBranchId && item.parent.VoucherId != itm.parent.VoucherId)
                        {
                            int innerVoucherId = Convert.ToInt32(itm.parent.VoucherId);
                            if (xp.VoucherHeader.GetByVoucherId(innerVoucherId, session).HostBranchId == itm.parent.PurchaseRequestBranchId)
                            {
                                previousVoucherId = item.parent.VoucherId;
                                item.parent.VoucherId = itm.parent.VoucherId;
                                isVoucherPresent = true;
                                break;
                            }
                        }
                    }
                    if (!isVoucherPresent)
                    {
                        item.parent.VoucherId = 0;
                    }
                }
            }

            if (previousVoucherId > 0)
            {
                bool isExist = false;
                foreach (var item in poItemsWithPreviouslyAssignedPrepaymentCV)
                {
                    int voucherId = Convert.ToInt32(item.parent.VoucherId);
                    //if current voucher hostbranch is not equal to assign requesting branch
                    if (item.parent.VoucherId == previousVoucherId)
                    {
                        isExist = true;
                        break;
                    }
                }
                if (!isExist)
                {




                }
            }
            #endregion  "PRBranch Voucher"


            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId

                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentAmount = c.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + string.Format("{0:0000000}", x.Field<int>("VoucherId")))), //No uses yet for field VoucherId
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            // joined into to be included
            var query = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                        join itemDescription in query1 on
                        new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId }
                        equals
                        new { itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId }
                        where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                        group StockTransactionDetail by new
                        {
                            StockTransactionDetail.PurchaseRequestBranchId,
                            StockTransactionDetail.CostCenterId,
                            StockTransactionDetail.VoucherId,
                            itemDescription.Description2,
                            itemDescription.PurchaseOrderStockIds
                        }
                        into g
                        select new
                        {
                            PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                            CostCenterId = g.Key.CostCenterId,
                            PrepaymentVoucherId = g.Key.VoucherId,
                            ItemDescription = g.Key.Description2,
                            PurchaseOrderStockIds = g.Key.PurchaseOrderStockIds,
                            PrepaymentAmount = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),

                        };

            decimal totalPrepayment = 0;
            decimal prePaymentAmount = 0;


            foreach (var order in query)
            {
                if (order != null)
                {
                    prePaymentAmount = order.PrepaymentAmount;
                    Branch branch = null;
                    branch = Branch.GetByBranchId(id: order.PurchaseRequestBranchId, session: session);
                    bool IsEdit = false;
                    bool IsDataChanged = false;

                    if (branch != null)
                    {
                        xp.VoucherHeader voucherHeader = null;
                        var companyAccountSetup = CompanyAccountingSetup.GetByCompanyId(branch.CompanyId, branch.BranchId);

                        string[] purchaseOrderItemIDs = order.PurchaseOrderStockIds.Split(',');

                        int prePaymentVoucherId = 0;
                        bool isNoVoucherDetected = false;
                        int lastVoucherId = 0;

                        foreach (string n in purchaseOrderItemIDs)
                        {
                            prePaymentVoucherId = Convert.ToInt32(n.Substring(n.IndexOf(':') + 1));

                            if (prePaymentVoucherId > 0)
                            {
                                lastVoucherId = prePaymentVoucherId;
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(lastVoucherId));

                                if (voucherHeader != null)
                                {
                                    if (!voucherHeader.IsCancelled)
                                    {
                                        if (voucherHeader.ProviderId != purchaseOrder.ProviderId)
                                        {
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherHeader, "Supplier was changed in " + PODocInfo.DocNo);
                                            var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(lastVoucherId), session);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(docCVOldInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), " Cancelled and removed Voucher " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                            //purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                            voucherHeader = null;
                                            isNoVoucherDetected = true;
                                        }
                                    }
                                    else
                                    {
                                        voucherHeader = null;
                                        isNoVoucherDetected = true;
                                    }

                                }

                                if (isNoVoucherDetected)
                                    break;
                            }
                            else
                                isNoVoucherDetected = true;
                        }


                        //create new voucher if no voucher is detected
                        if (order.PrepaymentVoucherId == 0 || isNoVoucherDetected)
                        {
                            //prepaymentVoucherDocumentId = 0;// this.purchaseOrder.CheckVoucherDocumentId;
                            docLogCV = new DocumentLog(session);

                            // voucherHeader = VoucherHeader.GetByVoucherId(order.PrepaymentVoucherId, session: session);
                            // docLogCV = new DocumentLog(session);

                            prepaymentVoucherDocumentId = docLogCV.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode, Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), purchaseOrder.TransactionDate, branchId: branch.BranchId);
                            voucherHeader = new xp.VoucherHeader(session);
                            voucherHeader.DocumentId = Convert.ToInt32(prepaymentVoucherDocumentId);
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Entry", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: prepaymentVoucherDocumentId);
                        }
                        //edit voucher if voucher is detected
                        else
                        {
                            IsEdit = true;

                            if (lastVoucherId > 0)
                            {
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(lastVoucherId));
                            }
                            else
                            {
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(order.PrepaymentVoucherId));
                            }

                            prepaymentVoucherDocumentId = voucherHeader.DocumentId;
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);

                            if (voucherHeader.TotalAmount != order.PrepaymentAmount)
                            {
                                IsDataChanged = true;
                                var chk = CheckRegister.GetByVoucherId((int)voucherHeader.VoucherId, session);
                                if (chk != null)
                                    if (chk.CheckNumber != null)
                                        if (chk.CheckNumber.Trim() != string.Empty)
                                        {
                                            //check voucher prepayment matched with the prepayment amount
                                            if (voucherHeader.TotalAmount < order.PrepaymentAmount)
                                            {
                                                //prePaymentAmount = order.PrepaymentAmount - voucherHeader.TotalAmount;
                                                ////prepaymentVoucherDocumentId = 0;// this.purchaseOrder.CheckVoucherDocumentId;
                                                //docLogCV = new DocumentLog(session);

                                                //// voucherHeader = VoucherHeader.GetByVoucherId(order.PrepaymentVoucherId, session: session);
                                                //// docLogCV = new DocumentLog(session);

                                                //prepaymentVoucherDocumentId = docLogCV.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode, Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), purchaseOrder.TransactionDate, branchId: branch.BranchId);
                                                //voucherHeader = new VoucherHeader(session);
                                                //voucherHeader.DocumentId = Convert.ToInt32(prepaymentVoucherDocumentId);
                                                //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Entry", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: prepaymentVoucherDocumentId);
                                                throw new Exception("Attempted to increase check amount in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + " which is already processed. please correct");

                                            }
                                            else
                                            {
                                                throw new Exception("Attempted to decrease check amount in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + " which is already processed. please correct");
                                            }
                                            //var pers = PersonnelView.GetByPersonnelId(10029);
                                            //if (pers.Phone != null)
                                            //    if ((pers.Phone.Trim() != string.Empty))
                                            //    {
                                            //        string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + PrepaymentAmount +
                                            //         "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)prepaymentVoucherDocumentId).DocNo + "/" +
                                            //                   Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo;
                                            //        SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: branch.BranchId, isSystemGenerated: true, session: session);
                                            //    }
                                        }
                            }

                        }


                        if (!voucherHeader.IsChecked && (IsDataChanged || !IsEdit))
                        {
                            voucherHeader.Particulars = "Pre-payment for purchases with PO reference ->" + PODocInfo.DocNo + ", " + order.ItemDescription;

                            docLogCV = DocumentLog.GetByDocumentId(Convert.ToInt32(prepaymentVoucherDocumentId), session: session);

                            //store CV doc ID in purchase Order

                            //  if (purchaseOrder.CheckVoucherDocumentId == null)
                            //      purchaseOrder.CheckVoucherDocumentId = prepaymentVoucherDocumentId;

                            //create voucher header

                            voucherHeader.VoucherNumber = docLogCV.DocNo;
                            voucherHeader.TransactionId = transLog.TransactionId;
                            voucherHeader.TransactionDate = purchaseOrder.TransactionDate; //.AddDays(this.purchaseOrder.PaymentTerm);
                            voucherHeader.ProviderId = purchaseOrder.ProviderId;

                            voucherHeader.Name = provider.ProviderName;
                            voucherHeader.DatePrepared = DateTime.Now;
                            voucherHeader.IsValidated = false;
                            voucherHeader.IsCancelled = false;
                            voucherHeader.IsForLiquidation = true;
                            voucherHeader.HostBranchId = branch.BranchId;
                            voucherHeader.TotalAmount = Convert.ToDecimal(prePaymentAmount);
                            if (order.CostCenterId > 0)
                                voucherHeader.CostCenterId = order.CostCenterId;
                            //voucherHeader.PreparedBy = Enterprise.lOGpersonnel.Fullname ;
                            voucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

                            voucherHeader.Save();
                            voucherHeader.Reload();


                            var vDtls = xp.VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);

                            //edit voucher details
                            if (vDtls.Count > 0)
                            {
                                foreach (xp.VoucherDetail vDetail in vDtls)
                                {
                                    if (vDetail.Debit > 0)
                                    {
                                        vDetail.TransactionDate = voucherHeader.TransactionDate;
                                        vDetail.ProviderId = voucherHeader.ProviderId;
                                        vDetail.IsCancelled = false;
                                        vDetail.Debit = Convert.ToDecimal(prePaymentAmount);
                                        vDetail.Credit = 0;
                                        vDetail.AccountId = Convert.ToInt32(companyAccountSetup.AdvancesToSupplierId);
                                        if (voucherHeader.CostCenterId != null)
                                            if (Convert.ToInt32(voucherHeader.CostCenterId) > 0)
                                                vDetail.CostCenterId = voucherHeader.CostCenterId;
                                        vDetail.Save();
                                        vDetail.Reload();
                                    }

                                    if (vDetail.Credit > 0)
                                    {
                                        //vDetail.VoucherId = voucherHeader.VoucherId;
                                        vDetail.TransactionDate = voucherHeader.TransactionDate;
                                        //vDetail.ProviderId = voucherHeader.ProviderId;
                                        vDetail.IsCancelled = false;
                                        vDetail.Debit = 0;
                                        vDetail.Credit = Convert.ToDecimal(prePaymentAmount);
                                        vDetail.AccountId = (int)companyAccountSetup.CashOnBankId;
                                        if (voucherHeader.CostCenterId != null)
                                            if (Convert.ToInt32(voucherHeader.CostCenterId) > 0)
                                                vDetail.CostCenterId = voucherHeader.CostCenterId;
                                        vDetail.Save();
                                        vDetail.Reload();
                                    }
                                }
                            }
                            //create voucher details                          
                            else
                            {
                                //create voucher debit detail entry
                                xp.VoucherDetail vDtl = new xp.VoucherDetail();
                                vDtl.VoucherId = voucherHeader.VoucherId;
                                vDtl.TransactionDate = voucherHeader.TransactionDate;
                                vDtl.ProviderId = voucherHeader.ProviderId;
                                vDtl.IsCancelled = false;
                                vDtl.Debit = Convert.ToDecimal(prePaymentAmount);
                                vDtl.Credit = 0;
                                vDtl.AccountId = Convert.ToInt32(companyAccountSetup.AdvancesToSupplierId);
                                vDtl.Save();
                                vDtl.Reload();

                                //create credit voucher detail entry
                                vDtl.VoucherDetailId = 0;
                                vDtl.Debit = 0;
                                vDtl.Credit = Convert.ToDecimal(prePaymentAmount);
                                //if (accSetup.IsCreditPurchasesToCV || PurchaseOrder.PaymentTerm == 0)
                                vDtl.AccountId = companyAccountSetup.CashOnBankId;
                                //else
                                //    voucherDetail.AccountId = accSetup.AccountsPayableId;
                                vDtl.Save();
                                vDtl.Reload();

                            }

                            Bank bank = Bank.GetBankByAccountId(companyAccountSetup.CashOnBankId);

                            CheckRegister PaymentCheck = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);

                            if (PaymentCheck == null)
                            {
                                PaymentCheck = new CheckRegister(session);
                                PaymentCheck.VoucherId = voucherHeader.VoucherId;
                            }
                            PaymentCheck.VoucherNumber = docLogCV.DocNo;
                            PaymentCheck.ProviderId = voucherHeader.ProviderId;
                            PaymentCheck.BankId = bank.BankId;
                            PaymentCheck.Payee = voucherHeader.Name;
                            PaymentCheck.PayingBank = bank.BankName;
                            if (PaymentCheck.CheckNumber == string.Empty)
                                PaymentCheck.CheckNumber = "";
                            if (PaymentCheck.CheckDate != DateTime.MinValue)
                            {

                            }
                            else
                                PaymentCheck.CheckDate = DateTime.MinValue; // this.purchaseOrder.TransactionDate.AddDays(this.purchaseOrder.PaymentTerm);
                            PaymentCheck.CheckAmount = prePaymentAmount;
                            PaymentCheck.Save();
                            PaymentCheck.Reload();

                            bank = null;
                        }
                        else
                        {
                            //Voucher is already checked


                        }

                        purchaseOrder.UpdateCheckVoucherDocumentIds(voucherHeader.DocumentId);

                        totalPrepayment += prePaymentAmount;


                        string[] numss = order.PurchaseOrderStockIds.Split(',');

                        foreach (string n in numss)
                        {
                            var poItmId = Convert.ToInt32(n.Substring(0, n.IndexOf(':')));
                            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                //if voucher was changed
                                if (Convert.ToInt32(poItem.PrepaymentVoucherId) != voucherHeader.VoucherId)
                                {
                                    int previousSavedVoucherId = Convert.ToInt32(poItem.PrepaymentVoucherId);
                                    var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);
                                    var docCVNewInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(voucherHeader.VoucherId), session);


                                    if (docCVOldInfo != null)
                                        transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " changed Voucher from " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId) + " to " + docCVNewInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVNewInfo.DocumentId), "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                    else
                                        transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), description: PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + $" New {docCVNewInfo.DocNo} w/ Doc ID#: {string.Format("{0:0000000}", docCVNewInfo.DocumentId)}", "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);


                                    //use LINQ to update the grid
                                    var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                 where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                 select POItem;

                                    foreach (var item in result)
                                    {
                                        item.VoucherId = voucherHeader.VoucherId;   //clear prepayment Voucher in stocktransaction detail
                                    }

                                    poItem.PrepaymentVoucherId = voucherHeader.VoucherId;
                                    poItem.Save();
                                    poItem.Reload();
                                }
                            }
                            else
                            {
                                //use LINQ to update the grid
                                var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                             where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                             select POItem;

                                foreach (var item in result)
                                {
                                    item.VoucherId = voucherHeader.VoucherId;   //clear prepayment Voucher in stocktransaction detail
                                }
                                poItem.PrepaymentVoucherId = voucherHeader.VoucherId;
                                poItem.Save();
                                poItem.Reload();
                            }
                        }

                        voucherHeader = null;

                        docLogCV = null;
                    }
                    else
                    {
                        string[] numss = order.PurchaseOrderStockIds.Split(',');
                        decimal totalPrepaymentToCancel = prePaymentAmount;
                        foreach (string n in numss)
                        {
                            var poItmId = Convert.ToInt32(n.Substring(0, n.IndexOf(':')));
                            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                if (poItem.IsPurchaseRequestBranchPaid)
                                    MessageBox.Show("Cannot remove prepayment because it was already paid to the supplier");
                                else
                                {
                                    xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));

                                    //if voucher was changed                             
                                    //Cancel affected prepayment voucher

                                    if (!voucherAffectedByBranchRemoval.IsCancelled)
                                    {
                                        bool isOKToProceedCancelVoucher = true;
                                        if (voucherAffectedByBranchRemoval.IsChecked)
                                        {
                                            MessageBox.Show("Cannot remove prepayment because it was already marked CHECKED.");
                                            isOKToProceedCancelVoucher = false;
                                        }
                                        else
                                        {
                                            if (voucherAffectedByBranchRemoval.TotalAmount != totalPrepaymentToCancel)
                                            {
                                                //check if other PO items used the same prepayment voucher
                                                XPCollection prepaymentVoucher = PurchaseOrderDetailForStock.GetByPrepaymentVoucherId(Convert.ToInt32(voucherAffectedByBranchRemoval.VoucherId), session: session);
                                                if (prepaymentVoucher.Count > 1)
                                                {
                                                    //use LINQ to update the grid
                                                    var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                                 where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                                 select POItem;

                                                    foreach (var item in result)
                                                    {
                                                        item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                                    }
                                                    // if used by other PO items
                                                    //clear this this voucher from this PO Item only but do not cancel voucher
                                                    totalPrepaymentToCancel -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                                    isOKToProceedCancelVoucher = false;
                                                    poItem.PurchaseRequestBranchId = null;
                                                    poItem.PrepaymentVoucherId = null;
                                                    poItem.Save();
                                                    poItem.Reload();
                                                    isOKToProceedCancelVoucher = false;
                                                }
                                                else
                                                {
                                                    if (prepaymentVoucher.Count == 1)
                                                    {
                                                        // if only one PO item is used by this prepayment voucher
                                                        isOKToProceedCancelVoucher = true;
                                                    }
                                                    else
                                                    {
                                                        isOKToProceedCancelVoucher = false;
                                                        //if Total Prepayment involves more than 1 prepayment vouchers
                                                    }
                                                }
                                                IsDataChanged = true;
                                                var chk = CheckRegister.GetByVoucherId((int)voucherAffectedByBranchRemoval.VoucherId, session);
                                                if (chk != null)
                                                    if (chk.CheckNumber != null)
                                                        if (chk.CheckNumber.Trim() != string.Empty)
                                                        {
                                                            MessageBox.Show("Cannot remove prepayment because the check number for this prepayment CV is already SET. Please contact finance officer");
                                                            isOKToProceedCancelVoucher = false;
                                                            //var pers = PersonnelView.GetByPersonnelId(10029);
                                                            //if (pers.Phone != null)
                                                            //    if ((pers.Phone.Trim() != string.Empty))
                                                            //    {
                                                            //        string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherAffectedByBranchRemoval.TotalAmount + " to " + order.PrepaymentAmount +
                                                            //         "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)prepaymentVoucherDocumentId).DocNo + "/" +
                                                            //                   Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherAffectedByBranchRemoval.DocumentId).DocNo;
                                                            //        SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: branch.BranchId, isSystemGenerated: true, session: session);

                                                            //    }
                                                        }
                                            }
                                        }

                                        if (isOKToProceedCancelVoucher)
                                        {
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Removed from " + PODocInfo.DocNo);
                                            var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(docCVOldInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId), "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);

                                            //use LINQ to update the grid
                                            var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                         where POItem.VoucherId == poItem.PrepaymentVoucherId
                                                         select POItem;

                                            foreach (var item in result)
                                            {
                                                item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                            }


                                            totalPrepaymentToCancel -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);

                                            poItem.PrepaymentVoucherId = null;
                                            poItem.PurchaseRequestBranchId = null;
                                            poItem.Save();
                                            poItem.Reload();

                                            purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                        }

                                    }
                                }
                            }
                        }
                    }

                }
            }

            if (previousPrepaymentVoucherDocumentIds != string.Empty)
            {
                int[] nums = Array.ConvertAll(previousPrepaymentVoucherDocumentIds.Split(','), int.Parse);

                foreach (int n in nums)
                {
                    if (purchaseOrder.CheckVoucherDocumentIds != null)
                        if (!purchaseOrder.CheckVoucherDocumentIds.Contains(n.ToString()))
                        {
                            var docRemovedCV = DocumentInfoView.GetByDocumentId(n, session);

                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), docRemovedCV.DocNo + " was removed from " + PODocInfo.DocNo, "PO-Edit", hostBranch: Branch.GetByBranchId(PODocInfo.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                            purchaseOrder.UpdateCheckVoucherDocumentIds(n, isRemove: true);
                            var removedVoucher = xp.VoucherHeader.GetByDocumentId(n, session);

                            Enterprise.Controls.xfrmVoucher.CancelVoucher(removedVoucher, "Prepayment voucher was cancelled reason: removed from " + PODocInfo.DocNo);

                            XPCollection poItemsAffected = PurchaseOrderDetailForStock.GetByPrepaymentVoucherId(removedVoucher.VoucherId, session);

                            if (poItemsAffected.Count > 0)
                            {
                                foreach (PurchaseOrderDetailForStock poItem in poItemsAffected)
                                {
                                    //use LINQ to update the grid
                                    var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                 where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                 select POItem;

                                    foreach (var item in result)
                                    {
                                        item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                    }
                                    poItem.PrepaymentVoucherId = null;
                                    poItem.Save();
                                    poItem.Reload();
                                }

                            }
                        }
                }
            }


            purchaseOrder.PrepaymentAmount = totalPrepayment;
            purchaseOrder.Save();
            purchaseOrder.Reload();

            return query;
        }

        public List<PrepaymentDetails> prepaymentDetailList = new List<PrepaymentDetails>();
        public List<cVoucher> prepaymentVoucherList = new List<cVoucher>();


        public object GeneratePrepaymentVoucher(EnterpriseDataset dataset, PurchaseOrder purchaseOrder, List<PrepaymentDetails> prepaymentDetailList, Session session)
        {
            if (prepaymentVoucherList.Count == 0)
                prepaymentVoucherList = new List<cVoucher>();

            DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId, session);

            Branch branch = null;
            CompanyAccountingSetup companyAccountSetup = Enterprise.Controls.Globals.CompanyAccountSetup;

            string vouchersAffected = string.Empty;

            DocumentLog docLog = new DocumentLog(session);
            int? prepaymentVoucherDocumentId = null;
            Provider provider = Provider.GetByProviderId((int)purchaseOrder.ProviderId, session);
            //PurchaseOrder purchaseOrder;
            DocumentInfoView PODocInfo = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId, session);
            TransactionLog transLog;
            transLog = new TransactionLog(session);

            DocumentLog docLogCV = null;

            string previousPrepaymentVoucherDocumentIds = purchaseOrder.CheckVoucherDocumentIds == null ? string.Empty : purchaseOrder.CheckVoucherDocumentIds;
            purchaseOrder.CheckVoucherDocumentIds = null;
            int lastPurchaseRequestBranchId = 0;
            int lastPrepaymentVoucherId = 0;

            foreach (DataRow row in dataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;
                if (Convert.IsDBNull(row["IsPrepayment"]))
                    row["IsPrepayment"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                    row["VoucherId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseOrderStockId"]))
                {
                    row["PurchaseOrderStockId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                {
                    row["PrepaymentDocumentIds"] = string.Empty;
                }
                else
                {
                    row["PrepaymentDocumentIds"] = row["PrepaymentDocumentIds"].ToString().Trim().Replace(',', ';');
                }
            }

            #region "PRBranch Voucher"

            //Remove voucherId from po Items that pre pre payments were deactivated and possibly cancel the the prepayment voucher if not used by other Po items
            var poItemsWithPrepaymentButDeactivatedQuery = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                             where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && (StockTransactionDetail.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(StockTransactionDetail.PrepaymentDocumentIds)) && StockTransactionDetail.Field<bool>("IsPrepayment") == false
                                             group StockTransactionDetail by new
                                             {
                                                 StockTransactionDetail.PurchaseRequestBranchId,
                                                 StockTransactionDetail.CostCenterId,
                                                 StockTransactionDetail.VoucherId,
                                                 StockTransactionDetail.PrepaymentDocumentIds,
                                             };

            var POItemsWithPrepaymentDeactivatedRows = poItemsWithPrepaymentButDeactivatedQuery.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,

            });

            var poItemsWithPrepaymentDeactivatedLinkToMasterQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                         join child in POItemsWithPrepaymentDeactivatedRows on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId } //parent.PurchaseRequestBranchId equals child.PurchaseRequestBranchId
                                                         where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds)) && (parent.Field<bool>("IsPrepayment") == false)
                                                         select new { parent, child };

            var poItemsWithPrepaymentActiveLinkToMasterQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                                    join child in POItemsWithPrepaymentDeactivatedRows on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId } //parent.PurchaseRequestBranchId equals child.PurchaseRequestBranchId
                                                                    where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds)) && (parent.Field<bool>("IsPrepayment") == true)
                                                                    select new { parent, child };

            List<string> prepaymentIdsStillActive = new List<string>();
            List<string> prepaymentIdsToBeCancelled = new List<string>();

            //identify active prepayment vouchers && prepayment vouchers to be cancelled
            foreach (var item in poItemsWithPrepaymentDeactivatedLinkToMasterQuery)
            {
                item.parent.VoucherId = 0;
                var poItmId = Convert.ToInt32(item.parent.PurchaseOrderStockId);
                var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);

                //if poItem already deleted or removed

                if (poItem != null)
                    if (poItem.PrepaymentVoucherId != null || poItem.PrepaymentDocumentIds != null)
                    {
                        bool IsPrepaymentUsed;

                        //scan active prepayment vouchers
                        foreach (var poItemWithActivePrePayment in poItemsWithPrepaymentActiveLinkToMasterQuery)
                        {
                            if (poItemWithActivePrePayment.parent.VoucherId > 0)
                            {
                                if (!prepaymentIdsStillActive.Contains(poItemWithActivePrePayment.parent.VoucherId.ToString()))
                                    prepaymentIdsStillActive.Add(poItemWithActivePrePayment.parent.VoucherId.ToString());

                            }
                            if (!string.IsNullOrEmpty(poItemWithActivePrePayment.parent.PrepaymentDocumentIds))
                            {
                                string[] ppIDs = poItemWithActivePrePayment.parent.PrepaymentDocumentIds.Split(';');

                                for (int i = 0; i < ppIDs.Length; i++)
                                {
                                    if (!prepaymentIdsStillActive.Contains(ppIDs[i]))
                                        prepaymentIdsStillActive.Add(ppIDs[i]);
                                }
                            }

                            IsPrepaymentUsed = true;

                        }

                        //scan prepayment vouchers to be cancelled
                        if (item.parent.VoucherId > 0)
                            if (!prepaymentIdsStillActive.Contains(item.parent.VoucherId.ToString()))
                                prepaymentIdsToBeCancelled.Add(item.parent.VoucherId.ToString());

                        if (item.parent.PrepaymentDocumentIds != null)
                        {
                            string[] ppIDs = item.parent.PrepaymentDocumentIds.Split(';');

                            for (int i = 0; i < ppIDs.Length; i++)
                            {

                                if (!prepaymentIdsStillActive.Contains(ppIDs[i]))
                                {
                                    //string reason = $"PO Item ID#: {poItem.PurchaseOrderStockId}";
                                    if (!prepaymentIdsToBeCancelled.Contains(ppIDs[i]))
                                    {
                                        prepaymentIdsToBeCancelled.Add($"{ppIDs[i]}");
                                        poItem.UpdatePrepaymentDocumentIds(Convert.ToInt32(ppIDs[i]), isRemove: true);
                                        purchaseOrder.UpdateCheckVoucherDocumentIds(Convert.ToInt32(ppIDs[i]), isRemove: true);

                                    }
                                }
                                
                            }

                        }

                    }

                /*
                //  if (!IsPrepaymentUsed)
                        //{
                        if (poItem.PrepaymentVoucherId != null)
                        {

                            xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));
                            if (voucherAffectedByBranchRemoval != null)
                                if (!prepaymentIdsStillActive.Contains(voucherAffectedByBranchRemoval.DocumentId.ToString()))
                                {
                                    //cancel the check voucher if not already  processed
                                    if (!voucherAffectedByBranchRemoval.IsCancelled)
                                    {
                                        decimal PrepaymentAmount = 0;
                                        var docPrePaymentCVInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);

                                        CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherAffectedByBranchRemoval.VoucherId);
                                        if (prePaymentChk != null)
                                            PrepaymentAmount = prePaymentChk.CheckAmount;

                                        if (prePaymentChk.CheckNumber == null)
                                            prePaymentChk.CheckNumber = string.Empty;
                                        if (voucherAffectedByBranchRemoval.IsChecked || voucherAffectedByBranchRemoval.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                        {
                                            //do not Cancel prepayment Voucher which has check number already supplied
                                            vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                                        }
                                        else //Cancel Prepayment voucher which not yet processed
                                        {
                                            purchaseOrder.PrepaymentAmount -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Prepayment removed from " + PODocInfo.DocNo);
                                            purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherAffectedByBranchRemoval.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                            purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                        }
                                    }
                                }
                        }

                        if (poItem.PrepaymentDocumentIds != null)
                        {
                            string[] prePaymentDocIds = poItem.PrepaymentDocumentIds.Split(',');

                            //cancel the prepayment voucher if not already  processed

                            for (int i = 0; i < prePaymentDocIds.Length; i++)
                            {
                                int docId = Convert.ToInt32(prePaymentDocIds[i]);

                                if (docId == 0)
                                    continue;
                                if (!prepaymentIdsStillActive.Contains(docId.ToString()))
                                {
                                    xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByDocumentId(docId, session);

                                    if (voucherAffectedByBranchRemoval != null)
                                    {

                                        if (!prepaymentIdsStillActive.Contains(voucherAffectedByBranchRemoval.DocumentId.ToString()))
                                        {
                                            if (!voucherAffectedByBranchRemoval.IsCancelled)
                                            {
                                                decimal PrepaymentAmount = 0;
                                                var docPrePaymentCVInfo = VoucherHeaderView.GetByDocumentId(docId, session);
                                                CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherAffectedByBranchRemoval.VoucherId);
                                                if (prePaymentChk != null)
                                                    PrepaymentAmount = prePaymentChk.CheckAmount;
                                                if (prePaymentChk.CheckNumber == null)
                                                    prePaymentChk.CheckNumber = string.Empty;
                                                if (voucherAffectedByBranchRemoval.IsChecked || voucherAffectedByBranchRemoval.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                                {
                                                    //do not Cancel prepayment Voucher which has check number already supplied
                                                    vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                                                }
                                                else //Cancel Prepayment voucher which not yet processed
                                                {
                                                    purchaseOrder.PrepaymentAmount -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                                    Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Prepayment removed from " + PODocInfo.DocNo);
                                                    purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                                                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherAffectedByBranchRemoval.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                                    purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                                    poItem = poItem.UpdatePrepaymentDocumentIds(docId, isRemove: true);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        purchaseOrder.PrepaymentAmount -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                        purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(docId, isRemove: true);
                                        poItem = poItem.UpdatePrepaymentDocumentIds(docId, isRemove: true);

                                    }
                                }
                            }


                        }

                        // }

                        poItem.PrepaymentVoucherId = null;
                        poItem.PrepaymentDocumentIds = null;
                        poItem.CostCenterId = null;
                        poItem.Save();
                        poItem.Reload();
                   */

            }

            //cancel identified prepayment vouchers marked for cancellation
            for (int i = 0; i < prepaymentIdsToBeCancelled.Count; i++)
            {
              
                    var voucherToBeCancelled = xp.VoucherHeader.GetByDocumentId(Convert.ToInt32(prepaymentIdsToBeCancelled[i]));
                if (voucherToBeCancelled!=null)
                {
                    if (!voucherToBeCancelled.IsCancelled)
                    {
                        decimal PrepaymentAmount = 0;
                        var docPrePaymentCVInfo = VoucherHeaderView.GetByDocumentId(Convert.ToInt32(prepaymentIdsToBeCancelled[i]), session);
                        CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherToBeCancelled.VoucherId);
                        if (prePaymentChk != null)
                        {
                            PrepaymentAmount = prePaymentChk.CheckAmount;
                            if (prePaymentChk.CheckNumber == null)
                                prePaymentChk.CheckNumber = string.Empty;
                            if (voucherToBeCancelled.IsChecked || voucherToBeCancelled.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                            {
                                //do not Cancel prepayment Voucher which has check number already supplied
                                //vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                            }
                        }
                        //else //Cancel Prepayment voucher which not yet processed
                        {
                            purchaseOrder.PrepaymentAmount -= Convert.ToDecimal(voucherToBeCancelled.TotalAmount);
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherToBeCancelled, strReason: "Prepayment removed from " + PODocInfo.DocNo);
                            //purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherToBeCancelled.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                            purchaseOrder = purchaseOrder.UpdateCheckVoucherDocumentIds(voucherToBeCancelled.DocumentId, isRemove: true);
                        }
                    }
                }

            }



            //assign the same prepayment voucher for items newly added
            var poItemsWithNoPreviousPrepaymentCV = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                                    where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && (StockTransactionDetail.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(StockTransactionDetail.PrepaymentDocumentIds)) && StockTransactionDetail.Field<bool>("IsPrepayment") == true
                                                    group StockTransactionDetail by new
                                                    {
                                                        StockTransactionDetail.PurchaseRequestBranchId,
                                                        StockTransactionDetail.CostCenterId,
                                                        StockTransactionDetail.VoucherId,
                                                        StockTransactionDetail.PrepaymentDocumentIds
                                                    };

            var poItemRowsWithNoPreviousPrepaymentCV = poItemsWithNoPreviousPrepaymentCV.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
            });

            //  in query1 on new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseRequestBranchId, itemDescription.VoucherId }

            var voucherToBeCreatedQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                          join child in poItemRowsWithNoPreviousPrepaymentCV on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId }
                                          where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") == 0 || string.IsNullOrEmpty(parent.PrepaymentDocumentIds))
                                          select new { parent, child };

            //assign same voucherId from other items with the same PR BranchId
            foreach (var item in voucherToBeCreatedQuery)
            {
                if (item.parent.IsPrePayment)
                {
                    if (Convert.ToInt32(item.child.VoucherId) > 0)
                    {
                        item.parent.VoucherId = Convert.ToInt32(item.child.VoucherId);
                    }
                    if (!string.IsNullOrEmpty(item.child.PrepaymentDocumentIds) && string.IsNullOrEmpty(item.parent.PrepaymentDocumentIds))
                    {
                        item.parent.PrepaymentDocumentIds = item.child.PrepaymentDocumentIds;
                    }
                }
                else
                {
                    item.parent.VoucherId = 0;
                    item.parent.PrepaymentDocumentIds = string.Empty;
                }

                var poItemsWithPreviouslyAssignedPrepaymentCV = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                                where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds))
                                                                select new { parent };

                //assign same voucherId from other items with the same PR BranchId
                int previousVoucherId = 0;
                string previousPrepaymentDocumentIds = string.Empty;

                foreach (var poItemRowWithPreviouslyAssignedPrepaymentCV in poItemsWithPreviouslyAssignedPrepaymentCV)
                {
                    if (poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId > 0)
                    {
                        int voucherId = Convert.ToInt32(poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId);
                        //if current voucher hostbranch is not equal to assign requesting branch
                        if (xp.VoucherHeader.GetByVoucherId(voucherId, session).HostBranchId != poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PurchaseRequestBranchId)
                        {
                            bool isVoucherPresent = false;
                            foreach (var itm in poItemsWithPreviouslyAssignedPrepaymentCV)
                            {
                                if (poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PurchaseRequestBranchId == itm.parent.PurchaseRequestBranchId && poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId != itm.parent.VoucherId)
                                {
                                    int innerVoucherId = Convert.ToInt32(itm.parent.VoucherId);
                                    if (xp.VoucherHeader.GetByVoucherId(innerVoucherId, session).HostBranchId == itm.parent.PurchaseRequestBranchId)
                                    {
                                        previousVoucherId = poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId;
                                        poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId = itm.parent.VoucherId;
                                        isVoucherPresent = true;
                                        break;
                                    }
                                }
                            }
                            if (!isVoucherPresent)
                            {
                                poItemRowWithPreviouslyAssignedPrepaymentCV.parent.VoucherId = 0;
                            }
                        }
                    }

                    if (poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PrepaymentDocumentIds != null)
                    {
                        string[] prePaymentDocIds = poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PrepaymentDocumentIds.Split(';');

                        //previousPrepaymentVoucherDocumentIds = item.parent.PrepaymentDocumentIds;
                        foreach (string docId in prePaymentDocIds)
                        {
                            if (!string.IsNullOrEmpty(docId))
                            {
                                int docIdInt = Convert.ToInt32(docId);
                                var vHeader = xp.VoucherHeader.GetByDocumentId(docIdInt, session);
                                if (vHeader != null)
                                    if (vHeader.HostBranchId == poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PurchaseRequestBranchId)
                                    {
                                        bool isVoucherPresent = false;
                                        foreach (var itm in poItemsWithPreviouslyAssignedPrepaymentCV)
                                        {
                                            if (item.parent.PurchaseRequestBranchId == itm.parent.PurchaseRequestBranchId && poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PrepaymentDocumentIds != itm.parent.PrepaymentDocumentIds)
                                            {
                                                int innerDocumentId = Convert.ToInt32(docIdInt);
                                                if (xp.VoucherHeader.GetByDocumentId(innerDocumentId, session).HostBranchId == itm.parent.PurchaseRequestBranchId)
                                                {
                                                    previousPrepaymentVoucherDocumentIds = poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PrepaymentDocumentIds;
                                                    poItemRowWithPreviouslyAssignedPrepaymentCV.parent.PrepaymentDocumentIds = itm.parent.PrepaymentDocumentIds;
                                                    isVoucherPresent = true;
                                                    continue;
                                                }
                                            }

                                        }
                                    }
                            }
                        }

                    }

                }

                if (previousVoucherId > 0)
                {
                    bool isExist = false;
                    foreach (var item1 in poItemsWithPreviouslyAssignedPrepaymentCV)
                    {
                        int voucherId = Convert.ToInt32(item1.parent.VoucherId);
                        //if current voucher hostbranch is not equal to assign requesting branch
                        if (item1.parent.VoucherId == previousVoucherId)
                        {
                            isExist = true;
                            break;
                        }
                        //if current voucher hostbranch is not equal to assign requesting branch
                        if (item1.parent.PrepaymentDocumentIds == previousPrepaymentDocumentIds)
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {




                    }
                }
          
            }

            #endregion  "PRBranch Voucher"

            //linQ to group by requesting branch Id
            var query0 = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                             StockTransactionDetail.PrepaymentDocumentIds,

                         };

            //LINQ to combine items with the same requesting branch
            var query1 = query0.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
                PrepaymentAmount = c.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + (string.IsNullOrEmpty(x.PrepaymentDocumentIds) ? "0000000" : (!string.IsNullOrEmpty(x.PrepaymentDocumentIds) ? x.PrepaymentDocumentIds : (string.Format("{0:0000000}", x.Field<int>("VoucherId"))))))), //No uses yet for field VoucherId
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            // joined into to be included
            var query = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                        join itemDescription in query1 on
                        new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId, StockTransactionDetail.PrepaymentDocumentIds }
                        equals
                        new { itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId, itemDescription.PrepaymentDocumentIds }
                        where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                        group StockTransactionDetail by new
                        {
                            StockTransactionDetail.PurchaseRequestBranchId,
                            StockTransactionDetail.CostCenterId,
                            StockTransactionDetail.VoucherId,
                            StockTransactionDetail.PrepaymentDocumentIds,
                            itemDescription.Description2,
                            itemDescription.PurchaseOrderStockIds
                        }
                        into g
                        select new
                        {
                            PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                            CostCenterId = g.Key.CostCenterId,
                            PrepaymentVoucherId = g.Key.VoucherId,
                            PrepaymentDocumentIds = g.Key.PrepaymentDocumentIds,
                            ItemDescription = g.Key.Description2,
                            PurchaseOrderStockIds = g.Key.PurchaseOrderStockIds,
                            PrepaymentAmount = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),

                        };

            decimal totalPrepayment = 0;
            decimal prePaymentAmount = 0;


            foreach (var order in query)
            {
                for (int i = 0; i < prepaymentVoucherList.Count; i++)
                {
                    cVoucher item = prepaymentVoucherList[i];              

                    if (item.CostCenterId == null)
                        item.CostCenterId = 0;

                    if (item.HostBranchId == order.PurchaseRequestBranchId && item.CostCenterId == order.CostCenterId)
                    {
                        item.Tag = order.PurchaseOrderStockIds;

                        if (item.CostCenterId == 0)
                            item.CostCenterId = null;
                        // if (!item.Particulars.Contains($"Prepayment for purchases with PO reference:{PODocInfo.DocNo}, {order.ItemDescription}"))
                        if (item.Particulars.Contains("Re:"))
                        {
                            var part1 = item.Particulars.Substring(0, item.Particulars.IndexOf("Re:"));

                            item.Particulars = $"{part1} Re:{order.ItemDescription}";
                        }
                    }
                }

                /*
                if (order != null)
                {
                    prePaymentAmount = order.PrepaymentAmount;
                    Branch branch = null;
                    branch = Branch.GetByBranchId(id: order.PurchaseRequestBranchId, session: session);
                    bool IsEdit = false;
                    bool IsDataChanged = false;

                    if (branch != null)
                    {
                        VoucherHeader voucherHeader = null;
                        var companyAccountSetup = CompanyAccountingSetup.GetByCompanyId(branch.CompanyId, branch.BranchId);

                        string[] purchaseOrderItemIDs = order.PurchaseOrderStockIds.Split(',');

                        int prePaymentVoucherId = 0;
                        bool isNoVoucherDetected = false;
                        int lastVoucherId = 0;

                        foreach (string n in purchaseOrderItemIDs)
                        {
                            prePaymentVoucherId = Convert.ToInt32(n.Substring(n.IndexOf(':') + 1));

                            if (prePaymentVoucherId > 0)
                            {
                                lastVoucherId = prePaymentVoucherId;
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(lastVoucherId));

                                if (voucherHeader != null)
                                {
                                    if (!voucherHeader.IsCancelled)
                                    {
                                        if (voucherHeader.ProviderId != purchaseOrder.ProviderId)
                                        {
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherHeader, "Supplier was changed in " + PODocInfo.DocNo);
                                            var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(lastVoucherId), session);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(docCVOldInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), " Cancelled and removed Voucher " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherHeader.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                            //purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                            voucherHeader = null;
                                            isNoVoucherDetected = true;
                                        }
                                    }
                                    else
                                    {
                                        voucherHeader = null;
                                        isNoVoucherDetected = true;
                                    }

                                }

                                if (isNoVoucherDetected)
                                    break;
                            }
                            else
                                isNoVoucherDetected = true;
                        }


                        //create new voucher if no voucher is detected
                        if (order.PrepaymentVoucherId == 0 || isNoVoucherDetected)
                        {
                            //prepaymentVoucherDocumentId = 0;// this.purchaseOrder.CheckVoucherDocumentId;
                            docLogCV = new DocumentLog(session);

                            // voucherHeader = VoucherHeader.GetByVoucherId(order.PrepaymentVoucherId, session: session);
                            // docLogCV = new DocumentLog(session);

                            prepaymentVoucherDocumentId = docLogCV.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode, Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), purchaseOrder.TransactionDate, branchId: branch.BranchId);
                            voucherHeader = new VoucherHeader(session);
                            voucherHeader.DocumentId = Convert.ToInt32(prepaymentVoucherDocumentId);
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Entry", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: prepaymentVoucherDocumentId);
                        }
                        //edit voucher if voucher is detected
                        else
                        {
                            IsEdit = true;

                            if (lastVoucherId > 0)
                            {
                                voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(lastVoucherId));
                            }
                            else
                            {
                                voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(order.PrepaymentVoucherId));
                            }

                            prepaymentVoucherDocumentId = voucherHeader.DocumentId;
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);

                            if (voucherHeader.TotalAmount != order.PrepaymentAmount)
                            {
                                IsDataChanged = true;
                                var chk = CheckRegister.GetByVoucherId((int)voucherHeader.VoucherId, session);
                                if (chk != null)
                                    if (chk.CheckNumber != null)
                                        if (chk.CheckNumber.Trim() != string.Empty)
                                        {
                                            //check voucher prepayment matched with the prepayment amount
                                            if (voucherHeader.TotalAmount < order.PrepaymentAmount)
                                            {
                                                //prePaymentAmount = order.PrepaymentAmount - voucherHeader.TotalAmount;
                                                ////prepaymentVoucherDocumentId = 0;// this.purchaseOrder.CheckVoucherDocumentId;
                                                //docLogCV = new DocumentLog(session);

                                                //// voucherHeader = VoucherHeader.GetByVoucherId(order.PrepaymentVoucherId, session: session);
                                                //// docLogCV = new DocumentLog(session);

                                                //prepaymentVoucherDocumentId = docLogCV.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode, Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), purchaseOrder.TransactionDate, branchId: branch.BranchId);
                                                //voucherHeader = new VoucherHeader(session);
                                                //voucherHeader.DocumentId = Convert.ToInt32(prepaymentVoucherDocumentId);
                                                //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), Convert.ToString(provider.ProviderName) + " Amount: " + Convert.ToString(prePaymentAmount), "CV-Entry", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: prepaymentVoucherDocumentId);
                                                throw new Exception("Attempted to increase check amount in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + " which is already processed. please correct");

                                            }
                                            else
                                            {
                                                throw new Exception("Attempted to decrease check amount in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + " which is already processed. please correct");
                                            }
                                            //var pers = PersonnelView.GetByPersonnelId(10029);
                                            //if (pers.Phone != null)
                                            //    if ((pers.Phone.Trim() != string.Empty))
                                            //    {
                                            //        string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + PrepaymentAmount +
                                            //         "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)prepaymentVoucherDocumentId).DocNo + "/" +
                                            //                   Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo;
                                            //        SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: branch.BranchId, isSystemGenerated: true, session: session);
                                            //    }
                                        }
                            }
                        }


                        if (!voucherHeader.IsChecked && (IsDataChanged || !IsEdit))
                        {
                            voucherHeader.Particulars = "Pre-payment for purchases with PO reference ->" + PODocInfo.DocNo + ", " + order.ItemDescription;

                            docLogCV = DocumentLog.GetByDocumentId(Convert.ToInt32(prepaymentVoucherDocumentId), session: session);

                            //store CV doc ID in purchase Order

                            //  if (purchaseOrder.CheckVoucherDocumentId == null)
                            //      purchaseOrder.CheckVoucherDocumentId = prepaymentVoucherDocumentId;

                            //create voucher header

                            voucherHeader.VoucherNumber = docLogCV.DocNo;
                            voucherHeader.TransactionId = transLog.TransactionId;
                            voucherHeader.TransactionDate = purchaseOrder.TransactionDate; //.AddDays(this.purchaseOrder.PaymentTerm);
                            voucherHeader.ProviderId = purchaseOrder.ProviderId;

                            voucherHeader.Name = provider.ProviderName;
                            voucherHeader.DatePrepared = DateTime.Now;
                            voucherHeader.IsValidated = false;
                            voucherHeader.IsCancelled = false;
                            voucherHeader.IsForLiquidation = true;
                            voucherHeader.HostBranchId = branch.BranchId;
                            voucherHeader.TotalAmount = Convert.ToDecimal(prePaymentAmount);
                            if (order.CostCenterId > 0)
                                voucherHeader.CostCenterId = order.CostCenterId;
                            //voucherHeader.PreparedBy = Enterprise.lOGpersonnel.Fullname ;
                            voucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

                            voucherHeader.Save();
                            voucherHeader.Reload();


                            var vDtls = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);

                            //edit voucher details
                            if (vDtls.Count > 0)
                            {
                                foreach (VoucherDetail vDetail in vDtls)
                                {
                                    if (vDetail.Debit > 0)
                                    {
                                        vDetail.TransactionDate = voucherHeader.TransactionDate;
                                        vDetail.ProviderId = voucherHeader.ProviderId;
                                        vDetail.IsCancelled = false;
                                        vDetail.Debit = Convert.ToDecimal(prePaymentAmount);
                                        vDetail.Credit = 0;
                                        vDetail.AccountId = Convert.ToInt32(companyAccountSetup.AdvancesToSupplierId);
                                        if (voucherHeader.CostCenterId != null)
                                            if (Convert.ToInt32(voucherHeader.CostCenterId) > 0)
                                                vDetail.CostCenterId = voucherHeader.CostCenterId;
                                        vDetail.Save();
                                        vDetail.Reload();
                                    }

                                    if (vDetail.Credit > 0)
                                    {
                                        //vDetail.VoucherId = voucherHeader.VoucherId;
                                        vDetail.TransactionDate = voucherHeader.TransactionDate;
                                        //vDetail.ProviderId = voucherHeader.ProviderId;
                                        vDetail.IsCancelled = false;
                                        vDetail.Debit = 0;
                                        vDetail.Credit = Convert.ToDecimal(prePaymentAmount);
                                        vDetail.AccountId = (int)companyAccountSetup.CashOnBankId;
                                        if (voucherHeader.CostCenterId != null)
                                            if (Convert.ToInt32(voucherHeader.CostCenterId) > 0)
                                                vDetail.CostCenterId = voucherHeader.CostCenterId;
                                        vDetail.Save();
                                        vDetail.Reload();
                                    }
                                }
                            }
                            //create voucher details                          
                            else
                            {
                                //create voucher debit detail entry
                                VoucherDetail vDtl = new VoucherDetail();
                                vDtl.VoucherId = voucherHeader.VoucherId;
                                vDtl.TransactionDate = voucherHeader.TransactionDate;
                                vDtl.ProviderId = voucherHeader.ProviderId;
                                vDtl.IsCancelled = false;
                                vDtl.Debit = Convert.ToDecimal(prePaymentAmount);
                                vDtl.Credit = 0;
                                vDtl.AccountId = Convert.ToInt32(companyAccountSetup.AdvancesToSupplierId);
                                vDtl.Save();
                                vDtl.Reload();

                                //create credit voucher detail entry
                                vDtl.VoucherDetailId = 0;
                                vDtl.Debit = 0;
                                vDtl.Credit = Convert.ToDecimal(prePaymentAmount);
                                //if (accSetup.IsCreditPurchasesToCV || PurchaseOrder.PaymentTerm == 0)
                                vDtl.AccountId = companyAccountSetup.CashOnBankId;
                                //else
                                //    voucherDetail.AccountId = accSetup.AccountsPayableId;
                                vDtl.Save();
                                vDtl.Reload();

                            }

                            Bank bank = Bank.GetBankByAccountId(companyAccountSetup.CashOnBankId);

                            CheckRegister PaymentCheck = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);

                            if (PaymentCheck == null)
                            {
                                PaymentCheck = new CheckRegister(session);
                                PaymentCheck.VoucherId = voucherHeader.VoucherId;
                            }
                            PaymentCheck.VoucherNumber = docLogCV.DocNo;
                            PaymentCheck.ProviderId = voucherHeader.ProviderId;
                            PaymentCheck.BankId = bank.BankId;
                            PaymentCheck.Payee = voucherHeader.Name;
                            PaymentCheck.PayingBank = bank.BankName;
                            if (PaymentCheck.CheckNumber == string.Empty)
                                PaymentCheck.CheckNumber = "";
                            if (PaymentCheck.CheckDate != DateTime.MinValue)
                            {

                            }
                            else
                                PaymentCheck.CheckDate = DateTime.MinValue; // this.purchaseOrder.TransactionDate.AddDays(this.purchaseOrder.PaymentTerm);
                            PaymentCheck.CheckAmount = prePaymentAmount;
                            PaymentCheck.Save();
                            PaymentCheck.Reload();

                            bank = null;
                        }
                        else
                        {
                            //Voucher is already checked


                        }

                        purchaseOrder.UpdateCheckVoucherDocumentIds(voucherHeader.DocumentId);

                        totalPrepayment += prePaymentAmount;


                        string[] numss = order.PurchaseOrderStockIds.Split(',');

                        foreach (string n in numss)
                        {
                            var poItmId = Convert.ToInt32(n.Substring(0, n.IndexOf(':')));
                            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                //if voucher was changed
                                if (Convert.ToInt32(poItem.PrepaymentVoucherId) != voucherHeader.VoucherId)
                                {
                                    int previousSavedVoucherId = Convert.ToInt32(poItem.PrepaymentVoucherId);
                                    var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);
                                    var docCVNewInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(voucherHeader.VoucherId), session);


                                    if (docCVOldInfo != null)
                                        transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " changed Voucher from " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId) + " to " + docCVNewInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVNewInfo.DocumentId), "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                    else
                                        transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), description: PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + $" New {docCVNewInfo.DocNo} w/ Doc ID#: {string.Format("{0:0000000}", docCVNewInfo.DocumentId)}", "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);


                                    //use LINQ to update the grid
                                    var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                 where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                 select POItem;

                                    foreach (var item in result)
                                    {
                                        item.VoucherId = voucherHeader.VoucherId;   //clear prepayment Voucher in stocktransaction detail
                                    }

                                    poItem.PrepaymentVoucherId = voucherHeader.VoucherId;
                                    poItem.Save();
                                    poItem.Reload();
                                }
                            }
                            else
                            {
                                //use LINQ to update the grid
                                var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                             where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                             select POItem;

                                foreach (var item in result)
                                {
                                    item.VoucherId = voucherHeader.VoucherId;   //clear prepayment Voucher in stocktransaction detail
                                }
                                poItem.PrepaymentVoucherId = voucherHeader.VoucherId;
                                poItem.Save();
                                poItem.Reload();
                            }
                        }

                        voucherHeader = null;

                        docLogCV = null;
                    }
                    else
                    {
                        string[] numss = order.PurchaseOrderStockIds.Split(',');
                        decimal totalPrepaymentToCancel = prePaymentAmount;
                        foreach (string n in numss)
                        {
                            var poItmId = Convert.ToInt32(n.Substring(0, n.IndexOf(':')));
                            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                if (poItem.IsPurchaseRequestBranchPaid)
                                    MessageBox.Show("Cannot remove prepayment because it was already paid to the supplier");
                                else
                                {
                                    VoucherHeader voucherAffectedByBranchRemoval = VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));

                                    //if voucher was changed                             
                                    //Cancel affected prepayment voucher

                                    if (!voucherAffectedByBranchRemoval.IsCancelled)
                                    {
                                        bool isOKToProceedCancelVoucher = true;
                                        if (voucherAffectedByBranchRemoval.IsChecked)
                                        {
                                            MessageBox.Show("Cannot remove prepayment because it was already marked CHECKED.");
                                            isOKToProceedCancelVoucher = false;
                                        }
                                        else
                                        {
                                            if (voucherAffectedByBranchRemoval.TotalAmount != totalPrepaymentToCancel)
                                            {
                                                //check if other PO items used the same prepayment voucher
                                                XPCollection prepaymentVoucher = PurchaseOrderDetailForStock.GetByPrepaymentVoucherId(Convert.ToInt32(voucherAffectedByBranchRemoval.VoucherId), session: session);
                                                if (prepaymentVoucher.Count > 1)
                                                {
                                                    //use LINQ to update the grid
                                                    var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                                 where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                                 select POItem;

                                                    foreach (var item in result)
                                                    {
                                                        item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                                    }
                                                    // if used by other PO items
                                                    //clear this this voucher from this PO Item only but do not cancel voucher
                                                    totalPrepaymentToCancel -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                                    isOKToProceedCancelVoucher = false;
                                                    poItem.PurchaseRequestBranchId = null;
                                                    poItem.PrepaymentVoucherId = null;
                                                    poItem.Save();
                                                    poItem.Reload();
                                                    isOKToProceedCancelVoucher = false;
                                                }
                                                else
                                                {
                                                    if (prepaymentVoucher.Count == 1)
                                                    {
                                                        // if only one PO item is used by this prepayment voucher
                                                        isOKToProceedCancelVoucher = true;
                                                    }
                                                    else
                                                    {
                                                        isOKToProceedCancelVoucher = false;
                                                        //if Total Prepayment involves more than 1 prepayment vouchers
                                                    }
                                                }
                                                IsDataChanged = true;
                                                var chk = CheckRegister.GetByVoucherId((int)voucherAffectedByBranchRemoval.VoucherId, session);
                                                if (chk != null)
                                                    if (chk.CheckNumber != null)
                                                        if (chk.CheckNumber.Trim() != string.Empty)
                                                        {
                                                            MessageBox.Show("Cannot remove prepayment because the check number for this prepayment CV is already SET. Please contact finance officer");
                                                            isOKToProceedCancelVoucher = false;
                                                            //var pers = PersonnelView.GetByPersonnelId(10029);
                                                            //if (pers.Phone != null)
                                                            //    if ((pers.Phone.Trim() != string.Empty))
                                                            //    {
                                                            //        string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherAffectedByBranchRemoval.TotalAmount + " to " + order.PrepaymentAmount +
                                                            //         "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)prepaymentVoucherDocumentId).DocNo + "/" +
                                                            //                   Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherAffectedByBranchRemoval.DocumentId).DocNo;
                                                            //        SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: branch.BranchId, isSystemGenerated: true, session: session);

                                                            //    }
                                                        }
                                            }
                                        }

                                        if (isOKToProceedCancelVoucher)
                                        {
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Removed from " + PODocInfo.DocNo);
                                            var docCVOldInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(docCVOldInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docCVOldInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docCVOldInfo.DocumentId), "PO-Edit", hostBranch: branch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);

                                            //use LINQ to update the grid
                                            var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                         where POItem.VoucherId == poItem.PrepaymentVoucherId
                                                         select POItem;

                                            foreach (var item in result)
                                            {
                                                item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                            }


                                            totalPrepaymentToCancel -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);

                                            poItem.PrepaymentVoucherId = null;
                                            poItem.PurchaseRequestBranchId = null;
                                            poItem.Save();
                                            poItem.Reload();

                                            purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                        }

                                    }
                                }
                            }
                        }
                    }

                }
        */
          
            }


            /* 
            foreach (var item in prepaymentDetailList)
            {
                if (item != null)
                {
                    branch = Branch.GetByBranchId(item.HostBranchId, session: session);

                    if (item.HostBranchId > 0)
                        companyAccountSetup = CompanyAccountingSetup.GetByCompanyId(branch.CompanyId, branch.BranchId);

                    var voucher = new McREAD.GlobalClasses.Voucher();

                    if (item.VoucherId > 0)
                    {
                        voucher.VoucherId = Convert.ToInt32(item.VoucherId);
                    }
                   
                    voucher.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
                    voucher.ReferenceDocumentId = poDocInfo.DocumentId;
                    voucher.HostBranchId = item.HostBranchId;
                    voucher.CostCenterId = item.CostCenterId;
                    voucher.ProviderId = purchaseOrder.ProviderId;

                    voucher.TotalAmount = Convert.ToDouble(item.PrepaymentAmount);
                    voucher.TransactionDate = item.DisbursementDate;
                    voucher.Particulars = $"Pre-payment for purchases with PO reference ->{poDocInfo.DocNo}, {item.ItemDescription}";
                    voucher.IsForLiquidation = true;
                    
                    voucher.Tag = item.PurchaseOrderStockIds;


                    var voucherDetails = new List<McREAD.GlobalClasses.VoucherDetail>();
                    
                    var voucherDetailDebit = new McREAD.GlobalClasses.VoucherDetail();
                    
                    voucherDetailDebit.AccountId = (int)companyAccountSetup.AdvancesToSupplierId;
                    voucherDetailDebit.Debit = item.PrepaymentAmount;
                    voucherDetailDebit.Credit = 0;
                    voucherDetailDebit.TransactionDate = item.DisbursementDate;
                    voucherDetailDebit.ProviderId = item.ProviderId;
                    voucherDetailDebit.CostCenterId = item.CostCenterId;
                    
                    voucherDetails.Add(voucherDetailDebit);                  

                    var voucherDetailCredit = new McREAD.GlobalClasses.VoucherDetail();
                    voucherDetailCredit.AccountId = (int)companyAccountSetup.CashOnBankId;
                    voucherDetailCredit.Debit = 0;
                    voucherDetailCredit.Credit = item.PrepaymentAmount;
                    voucherDetailCredit.TransactionDate = item.DisbursementDate;
                    voucherDetailCredit.ProviderId = item.ProviderId;
                    
                    voucherDetails.Add(voucherDetailCredit);

                    voucher.Detail = voucherDetails;

                    prepaymentVoucherList.Add(voucher);
                
                }
            }
            */

            for (int i = 0;i < prepaymentVoucherList.Count; i++)
            {
                cVoucher item = prepaymentVoucherList[i] as cVoucher;

                item.ProviderId = purchaseOrder.ProviderId;
                item.ReferenceDocumentId = purchaseOrder.DocumentId;
                item.IsForLiquidation = true;
                item.DocReference = poDocInfo.DocNo;

                if (item.TransactionDate != purchaseOrder.TransactionDate)
                {
                    item.TransactionDate = purchaseOrder.TransactionDate;
                    
                }
                //if (item.VoucherId > 0)
                //    item.Header = xp.VoucherHeader.GetByVoucherId(item.VoucherId, session: session);
            }

            //Reset Prepayment amount stored in PurchaseOrder
            purchaseOrder.PrepaymentAmount = 0;

            foreach (var voucher in prepaymentVoucherList)
            {
              
                var vHeader = Enterprise.Controls.Globals.GenerateVoucher(voucher, session);

                int[] purchaseOrderItemIDs = voucher.Tag.GetIDsOnly();

                //int prePaymentVoucherId = 0;
                //bool isNoVoucherDetected = false;
                //int lastVoucherId = 0;
                foreach (int n in purchaseOrderItemIDs)
                {
                    PurchaseOrderDetailForStock poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(n), session);
                    if (poItem != null)
                    {
                        if (vHeader.HostBranchId == poItem.PurchaseRequestBranchId)
                            poItem.UpdatePrepaymentDocumentIds(vHeader.DocumentId);
                    }
                }
                
                   purchaseOrder.UpdateCheckVoucherDocumentIds(vHeader.DocumentId);

            }

            ////identify active prepayment vouchers && prepayment vouchers to be cancelled
            //foreach (var item in poItemsWithPrepaymentDeactivatedLinkToMasterQuery)
            //{
            //    item.parent.VoucherId = 0;
            //    var poItmId = Convert.ToInt32(item.parent.PurchaseOrderStockId);
            //    var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);

            //    //if poItem already deleted or removed

            //    if (poItem != null)
            //    {
            //        poItem.PrepaymentVoucherId = null;
            //        poItem.PrepaymentDocumentIds = null;
            //        poItem.Save();
            //        poItem.Reload();
            //    }

            //}




            purchaseOrder.PrepaymentAmount = 0;

            // Group PO items by branch/cost center for prepayment
            var prepaymentGroups = from row in dataset.StockTransactionDetail.AsEnumerable()
                                   where row.Field<bool>("IsSelected") && row.Field<bool>("IsPrepayment")
                                   group row by new
                                   {
                                       IsPrepayment = row.Field<bool>("IsPrepayment")
                                       
                                   } into g
                                   select new
                                   {
                                       g.Key.IsPrepayment,
                                       TotalAmount = g.Sum(x => x.Field<decimal>("TotalCostTaxIncluded"))                                       
                                   };

            foreach (var item in prepaymentGroups)
            {
                if (item != null)
                {
                    if (item.IsPrepayment)
                    {
                        purchaseOrder.PrepaymentAmount += item.TotalAmount;
                    }
                }
            }

            purchaseOrder.Save();
            purchaseOrder.Reload();

            return null;
        }
        public bool CheckPrepaymentVoucher(EnterpriseDataset dataset, PurchaseOrder purchaseOrder, Provider provider,DateTime orderDate, Session session, out string findingsMessage)
        {
            prepaymentDetailList = new List<PrepaymentDetails>();
            prepaymentVoucherList = new List<cVoucher>();

            string vouchersAffected = string.Empty;

            findingsMessage = string.Empty;

            DocumentLog docLog = new DocumentLog(session);
            int? prepaymentVoucherDocumentId = null;
          
            DocumentInfoView PODocInfo = null;
            if (purchaseOrder != null)
            {
                PODocInfo = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId, session);
            }
           
            TransactionLog transLog;
            transLog = new TransactionLog(session);

            DocumentLog docLogCV = null;
            string previousPrepaymentVoucherDocumentIds= string.Empty;

            if (purchaseOrder != null)
            {
                if (purchaseOrder.CheckVoucherDocumentIds != null)
                    previousPrepaymentVoucherDocumentIds = purchaseOrder.CheckVoucherDocumentIds;
                purchaseOrder.CheckVoucherDocumentIds = null;
            }
            else
            {
                previousPrepaymentVoucherDocumentIds = string.Empty;
            }

            //previousPrepaymentVoucherDocumentIds = purchaseOrder.CheckVoucherDocumentIds == null ? string.Empty : purchaseOrder.CheckVoucherDocumentIds;
           
            int lastPurchaseRequestBranchId = 0;
            int lastPrepaymentVoucherId = 0;

            #region "Prepayment Details"

            // Initialize all rows
            InitializeDataRows(dataset);

/*
            foreach (DataRow row in dataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;
                if (Convert.IsDBNull(row["IsPrepayment"]))
                    row["IsPrepayment"] = false;

                if (Convert.IsDBNull(row["VoucherId"]))
                    row["VoucherId"] = 0;

                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                    row["VoucherId"] = 0;
                }
                if (Convert.IsDBNull(row["PurchaseOrderStockId"]))
                {
                    row["PurchaseOrderStockId"] = 0;
                }
                if (Convert.IsDBNull(row["CostCenterId"]))
                {
                    row["CostCenterId"] = 0;
                }
                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                {
                    row["PrepaymentDocumentIds"] = string.Empty;
                }
                else
                {
                    row["PrepaymentDocumentIds"] = row["PrepaymentDocumentIds"].ToString().Trim().Replace(',',';');
                }
            }
*/
            #region "PRBranch Voucher"

            //Remove voucherId from po Items that pre payments were deactivated and possibly cancel the the prepayment voucher if not used by other Po items
            var poItemsWithPrepaymentButDeactivatedQuery = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                             where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && (StockTransactionDetail.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(StockTransactionDetail.PrepaymentDocumentIds) )  && StockTransactionDetail.Field<bool>("IsPrepayment") == false
                                             group StockTransactionDetail by new
                                             {
                                                 StockTransactionDetail.PurchaseRequestBranchId,
                                                 StockTransactionDetail.CostCenterId,
                                                 StockTransactionDetail.VoucherId,
                                                 StockTransactionDetail.PrepaymentDocumentIds,
                                             };

            var POItemsWithPrepaymentDeactivatedRows = poItemsWithPrepaymentButDeactivatedQuery.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,

            });

            var poItemsWithPrepaymentDeactivatedLinkToMasterQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                         join child in POItemsWithPrepaymentDeactivatedRows on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId } //parent.PurchaseRequestBranchId equals child.PurchaseRequestBranchId
                                                         where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds)) && (parent.Field<bool>("IsPrepayment") == false)
                                                         select new { parent, child };

            var poItemsWithPrepaymentActiveLinkToMasterQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                               join child in POItemsWithPrepaymentDeactivatedRows on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId } //parent.PurchaseRequestBranchId equals child.PurchaseRequestBranchId
                                                               where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds)) && (parent.Field<bool>("IsPrepayment") == true)
                                                               select new { parent, child };



            List<string> prepaymentIdsStillActive = new List<string>();
            List<string> prepaymentIdsToBeCancelled = new List<string>();
            List<string> prepaymentIdsNotToBeCancelled = new List<string>();


            //remove voucherid
            foreach (var item in poItemsWithPrepaymentDeactivatedLinkToMasterQuery)
            {
                item.parent.VoucherId = 0;
                var poItmId = Convert.ToInt32(item.parent.PurchaseOrderStockId);
                var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);

                //if poItem already deleted or removed

                if (poItem != null)
                    if (poItem.PrepaymentVoucherId != null || poItem.PrepaymentDocumentIds != null)
                    {
                        var POItemsThatUsesTheSameVoucherMarkedForRemovalQry = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                                                               where (StockTransactionDetail.Field<int>("VoucherId") == poItem.PrepaymentVoucherId || StockTransactionDetail.Field<string>("PrepaymentDocumentIds") == poItem.PrepaymentDocumentIds) && StockTransactionDetail.Field<bool>("IsPrepayment") == true
                                                                               select StockTransactionDetail;

                        bool IsPrepaymentUsed = false;

                        //check if other PO items used the same prepayment voucher
                        foreach (var poItemWithActivePrePayment in poItemsWithPrepaymentActiveLinkToMasterQuery)
                        {
                            if (poItemWithActivePrePayment.parent.VoucherId > 0)
                            {
                                if (!prepaymentIdsStillActive.Contains(poItemWithActivePrePayment.parent.VoucherId.ToString()))
                                    prepaymentIdsStillActive.Add(poItemWithActivePrePayment.parent.VoucherId.ToString());

                            }
                            if (!string.IsNullOrEmpty(poItemWithActivePrePayment.parent.PrepaymentDocumentIds))
                            {
                                string[] ppIDs = poItemWithActivePrePayment.parent.PrepaymentDocumentIds.Split(';');

                                for (int i = 0; i < ppIDs.Length; i++)
                                {
                                    if (!prepaymentIdsStillActive.Contains(ppIDs[i]))
                                        prepaymentIdsStillActive.Add(ppIDs[i]);
                                }
                            }

                        }

                        //scan prepayment vouchers to be cancelled
                        if (item.parent.VoucherId > 0)
                            if (!prepaymentIdsStillActive.Contains(item.parent.VoucherId.ToString()))
                            {
                                prepaymentIdsToBeCancelled.Add(item.parent.VoucherId.ToString());
                            }

                        if (item.parent.PrepaymentDocumentIds != null)
                        {
                            string[] ppIDs = item.parent.PrepaymentDocumentIds.Split(';');

                            for (int i = 0; i < ppIDs.Length; i++)
                            {

                                if (!prepaymentIdsStillActive.Contains(ppIDs[i]))
                                {
                                    var voucherToBeCancelled = xp.VoucherHeader.GetByDocumentId(Convert.ToInt32(ppIDs[i]));

                                    if (voucherToBeCancelled != null)
                                    {
                                        if (!voucherToBeCancelled.IsCancelled)
                                        {
                                            decimal PrepaymentAmount = 0;
                                            var docPrePaymentCVInfo = VoucherHeaderView.GetByDocumentId(Convert.ToInt32(ppIDs[i]), session);
                                            CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherToBeCancelled.VoucherId);

                                            if (prePaymentChk != null)
                                            {
                                                PrepaymentAmount = prePaymentChk.CheckAmount;

                                                if (prePaymentChk.CheckNumber == null)
                                                    prePaymentChk.CheckNumber = string.Empty;

                                                if (voucherToBeCancelled.IsChecked || voucherToBeCancelled.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                                {
                                                    if (!prepaymentIdsNotToBeCancelled.Contains(ppIDs[i]))
                                                    {
                                                        prepaymentIdsNotToBeCancelled.Add(ppIDs[i]);
                                                    }
                                                }
                                                else //Cancel Prepayment voucher which not yet processed
                                                {
                                                    prepaymentIdsToBeCancelled.Add($"{ppIDs[i]}");
                                                }
                                            }
                                        }

                                    }
                                }

                            }

                        }


                        /*
                        if (!IsPrepaymentUsed)
                        {
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));
                                //cancel the check voucher if not already  processed
                                if (!voucherAffectedByBranchRemoval.IsCancelled)
                                {
                                    decimal PrepaymentAmount = 0;
                                    var docPrePaymentCVInfo = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId), session);

                                    CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherAffectedByBranchRemoval.VoucherId);
                                    if (prePaymentChk != null)
                                        PrepaymentAmount = prePaymentChk.CheckAmount;

                                    if (prePaymentChk.CheckNumber == null)
                                        prePaymentChk.CheckNumber = string.Empty;
                                    if (voucherAffectedByBranchRemoval.IsChecked || voucherAffectedByBranchRemoval.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                    {
                                        //do not Cancel prepayment Voucher which has check number already supplied
                                        vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                                    }
                                    else //Cancel Prepayment voucher which not yet processed
                                    {
                                        //Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Prepayment removed from " + PODocInfo.DocNo);
                                        //purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                                        //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherAffectedByBranchRemoval.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                        //purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                    }
                                }
                            }

                            if (poItem.PrepaymentDocumentIds != null)
                            {
                                string[] prePaymentDocIds = poItem.PrepaymentDocumentIds.Split(',');
                                //cancel the prepayment voucher if not already  processed

                                for (int i = 0; i < prePaymentDocIds.Length; i++)
                                {
                                    int docId = Convert.ToInt32(prePaymentDocIds[i]);
                                    xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByDocumentId(docId, session);
                                    if (!voucherAffectedByBranchRemoval.IsCancelled)
                                    {
                                        decimal PrepaymentAmount = 0;
                                        var docPrePaymentCVInfo = VoucherHeaderView.GetByDocumentId(docId, session);
                                        CheckRegister prePaymentChk = CheckRegister.GetByVoucherId(voucherAffectedByBranchRemoval.VoucherId);
                                        if (prePaymentChk != null)
                                            PrepaymentAmount = prePaymentChk.CheckAmount;
                                        if (prePaymentChk.CheckNumber == null)
                                            prePaymentChk.CheckNumber = string.Empty;
                                        if (voucherAffectedByBranchRemoval.IsChecked || voucherAffectedByBranchRemoval.IsPaid || prePaymentChk.CheckNumber != string.Empty)
                                        {
                                            //do not Cancel prepayment Voucher which has check number already supplied
                                            vouchersAffected += docPrePaymentCVInfo.DocNo + " is NOT CANCELLED. Reason: already processed, check number already supplied.\n";
                                        }
                                        else //Cancel Prepayment voucher which not yet processed
                                        {
                                            Enterprise.Controls.xfrmVoucher.CancelVoucher(voucherAffectedByBranchRemoval, "Prepayment removed from " + PODocInfo.DocNo);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(docPrePaymentCVInfo.DocumentId, isRemove: true);
                                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(purchaseOrder.TransactionDate), PODocInfo.DocNo + " with PO Item ID#:" + string.Format("{0:0000000}", poItem.PurchaseOrderStockId) + " removed Voucher " + docPrePaymentCVInfo.DocNo + " w/ Doc ID#:" + string.Format("{0:0000000}", docPrePaymentCVInfo.DocumentId), "PO-Edit", hostBranch: Branch.GetByBranchId((int)voucherAffectedByBranchRemoval.HostBranchId), MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                                            purchaseOrder.UpdateCheckVoucherDocumentIds(voucherAffectedByBranchRemoval.DocumentId, isRemove: true);
                                            poItem.UpdatePrepaymentDocumentIds(docId, isRemove: true);
                                        }
                                    }
                                }

                            }

                        }

                        poItem.PrepaymentVoucherId = null;
                        poItem.PrepaymentDocumentIds = null;
                        poItem.CostCenterId = null;
                        poItem.Save();
                        poItem.Reload();
                        */

                    }


            }

            string docInfos = string.Empty;
            foreach (string id in prepaymentIdsToBeCancelled)
            {
                if (id != null)
                {
                    if (!prepaymentIdsNotToBeCancelled.Contains(id))
                    {
                        int docId = Convert.ToInt32(id);
                        var cvDocInfo = DocumentInfoView.GetByDocumentId(docId, session);
                        if (cvDocInfo != null)
                        {
                            if (docInfos == string.Empty)
                                docInfos = cvDocInfo.DocNo;
                            else
                                docInfos += ", " + cvDocInfo.DocNo;
                        }
                    }
                }
            }

            if (docInfos != string.Empty)
            {
                findingsMessage += $"\n{docInfos} will be cancelled because some PO Items were excluded in the prepayment\n";
            }

            docInfos = string.Empty;

            foreach (string id in prepaymentIdsStillActive)
            {
                if (id != null)
                {
                    int docId = Convert.ToInt32(id);
                    var cvDocInfo = DocumentInfoView.GetByDocumentId(docId, session);
                    if (cvDocInfo != null)
                    {
                        if (docInfos == string.Empty)
                            docInfos = cvDocInfo.DocNo;
                        else
                            docInfos += ", " + cvDocInfo.DocNo;

                    }
                }
            }

            if (docInfos != string.Empty)
            {
                findingsMessage += $"\n{docInfos} will be modified because some PO Item/s were excluded in this prepayment\n";
            }

            docInfos = string.Empty;
            foreach (string id in prepaymentIdsNotToBeCancelled)
            {
                if (id != null)
                {

                    int docId = Convert.ToInt32(id);
                    var cvDocInfo = DocumentInfoView.GetByDocumentId(docId, session);
                    if (cvDocInfo != null)
                    {
                        if (docInfos == string.Empty)
                            docInfos = cvDocInfo.DocNo;
                        else
                            docInfos += ", " + cvDocInfo.DocNo;
                    }

                }
            }

            if (docInfos != string.Empty)
            {
                findingsMessage += $"\n{docInfos} will be not be Cancelled.\n";
            }


            //assign the same prepayment voucher for items newly added
            var poItemsWithActivePrepaymentCV = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                                                    where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<int>("PurchaseRequestBranchId") > 0 && (StockTransactionDetail.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(StockTransactionDetail.PrepaymentDocumentIds)) && StockTransactionDetail.Field<bool>("IsPrepayment") == true
                                                    group StockTransactionDetail by new
                                                    {
                                                        StockTransactionDetail.PurchaseRequestBranchId,
                                                        StockTransactionDetail.CostCenterId,
                                                        StockTransactionDetail.VoucherId,
                                                        StockTransactionDetail.PrepaymentDocumentIds
                                                    };

            var poItemRowsWithActivePrepaymentCV = poItemsWithActivePrepaymentCV.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
            });

            //  in query1 on new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.VoucherId } equals new { itemDescription.PurchaseRequestBranchId, itemDescription.VoucherId }

            var voucherToBeCreatedQuery = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                          join child in poItemRowsWithActivePrepaymentCV on new { parent.PurchaseRequestBranchId, parent.CostCenterId } equals new { child.PurchaseRequestBranchId, child.CostCenterId }
                                          where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") == 0 || string.IsNullOrEmpty(parent.PrepaymentDocumentIds)) && parent.Field<bool>("IsPrepayment") == true
                                          select new { parent, child };

      
            //assign same voucherId from other items with the same PR BranchId
            foreach (var item in voucherToBeCreatedQuery)
            {
                if (item.parent.IsPrePayment)
                {
                    if (Convert.ToInt32(item.child.VoucherId) > 0 && Convert.ToInt32(item.parent.VoucherId)==0)
                    {
                        item.parent.VoucherId = Convert.ToInt32(item.child.VoucherId);
                    }
                    if (string.IsNullOrEmpty(item.parent.PrepaymentDocumentIds) && !string.IsNullOrEmpty(item.child.PrepaymentDocumentIds))
                    {
                        item.parent.PrepaymentDocumentIds = item.child.PrepaymentDocumentIds;

                        string[] prePaymentDocIds = null;
                        prePaymentDocIds = item.child.PrepaymentDocumentIds.Contains(';') ? item.child.PrepaymentDocumentIds.Split(';') : item.child.PrepaymentDocumentIds.Split(',');
                        //cancel the prepayment voucher if not already  processed
                        var additionalPrepaymentAmount = item.parent.TotalCostTaxIncluded/prePaymentDocIds.Length;

                        for (int i = 0; i < prePaymentDocIds.Length; i++)
                        {
                            int docId = Convert.ToInt32(prePaymentDocIds[i]);
                            xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByDocumentId(docId, session);

                            if (voucherAffectedByBranchRemoval != null)
                                if (!voucherAffectedByBranchRemoval.IsCancelled)
                                {
                                    // decimal PrepaymentAmount = 0;
                                    // var docPrePaymentCVInfo = VoucherHeaderView.GetByDocumentId(docId, session);
                                    findingsMessage += $"\n {Math.Round(additionalPrepaymentAmount, 2)} will be added to {Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherAffectedByBranchRemoval.DocumentId).DocNo}\n";

                                }
                        }
                    }
                }

            }

            var poItemsWithPreviouslyAssignedPrepaymentCV = from parent in dataset.StockTransactionDetail.AsEnumerable()
                                                            where parent.Field<Boolean>("IsSelected") && (parent.Field<int>("VoucherId") > 0 || !string.IsNullOrEmpty(parent.PrepaymentDocumentIds))
                                                            select new { parent };


            //assign same voucherId from other items with the same PR BranchId
            int previousVoucherId = 0;
            previousPrepaymentVoucherDocumentIds = string.Empty;
           
            foreach (var item in poItemsWithPreviouslyAssignedPrepaymentCV)
            {
                if (item.parent.VoucherId > 0)
                {
                    int voucherId = Convert.ToInt32(item.parent.VoucherId);
                    //if current voucher hostbranch is not equal to assign requesting branch
                    if (xp.VoucherHeader.GetByVoucherId(voucherId, session).HostBranchId != item.parent.PurchaseRequestBranchId)
                    {
                        bool isVoucherPresent = false;
                        foreach (var itm in poItemsWithPreviouslyAssignedPrepaymentCV)
                        {
                            if (item.parent.PurchaseRequestBranchId == itm.parent.PurchaseRequestBranchId && item.parent.VoucherId != itm.parent.VoucherId)
                            {
                                int innerVoucherId = Convert.ToInt32(itm.parent.VoucherId);
                                if (xp.VoucherHeader.GetByVoucherId(innerVoucherId, session).HostBranchId == itm.parent.PurchaseRequestBranchId)
                                {
                                    previousVoucherId = item.parent.VoucherId;
                                    item.parent.VoucherId = itm.parent.VoucherId;
                                    isVoucherPresent = true;
                                    break;
                                }
                            }
                           
                        }
                        if (!isVoucherPresent)
                        {
                            item.parent.VoucherId = 0;
                        }
                    }
                }              
        
            }
         
         
            #endregion  "PRBranch Voucher"


            //linQ to group by requesting branch Id
            var POItemsWithPrepaymetQry = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                         where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                         group StockTransactionDetail by new
                         {
                             StockTransactionDetail.PurchaseRequestBranchId,
                             StockTransactionDetail.CostCenterId,
                             StockTransactionDetail.VoucherId,
                             StockTransactionDetail.PrepaymentDocumentIds,

                         };

            //LINQ to combine items with the same requesting branch
            var POItemsRowsWithPrepaymetQry = POItemsWithPrepaymetQry.Select(c => new
            {
                PurchaseRequestBranchId = c.Key.PurchaseRequestBranchId,
                CostCenterId = c.Key.CostCenterId,
                VoucherId = c.Key.VoucherId,
                PrepaymentDocumentIds = c.Key.PrepaymentDocumentIds,
                PrepaymentAmount = c.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),
                PurchaseOrderStockIds = string.Join(", ", c.Select(x => string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + ":" + (string.IsNullOrEmpty(x.PrepaymentDocumentIds)?"0000000":(!string.IsNullOrEmpty(x.PrepaymentDocumentIds) ? x.PrepaymentDocumentIds:(string.Format("{0:0000000}", x.Field<int>("VoucherId"))))))), //No uses yet for field VoucherId
                Description2 = string.Join(", ", c.Select(x => "PO Item ID" +
                "#" + string.Format("{0:0000000}", x.Field<int>("PurchaseOrderStockId")) + " Desc: (" + x.Field<decimal>("Quantity").ToString("###,### ") + x.Field<string>("UnitOfMeasure").Trim() + ") " + x.Field<string>("Description").ToString().Trim() + " Cost: " + string.Format("{0:n2}", x.Field<decimal>("TotalCostTaxIncluded"))))
            });

            // joined into to be included
            var query = from StockTransactionDetail in dataset.StockTransactionDetail.AsEnumerable()
                        join itemDescription in POItemsRowsWithPrepaymetQry on
                        new { StockTransactionDetail.PurchaseRequestBranchId, StockTransactionDetail.CostCenterId, StockTransactionDetail.VoucherId, StockTransactionDetail.PrepaymentDocumentIds }
                        equals
                        new { itemDescription.PurchaseRequestBranchId, itemDescription.CostCenterId, itemDescription.VoucherId, itemDescription.PrepaymentDocumentIds }
                        where StockTransactionDetail.Field<Boolean>("IsSelected") && StockTransactionDetail.Field<Boolean>("IsPrepayment")
                        group StockTransactionDetail by new
                        {
                            StockTransactionDetail.PurchaseRequestBranchId,
                            StockTransactionDetail.CostCenterId,
                            StockTransactionDetail.VoucherId,
                            StockTransactionDetail.PrepaymentDocumentIds,
                            itemDescription.Description2,
                            itemDescription.PurchaseOrderStockIds
                        }
                        into g
                        select new
                        {
                            PurchaseRequestBranchId = g.Key.PurchaseRequestBranchId,
                            CostCenterId = g.Key.CostCenterId,
                            PrepaymentVoucherId = g.Key.VoucherId,
                            PrepaymentDocumentIds = g.Key.PrepaymentDocumentIds,
                            ItemDescription = g.Key.Description2,
                            PurchaseOrderStockIds = g.Key.PurchaseOrderStockIds,
                            PrepaymentAmount = g.Sum(order => order.Field<decimal>("TotalCostTaxIncluded")),

                        };

            decimal totalPrepayment = 0;
            decimal prePaymentAmount = 0;
            int numberOfPayments = 0;

            #endregion 

            List<string> prePaymentVouchers = new List<string>();

            foreach (var order in query)
            {
                if (order != null)
                {
                    prePaymentAmount = order.PrepaymentAmount;
                    Branch branch = null;
                    branch = Branch.GetByBranchId(id: order.PurchaseRequestBranchId, session: session);
                    bool IsEdit = false;
                    bool IsDataChanged = false;
                    if (branch == null) 
                    {
                        branch = Enterprise.Controls.Globals.DefaultBranch;
                    }

                    if (branch != null)
                    {
                        xp.VoucherHeader voucherHeader = null;
                        var companyAccountSetup = CompanyAccountingSetup.GetByCompanyId(branch.CompanyId, branch.BranchId);

                        string[] poItemIds = order.PurchaseOrderStockIds.Split(',');
                        int prePaymentVoucherId = 0;
                        bool isNoVoucherDetected = false;
                        int lastVoucherId = 0;
                        bool IsVoucherExist = false;

                        foreach (string n in poItemIds)
                        {
                            string prePaymentDocIds = Convert.ToString(n.Substring(n.IndexOf(':') + 1));

                            string[] ppDocIds = prePaymentDocIds.Split(';');
                            int numVouchers = 0;

                            //parse the prepayment document ids exists
                            foreach (string docId in ppDocIds)
                            {
                                if (docId != null)
                                    if (Convert.ToInt32(docId) > 0)
                                    {
                                        prePaymentVoucherId = Convert.ToInt32(docId);
                                        if (prePaymentVoucherId > 0)
                                        {
                                            lastVoucherId = prePaymentVoucherId;
                                            voucherHeader = xp.VoucherHeader.GetByDocumentId(Convert.ToInt32(lastVoucherId));
                                            if (voucherHeader != null)
                                                if (!voucherHeader.IsCancelled)
                                                {
                                                    numVouchers++;
                                                    prePaymentVouchers.Add($"{voucherHeader.VoucherId}:{voucherHeader.TotalAmount}");
                                                }

                                        }
                                    }
                            }

                            decimal additionalPrepaymentAmount = 0;
                            additionalPrepaymentAmount = order.PrepaymentAmount / (numVouchers == 0 ? 1 : numVouchers);

                            foreach (string docId in ppDocIds)
                            {
                                if (docId != null)
                                    if (Convert.ToInt32(docId) > 0)
                                    {
                                        prePaymentVoucherId = Convert.ToInt32(docId);

                                        if (prePaymentVoucherId > 0)
                                        {
                                            lastVoucherId = prePaymentVoucherId;
                                            voucherHeader = xp.VoucherHeader.GetByDocumentId(Convert.ToInt32(lastVoucherId));

                                            if (voucherHeader != null)
                                            {
                                                if (prepaymentVoucherList.Count > 0)
                                                    IsVoucherExist = prepaymentVoucherList.Any(x => x.VoucherId == voucherHeader.VoucherId);

                                                if (!IsVoucherExist)
                                                {
                                                    string findingsMsg = string.Empty;
                                                    GeneratePrepaymentDef(purchaseOrder: purchaseOrder, orderDate: orderDate, itemDescription: order.ItemDescription, prePaymentAmount: order.PrepaymentAmount, hostBranch: branch, providerId: provider.ProviderId, prepaymentVoucherList: ref prepaymentVoucherList, findingsMessage: out findingsMsg, costCenterId: order.CostCenterId, prepaymentDocumentIds: order.PrepaymentDocumentIds);

                                                    //check if voucher is not cancelled
                                                    if (!voucherHeader.IsCancelled)
                                                    {

                                                        //if supplier was changed
                                                        if (voucherHeader.ProviderId != purchaseOrder.ProviderId)
                                                        {
                                                            findingsMessage += "Supplier was changed in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + "\n";
                                                            voucherHeader = null;
                                                            isNoVoucherDetected = true;
                                                        }
                                                    }
                                                    //if voucher is cancelled, treat as no voucher detected                                           
                                                    else
                                                    {
                                                        voucherHeader = null;
                                                        isNoVoucherDetected = true;
                                                    }
                                                }

                                            }

                                            if (isNoVoucherDetected)
                                                break;
                                        }
                                        else
                                            isNoVoucherDetected = true;
                                    }
                            }


                        }

                        //create new voucher if no voucher is detected
                        if (order.PrepaymentVoucherId == 0 || isNoVoucherDetected)
                        {

                            //findingsMessage += "A new Prepayment Voucher will be created for " + order.ItemDescription + "\n";

                        }

                        //edit voucher if voucher is detected
                        else
                        {
                            IsEdit = true;
                            int voucherdocId = 0;
                            DocumentInfoView docInfo = null;

                            if (lastVoucherId > 0)
                            {
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(lastVoucherId));
                                voucherdocId = voucherHeader.DocumentId;
                            }
                            else
                            {
                                voucherHeader = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(order.PrepaymentVoucherId));
                                voucherdocId = voucherHeader.DocumentId;
                            }

                            docInfo = DocumentInfoView.GetByDocumentId(voucherdocId, session);

                            numberOfPayments = 1;

                            if (voucherHeader.TotalAmount != order.PrepaymentAmount)
                            {
                                IsDataChanged = true;
                                var chk = CheckRegister.GetByVoucherId((int)voucherHeader.VoucherId, session);
                                // chk if voucher is already processed, meaning check number is already supplied
                                if (chk != null)
                                    if (chk.CheckNumber != null)
                                        if (chk.CheckNumber.Trim() != string.Empty)
                                        {
                                            //check voucher prepayment matched with the prepayment amount
                                            if (voucherHeader.TotalAmount < order.PrepaymentAmount)
                                            {

                                                var msg = $"{docInfo.DocNo} w/ Check Amount of {voucherHeader.TotalAmount.ToString("N2")} is already processed. This will create a new prepayment Check Voucher. Create Full Payment?\n if NO, it will be a partial payment and multiple check vouchers will be created. You will prompted hom much each amount. \n ";
                                                DialogResult dr = MessageBox.Show(msg, "Pre-payment Mode", MessageBoxButtons.YesNoCancel);

                                                if (dr == DialogResult.No)
                                                {
                                                    string input = Microsoft.VisualBasic.Interaction.InputBox("How many payments?", $"{branch.BranchCode} Prepayment {order.PrepaymentAmount.ToString("N2")}", "1");
                                                    if (input != "")
                                                    {
                                                        numberOfPayments = Convert.ToInt32(input);
                                                    }

                                                    if (numberOfPayments > 1)
                                                    {

                                                        prePaymentAmount = Math.Round(order.PrepaymentAmount / numberOfPayments, 2);
                                                        for (int i = 1; i <= numberOfPayments; i++)
                                                        {
                                                            prepaymentDetailList.Add(new PrepaymentDetails() { HostBranchId = branch.BranchId, CostCenterId = order.CostCenterId, PrepaymentAmount = prePaymentAmount, PODocInfo = PODocInfo, ItemDescription = order.ItemDescription, VoucherId = voucherHeader.VoucherId, PurchaseOrderStockIds = order.PurchaseOrderStockIds });
                                                        }
                                                        findingsMessage += "Prepayment amount was changed from " + voucherHeader.TotalAmount.ToString("N2") + " to " + prePaymentAmount.ToString("N2") + " in " + docInfo.DocNo + "\n";
                                                    }
                                                    else
                                                    {
                                                        prePaymentAmount = order.PrepaymentAmount;

                                                        prepaymentDetailList.Add(new PrepaymentDetails() { HostBranchId = branch.BranchId, CostCenterId = order.CostCenterId, PrepaymentAmount = prePaymentAmount, PODocInfo = PODocInfo, ItemDescription = order.ItemDescription, PurchaseOrderStockIds = order.PurchaseOrderStockIds });
                                                    }

                                                }

                                                if (dr == DialogResult.Yes)
                                                {
                                                    prePaymentAmount = order.PrepaymentAmount;
                                                    findingsMessage += "Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + prePaymentAmount + " in " + docInfo.DocNo + "\n";
                                                }
                                                else if (dr == DialogResult.No)
                                                {
                                                    prepaymentDetailList.Add(new PrepaymentDetails() { HostBranchId = branch.BranchId, CostCenterId = order.CostCenterId, PrepaymentAmount = prePaymentAmount, PODocInfo = PODocInfo, ItemDescription = order.ItemDescription, VoucherId = voucherHeader.VoucherId, PurchaseOrderStockIds = order.PurchaseOrderStockIds });
                                                }
                                                else
                                                {
                                                    MessageBox.Show("Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + prePaymentAmount + " in " + docInfo.DocNo + " which is already processed. please correct");
                                                }

                                                findingsMessage += "Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + prePaymentAmount + " in " + docInfo.DocNo + "\n";

                                            }
                                            //voucher amount > prepayment amount
                                            else
                                            {
                                                MessageBox.Show("Attempted to decrease check amount in " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo + " which is already processed. please correct");
                                            }

                                        }
                            }

                        }

                        numberOfPayments = 1;

                        //create prepayment vouchers
                        if (voucherHeader == null || string.IsNullOrEmpty(order.PrepaymentDocumentIds))
                        {
                            string findingsMsg = string.Empty;
                            GeneratePrepaymentDef(purchaseOrder: purchaseOrder, orderDate: orderDate, itemDescription: order.ItemDescription, prePaymentAmount: order.PrepaymentAmount, hostBranch: branch, providerId: provider.ProviderId, findingsMessage: out findingsMsg, prepaymentVoucherList: ref prepaymentVoucherList, costCenterId: order.CostCenterId, prepaymentDocumentIds: order.PrepaymentDocumentIds);

                        }
                        //edit prepayment vouchers
                        else
                        {
                            if (prepaymentVoucherList.Count > 0)
                                IsVoucherExist = prepaymentVoucherList.Any(x => x.VoucherId == voucherHeader.VoucherId);

                        }

                        voucherHeader = null;

                        docLogCV = null;
                    }
                    else
                    {
                        //get PurchaseOrderStockIds affected by the prepayment
                        string[] purchaseOrderStockIds = order.PurchaseOrderStockIds.Split(',');
                        decimal totalPrepaymentToCancel = prePaymentAmount;

                        foreach (string purchaseOrderStockId in purchaseOrderStockIds)
                        {
                            var poItmId = Convert.ToInt32(purchaseOrderStockId.Substring(0, purchaseOrderStockId.IndexOf(':')));

                            if (poItmId > 0)
                            {
                                var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(poItmId, session);

                                if (poItem.PrepaymentVoucherId != null)
                                {
                                    if (poItem.IsPurchaseRequestBranchPaid)
                                        MessageBox.Show("Cannot remove prepayment because it was already paid to the supplier");
                                    else
                                    {
                                        xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));

                                        //if voucher was changed                             
                                        //Cancel affected prepayment voucher

                                        if (!voucherAffectedByBranchRemoval.IsCancelled)
                                        {
                                            bool isOKToProceedCancelVoucher = true;
                                            if (voucherAffectedByBranchRemoval.IsChecked)
                                            {
                                                MessageBox.Show("Cannot remove prepayment because it was already marked CHECKED.");
                                                isOKToProceedCancelVoucher = false;
                                            }
                                            else
                                            {
                                                if (voucherAffectedByBranchRemoval.TotalAmount != totalPrepaymentToCancel)
                                                {
                                                    //check if other PO items used the same prepayment voucher
                                                    XPCollection prepaymentVoucher = PurchaseOrderDetailForStock.GetByPrepaymentVoucherId(Convert.ToInt32(voucherAffectedByBranchRemoval.VoucherId), session: session);
                                                    if (prepaymentVoucher.Count > 1)
                                                    {
                                                        //use LINQ to update the grid
                                                        var result = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                                                                     where POItem.PurchaseOrderStockId == poItem.PurchaseOrderStockId
                                                                     select POItem;

                                                        foreach (var item in result)
                                                        {
                                                            item.VoucherId = 0;    //clear prepayment Voucher in stocktransaction detail
                                                        }

                                                        // if used by other PO items
                                                        //clear this this voucher from this PO Item only but do not cancel voucher
                                                        totalPrepaymentToCancel -= Convert.ToDecimal(poItem.TotalCostTaxIncluded);
                                                        /*
                                                        //isOKToProceedCancelVoucher = false;
                                                        //poItem.PurchaseRequestBranchId = null;
                                                        //poItem.PrepaymentVoucherId = null;
                                                        //poItem.Save();
                                                        //poItem.Reload();
                                                        */
                                                        isOKToProceedCancelVoucher = false;
                                                    }
                                                    else
                                                    {
                                                        if (prepaymentVoucher.Count == 1)
                                                        {
                                                            // if only one PO item is used by this prepayment voucher
                                                            isOKToProceedCancelVoucher = true;
                                                        }
                                                        else
                                                        {
                                                            isOKToProceedCancelVoucher = false;
                                                            //if Total Prepayment involves more than 1 prepayment vouchers
                                                        }
                                                    }

                                                    IsDataChanged = true;

                                                    var chk = CheckRegister.GetByVoucherId((int)voucherAffectedByBranchRemoval.VoucherId, session);
                                                    if (chk != null)
                                                        if (chk.CheckNumber != null)
                                                            if (chk.CheckNumber.Trim() != string.Empty)
                                                            {
                                                                MessageBox.Show("Cannot remove prepayment because the check number for this prepayment CV is already SET. Please contact finance officer");
                                                                isOKToProceedCancelVoucher = false;

                                                            }
                                                }
                                            }


                                        }
                                    }
                                }

                            }
                        }
                    }

                }
            }

            if (previousPrepaymentVoucherDocumentIds != string.Empty)
            {
                int[] nums = Array.ConvertAll(previousPrepaymentVoucherDocumentIds.Split(','), int.Parse);

                foreach (int n in nums)
                {
                    if (purchaseOrder != null)
                        if (purchaseOrder.CheckVoucherDocumentIds != null)
                            if (!purchaseOrder.CheckVoucherDocumentIds.Contains(n.ToString()))
                            {
                                var docRemovedCV = DocumentInfoView.GetByDocumentId(n, session);
                                findingsMessage += $"Prepayment voucher  {PODocInfo.DocNo} is going to be cancelled \n";
                            }
                }
            }


            if (findingsMessage != string.Empty)
            {
                MessageBox.Show(findingsMessage, "Prepayment Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return true ;
        }






        // Helper methods
        private void InitializeDataRows(EnterpriseDataset dataset)
        {
            foreach (DataRow row in dataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"])) row["IsSelected"] = false;
                if (Convert.IsDBNull(row["IsPrepayment"])) row["IsPrepayment"] = false;
                if (Convert.IsDBNull(row["VoucherId"])) row["VoucherId"] = 0;
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"])) row["PurchaseRequestBranchId"] = 0;
                if (Convert.IsDBNull(row["PurchaseOrderStockId"])) row["PurchaseOrderStockId"] = 0;
                if (Convert.IsDBNull(row["CostCenterId"])) row["CostCenterId"] = 0;
                if (Convert.IsDBNull(row["PrepaymentDocumentIds"]))
                    row["PrepaymentDocumentIds"] = string.Empty;
                else
                    row["PrepaymentDocumentIds"] = row["PrepaymentDocumentIds"].ToString().Trim().Replace(',', ';');
            }
        }

        public List<cVoucher> GeneratePrepaymentDef(PurchaseOrder purchaseOrder, DateTime orderDate, string itemDescription, decimal prePaymentAmount, Branch hostBranch, int providerId, out string findingsMessage, ref List<cVoucher> prepaymentVoucherList, int? costCenterId = null, string prepaymentDocumentIds = "", string purchaseOrderStockIds = "", Session session = null)
        {
            findingsMessage = string.Empty;

            int numberOfPayments = 1;
            DateTime disbursementDate = purchaseOrder != null ? purchaseOrder.TransactionDate : orderDate;
            decimal paymentAmount = prePaymentAmount;
            xp.VoucherHeader voucherHeader = null;
            int lastVoucherId = 0;
            string paymentSequenceAndVoucherIds = string.Empty;
            DocumentInfoView PODocInfo = null;

            if (session == null)
                session = new Session();

            if (purchaseOrder != null)
            {
                if (purchaseOrder.DocumentId > 0)
                    PODocInfo = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId, session: session);
            }

            CompanyAccountingSetup accountSetup = CompanyAccountingSetup.GetByCompanyId(CompanyId: hostBranch.CompanyId, branchId: hostBranch.BranchId, session: session);

            string particulars = string.Empty;

            if (PODocInfo != null)
                particulars = $"Prepayment for purchases with PO reference ->{PODocInfo.DocNo}, Re:{itemDescription}";
            else
                particulars = $"Prepayment for purchases with Re:{itemDescription}";

            string[] ppDocIds = prepaymentDocumentIds.Split(';');
            int numVouchers = 0;

            //parse the prepayment document ids exists
            foreach (string docId in ppDocIds)
            {
                if (docId != null)
                    if (!string.IsNullOrEmpty(docId))
                    {
                        var prePaymentVoucherId = Convert.ToInt32(docId);
                        if (prePaymentVoucherId > 0)
                        {
                            lastVoucherId = prePaymentVoucherId;
                            voucherHeader = xp.VoucherHeader.GetByDocumentId(Convert.ToInt32(lastVoucherId));
                            if (voucherHeader != null)
                            {
                                //if voucher is not cancelled, chk check number not set
                                if (!voucherHeader.IsCancelled)
                                {
                                    if (DocumentLog.GetByDocumentId(voucherHeader.DocumentId, session).DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                                    {
                                        var chk = CheckRegister.GetByVoucherId(voucherHeader.VoucherId, session);
                                        if (chk != null)
                                        {
                                            //if check number not set, allow change
                                            if (chk.CheckNumber != null)
                                                if (chk.CheckNumber.Trim() != string.Empty)
                                                {
                                                    var chkDocInfo = DocumentInfoView.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId), session);
                                                    findingsMessage += ($"\n-Cannot alter {chkDocInfo.DocNo} with check amount  of {chk.CheckAmount.ToString("N2")} because check number for this prepayment CV is already SET. Please contact finance officer\n");
                                                }
                                                else
                                                {
                                                    if (paymentSequenceAndVoucherIds != string.Empty)
                                                        paymentSequenceAndVoucherIds += ",";
                                                    paymentSequenceAndVoucherIds += $"{numVouchers}:{voucherHeader.VoucherId}-{voucherHeader.TotalAmount}";
                                                    numVouchers++;
                                                }
                                        }
                                    }
                                    else
                                    {
                                        if (paymentSequenceAndVoucherIds != string.Empty)
                                            paymentSequenceAndVoucherIds += ",";
                                        paymentSequenceAndVoucherIds += $"{numVouchers}:{voucherHeader.VoucherId}-{voucherHeader.TotalAmount}";
                                        numVouchers++;
                                    }
                                }
                                //if cancelled create new voucher
                                else
                                {
                                    numVouchers++;
                                    if (paymentSequenceAndVoucherIds != string.Empty)
                                        paymentSequenceAndVoucherIds += ",";
                                    paymentSequenceAndVoucherIds += $"{numVouchers}:{0}-{0}";
                                    findingsMessage += $"\n-A new check voucher will created for {numVouchers.Ordinal()} payment.\n";
                                }
                            }
                        }
                    }

            }


            decimal additionalPrepaymentAmount = 0;

            additionalPrepaymentAmount = prePaymentAmount / (numVouchers == 0 ? 1 : numVouchers);

            string input = string.Empty;

            string[] paymentSeqVoucherIds = paymentSequenceAndVoucherIds.Split(',');

            if (numVouchers == 0)
            {
                input = Microsoft.VisualBasic.Interaction.InputBox("How many payments?", $"{hostBranch.BranchCode} Prepayment {prePaymentAmount.ToString("N2")}", "1");
            }

            if (input != "")
            {
                numberOfPayments = Convert.ToInt32(input);
            }
            else
            {
                numberOfPayments = numVouchers;
            }


            xp.VoucherHeader vHeader = null;
            XPCollection vDetails = null;
            int voucherId = 0;

            if (numberOfPayments > 1)
            {
                decimal remainingAmount = prePaymentAmount;
                prepaymentDetailList.Clear();
                DateTime? lastDate = null;
                prePaymentAmount = Math.Round(prePaymentAmount / numberOfPayments, 2);

                for (int i = 0; i < numberOfPayments; i++)
                {
                    voucherId = 0;

                    if (paymentSequenceAndVoucherIds != string.Empty)
                    {
                        if (i.ToString() == paymentSeqVoucherIds[i].Substring(0, paymentSeqVoucherIds[i].IndexOf(':')))
                        {
                            int t = paymentSeqVoucherIds[i].IndexOf('-');
                            int u = paymentSeqVoucherIds[i].IndexOf(':') + 1;

                            voucherId = Convert.ToInt32(paymentSeqVoucherIds[i].Substring(paymentSeqVoucherIds[i].IndexOf(':') + 1, t - u));
                            prePaymentAmount = Convert.ToDecimal(paymentSeqVoucherIds[i].Substring(paymentSeqVoucherIds[i].IndexOf('-') + 1));
                        }
                    }

                    vHeader = null;

                    vDetails = null;

                    if (voucherId > 0)
                    {
                        vHeader = xp.VoucherHeader.GetByVoucherId(voucherId);
                        if (vHeader != null)
                        {
                            if (vHeader.IsCancelled)
                            {
                                voucherId = 0;
                            }
                        }
                        else
                        {
                            prePaymentAmount = vHeader.TotalAmount;
                            remainingAmount = prePaymentAmount;
                        }
                    }

                    // Amount input
                    string amountPrompt = $"Payment {i + 1} of {numberOfPayments}\n" +
                                        $"Remaining amount: {remainingAmount:N2}";

                    string amountInput = Microsoft.VisualBasic.Interaction.InputBox(Prompt: amountPrompt, Title:
                        $"Payment {i} Amount",
                        i == numberOfPayments ? remainingAmount.ToString("N2") : "");

                    if (string.IsNullOrEmpty(amountInput))
                    {
                        amountInput = prePaymentAmount.ToString("N2");
                    }
                    paymentAmount = i == numberOfPayments
                        ? remainingAmount
                        : decimal.Parse(amountInput);

                    if (paymentAmount <= 0 )
                    {
                         throw new Exception("Invalid payment amount entered. Please enter a valid amount.");                        
                    }

                    // Date input
                    string datePrompt = $"Enter disbursement date for Payment {i} (dd/MM/yyyy)";
                    string defaultDate = lastDate?.AddDays(30).ToString("dd/MM/yyyy")
                                     ?? DateTime.Today.ToString("dd/MM/yyyy");

                    string dateInput = Microsoft.VisualBasic.Interaction.InputBox(
                        datePrompt,
                        $"Payment {i} Disbursement Date",
                        defaultDate);

                    disbursementDate = DateTime.ParseExact(
                        dateInput,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture);

                    lastDate = disbursementDate;


                    remainingAmount -= paymentAmount;

                    if (remainingAmount < 0)
                    {
                        MessageBox.Show("Total payments exceed the prepayment amount!");
                        prepaymentDetailList.Clear();
                        //return;
                    }

                    if (PODocInfo != null)
                        particulars = (i == numberOfPayments - 1 ? "Final payment" : ((i + 1).Ordinal() + " Partial payment" + $" of {numberOfPayments} installments")) + $" for {PODocInfo.DocNo} RE:{itemDescription}";
                    else
                        particulars = (i == numberOfPayments - 1 ? "Final payment" : ((i + 1).Ordinal() + " Partial payment" + $" of {numberOfPayments} installments")) + $" for ... RE:{itemDescription}";


                    var voucherDefs = new cVoucher();
                    voucherDefs.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;

                    voucherDefs.HostBranchId = hostBranch.BranchId;
                    voucherDefs.CostCenterId = costCenterId;
                    voucherDefs.ProviderId = providerId;
                    voucherDefs.TransactionDate = disbursementDate;
                    voucherDefs.TotalAmount = Convert.ToDouble(paymentAmount);

                    voucherDefs.Particulars = particulars;

                    if (purchaseOrder != null)
                    {
                        voucherDefs.ReferenceDocumentId = purchaseOrder.DocumentId;

                        voucherDefs.DocReference = DocumentInfoView.GetByDocumentId(purchaseOrder.DocumentId).DocNo;

                        voucherDefs.Tag = purchaseOrderStockIds;
                    }

                    voucherDefs.VoucherId = voucherId;
                    voucherDefs.IsForLiquidation = true;
                    voucherDefs.IsCancelled = false;


                    vDetails = null;

                    if (voucherId > 0)
                    {
                        voucherDefs.VoucherId = voucherId;
                        vDetails = xp.VoucherDetail.GetByVoucherId(voucherId);
                    }
                    else
                    {
                        voucherDefs.VoucherId = 0;
                    }

                    var voucherDetails = new List<cVoucherDetail>();

                    cVoucherDetail voucherDetailDebit = new cVoucherDetail();
                    cVoucherDetail voucherDetailCredit = new cVoucherDetail();


                    voucherDetailDebit.AccountId = (int)accountSetup.AdvancesToSupplierId;

                    voucherDetailDebit.Debit = paymentAmount;
                    voucherDetailDebit.Credit = 0;
                    //voucherDetailDebit.TransactionDate = disbursementDate;
                    voucherDetailDebit.ProviderId = providerId;
                    voucherDetailDebit.CostCenterId = costCenterId;

                    voucherDetailCredit.AccountId = (int)accountSetup.CashOnBankId;

                    var bank = Bank.GetBankByAccountId(voucherDetailCredit.AccountId);
                    if (bank == null)
                    { }
                    else
                    {
                        if (bank.AccountType == "CHECKING")
                        { }
                        else
                        {
                            voucherDefs.DocCode = Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode;
                        }
                    }

                    //voucherDetailCredit.VoucherDetailId = item.VoucherDetailId;
                    voucherDetailCredit.Debit = 0;
                    voucherDetailCredit.Credit = paymentAmount;
                    //voucherDetailCredit.TransactionDate = item.TransactionDate;
                    //voucherDetailCredit.ProviderId = item.ProviderId;
                    voucherDetailCredit.CostCenterId = costCenterId;

                    if (vDetails != null)
                    {
                        foreach (xp.VoucherDetail vDetail in vDetails)
                        {
                            if (vDetail.Debit > 0)
                                if (vDetail.AccountId == (int)voucherDetailDebit.AccountId)
                                {
                                    voucherDetailDebit.VoucherDetailId = vDetail.VoucherDetailId;
                                    voucherDetailDebit.Debit = paymentAmount;
                                    voucherDetailDebit.ProviderId = providerId;
                                    voucherDetailDebit.Credit = 0;
                                }

                            if (vDetail.Credit > 0)
                                if (vDetail.AccountId == (int)voucherDetailCredit.AccountId)
                                {
                                    voucherDetailCredit.VoucherDetailId = vDetail.VoucherDetailId;
                                    voucherDetailCredit.Debit = 0;
                                    voucherDetailCredit.Credit = paymentAmount;
                                }
                        }
                    }

                    voucherDetails.Add(voucherDetailDebit);
                    voucherDetails.Add(voucherDetailCredit);
                    voucherDefs.Detail = voucherDetails;

                    prepaymentVoucherList.Add(voucherDefs);

                }

            }
            else if (numberOfPayments == 1)
            {
                voucherId = 0;
                int i = 0;

                if (paymentSequenceAndVoucherIds != string.Empty)
                {
                    if (i.ToString() == paymentSeqVoucherIds[i].Substring(0, paymentSeqVoucherIds[i].IndexOf(':')))
                    {
                        int t = paymentSeqVoucherIds[i].IndexOf('-');
                        int u = paymentSeqVoucherIds[i].IndexOf(':') + 1;

                        voucherId = Convert.ToInt32(paymentSeqVoucherIds[i].Substring(paymentSeqVoucherIds[i].IndexOf(':') + 1, t - u));
                        // var strVoucherId = paymentSeqVoucherIds[i].Substring(paymentSeqVoucherIds[i].IndexOf(':') + 1,t-1);
                        // voucherId = Convert.ToInt32(strVoucherId);
                    }
                }

                vHeader = null;

                vDetails = null;

                if (voucherId > 0)
                {
                    vHeader = xp.VoucherHeader.GetByVoucherId(voucherId);
                    if (vHeader != null)
                    {
                        if (vHeader.IsCancelled)
                        {
                            voucherId = 0;
                        }
                    }
                    else
                    {
                        prePaymentAmount = vHeader.TotalAmount;
                    }
                }


                var voucherDefs = new cVoucher() { HostBranchId = hostBranch.BranchId, CostCenterId = costCenterId, TransactionDate = disbursementDate, TotalAmount = Convert.ToDouble(paymentAmount) };

                voucherDefs.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
                voucherDefs.TransactionDate = disbursementDate;
                voucherDefs.Particulars = particulars;

                if (PODocInfo != null)
                    voucherDefs.Tag = purchaseOrderStockIds;

                vDetails = null;
                if (voucherId > 0)
                {
                    voucherDefs.VoucherId = voucherId;
                    vDetails = xp.VoucherDetail.GetByVoucherId(voucherId);
                }
                else
                {
                    voucherDefs.VoucherId = 0;
                }

                var voucherDetails = new List<cVoucherDetail>();

                cVoucherDetail voucherDetailDebit = new cVoucherDetail();
                cVoucherDetail voucherDetailCredit = new cVoucherDetail();

                voucherDetailDebit.AccountId = (int)accountSetup.AdvancesToSupplierId;

                voucherDetailDebit.Debit = paymentAmount;
                voucherDetailDebit.Credit = 0;
                //voucherDetailDebit.TransactionDate = disbursementDate;
                voucherDetailDebit.ProviderId = providerId;
                voucherDetailDebit.CostCenterId = costCenterId;

                voucherDetailCredit.AccountId = (int)accountSetup.CashOnBankId;

                var bank = Bank.GetBankByAccountId(voucherDetailCredit.AccountId);
                if (bank == null)
                { }
                else
                {
                    if (bank.AccountType == "CHECKING")
                    {
                        voucherDefs.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;

                    }
                    else
                    {
                        voucherDefs.DocCode = Enterprise.Controls.DocumentTypeCodes.FundTransferDocumentCode;
                    }
                }
                voucherDetailCredit.Debit = 0;
                voucherDetailCredit.Credit = paymentAmount;
                //voucherDetailCredit.TransactionDate = item.TransactionDate;
                //voucherDetailCredit.ProviderId = item.ProviderId;
                voucherDetailCredit.CostCenterId = costCenterId;

                if (vDetails != null)
                {
                    foreach (xp.VoucherDetail vDetail in vDetails)
                    {
                        if (vDetail.Debit > 0)
                            if (vDetail.AccountId == (int)voucherDetailDebit.AccountId)
                            {
                                voucherDetailDebit.VoucherDetailId = vDetail.VoucherDetailId;
                                voucherDetailDebit.Debit = paymentAmount;
                                voucherDetailDebit.ProviderId = providerId;
                                voucherDetailDebit.Credit = 0;
                            }

                        if (vDetail.Credit > 0)
                            if (vDetail.AccountId == (int)voucherDetailCredit.AccountId)
                            {
                                voucherDetailCredit.VoucherDetailId = vDetail.VoucherDetailId;
                                voucherDetailCredit.Debit = 0;
                                voucherDetailCredit.Credit = paymentAmount;
                            }
                    }
                }

                voucherDetails.Add(voucherDetailDebit);

                voucherDetails.Add(voucherDetailCredit);

                voucherDefs.Detail = voucherDetails;
                prepaymentVoucherList.Add(voucherDefs);
            }

            return prepaymentVoucherList;
        }

        public void SetPrepaymentBranch(EnterpriseDataset dataset, int branchId)
        {
            foreach (DataRow row in dataset.StockTransactionDetail.Rows)
            {
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;
                if (Convert.IsDBNull(row["IsPrepayment"]))
                    row["IsPrepayment"] = false;
                //   if (Convert.IsDBNull(row["VoucherId"]))
                //      row["VoucherId"] = 0;
                if (Convert.IsDBNull(row["PurchaseRequestBranchId"]))
                {
                    row["PurchaseRequestBranchId"] = 0;
                }
            }

            var query = from POItem in dataset.StockTransactionDetail.AsEnumerable()
                        where POItem.Field<Boolean>("IsSelected") && POItem.Field<int>("PurchaseRequestBranchId") == 0
                        select POItem;

            foreach (var item in query)
            {
                item.PurchaseRequestBranchId = branchId;
                item.IsPrePayment = true;
            }


           
        }

        public void ImportPODetailsforStock(Int32 purchaseOrderID, XPDataView poItems, Session session)
        {
            decimal totalAmount = 0;
            foreach (DataViewRecord drStock in poItems)
            {
                if (!Convert.IsDBNull(drStock["StockId"]))
                {
                    purchaseOrderDetailForStock = new xp.PurchaseOrderDetailForStock(session);
                    purchaseOrderDetailForStock.QuantityServed = 0;
                    //if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                    //    purchaseOrderDetailForStock = purchaseOrderDetailForStock.Load(Convert.ToInt32(drStock["PurchaseOrderStockId"]));

                    //if (!Convert.IsDBNull(drStock["IsSelected"]))
                    //{
                    //if (Convert.ToBoolean(drStock["IsSelected"]))
                    //{
                    //if (Convert.IsDBNull(drStock["StockId"]))
                    //{
                    //    //Get stock definition details 
                    //    xp.Stock stock = new xp.Stock();
                    //    Int32 nBrandId = 0;
                    //    string strSpecs = "";
                    //    if (!Convert.IsDBNull(drStock["Specs"]))
                    //        strSpecs = drStock["Specs"].ToString();
                    //    if (!Convert.IsDBNull(drStock["BrandId"]))
                    //        nBrandId = Convert.ToInt32(drStock["BrandId"]);
                    //    Int32 newStockId;
                    //    if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                    //        newStockId = AddIfNotExist(nBrandId, drStock["UnitOfMeasure"].ToString(), strSpecs, Convert.ToInt32(drStock["StockGenericDescriptionId"]));
                    //    else
                    //        newStockId = AddIfNotExist(nBrandId, drStock["UnitOfMeasure"].ToString(), strSpecs, Convert.ToString(drStock["Description"]));

                    //    if (newStockId != 0)
                    //        drStock["StockId"] = newStockId;
                    //    stock = null;
                    //}
                    purchaseOrderDetailForStock.PurchaseOrderId = purchaseOrderID;
                    //if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                    //    purchaseOrderDetailForStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                    //if (!Convert.IsDBNull(drStock["StockQuotationId"]))
                    //    purchaseOrderDetailForStock.StockQuotationId = Convert.ToInt32(drStock["StockQuotationId"]);
                    //if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                    //    purchaseOrderDetailForStock.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                    if (!Convert.IsDBNull(drStock["StockId"]))
                        purchaseOrderDetailForStock.StockId = Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["UoM"]))
                        purchaseOrderDetailForStock.UnitOfMeasure = Convert.ToString(drStock["UoM"]);
                    //if (!Convert.IsDBNull(drStock["BrandId"]))
                    //    purchaseOrderDetailForStock.StockBrandId = Convert.ToInt32(drStock["BrandId"]);
                    if (!Convert.IsDBNull(drStock["PackageId"]))
                        purchaseOrderDetailForStock.PackageId = Convert.ToInt32(drStock["PackageId"]);
                    if (!Convert.IsDBNull(drStock["UnitCost"]))
                        purchaseOrderDetailForStock.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    //   if (!Convert.IsDBNull(drStock["UnitcostTax"]))
                    if (Convert.ToDecimal(drStock["TotalTax"]) > 0)
                    {
                        purchaseOrderDetailForStock.UnitCostIsTaxIncluded = false;
                        var unitCostTax = Math.Round(Convert.ToDecimal(drStock["UnitCost"]) * (Globals.VAT_InputRate), 2);
                        purchaseOrderDetailForStock.UnitCostTax = unitCostTax; // Convert.ToDecimal(drStock["UnitCostTax"]);
                        purchaseOrderDetailForStock.UnitCostTaxExcluded = Math.Round(Convert.ToDecimal(drStock["UnitCost"]), 2);
                        purchaseOrderDetailForStock.UnitCostTaxIncluded = Math.Round(Convert.ToDecimal(drStock["UnitCost"]) + unitCostTax, 2);
                    }
                    else
                    {
                        purchaseOrderDetailForStock.UnitCostTax = 0; // Convert.ToDecimal(drStock["UnitCostTax"]);
                        purchaseOrderDetailForStock.UnitCostTaxExcluded = Math.Round(Convert.ToDecimal(drStock["UnitCost"]), 2);
                        purchaseOrderDetailForStock.UnitCostTaxIncluded = Math.Round(Convert.ToDecimal(drStock["UnitCost"]), 2);
                    }

                    if (!Convert.IsDBNull(drStock["Quantity"]))
                        purchaseOrderDetailForStock.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    if (!Convert.IsDBNull(drStock["TotalCost"]))
                        purchaseOrderDetailForStock.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    //if (!Convert.IsDBNull(drStock["PackedQty"]))
                    //    purchaseOrderDetailForStock.PackedQty = Convert.ToInt32(drStock["PackedQty"]);
                    //if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                    //    purchaseOrderDetailForStock.PackedUnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                    //if (!Convert.IsDBNull(drStock["PackedUnitCostTax"]))
                    //    purchaseOrderDetailForStock.PackedUnitCostTax = Convert.ToDecimal(drStock["PackedUnitCostTax"]);
                    //if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                    //    purchaseOrderDetailForStock.PackedTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);
                    //if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                    purchaseOrderDetailForStock.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                    purchaseOrderDetailForStock.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCost"]);
                    //    if (!Convert.IsDBNull(drStock["TotalCostTaxExcluded"]))
                    //        purchaseOrderDetailForStock.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                    if (!Convert.IsDBNull(drStock["TotalTax"]))
                        purchaseOrderDetailForStock.VATAmount = Convert.ToDecimal(drStock["TotalTax"]);

                    if (!Convert.IsDBNull(drStock["StatusId"]))
                        purchaseOrderDetailForStock.StatusId = Convert.ToInt32(drStock["StatusId"]);

                    purchaseOrderDetailForStock.Save();
                    totalAmount += Convert.ToDecimal(purchaseOrderDetailForStock.TotalCostTaxIncluded);
                    //}
                    //else
                    //    if (purchaseOrderDetailForStock.PurchaseOrderStockId > 0)
                    //{
                    //    purchaseOrderDetailForStock.Delete();
                    //    purchaseOrderDetailForStock.Session.PurgeDeletedObjects();
                    //}
                    //}
                    //else
                    //    if (purchaseOrderDetailForStock.PurchaseOrderStockId > 0)
                    //{
                    //    purchaseOrderDetailForStock.Delete();
                    //    purchaseOrderDetailForStock.Session.PurgeDeletedObjects();
                    //}
                }
            }

            this.TotalAmount = totalAmount;
        }


        private void repositoryItemLookUpEdit2_EditValueChanged(object sender, EventArgs e)
        {
            List<xp.Package> packList = new List<xp.Package>();
            LookUpEdit lokup = sender as LookUpEdit;
            foreach (xp.Package item in this.PackageList)
            {
                if (item.StockPackageType == lokup.Text)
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

                Globals.ComputeCost(ref drTrans);
                //gridView1.PostEditor();
                //gridView1.UpdateCurrentRow();
            }

        }

        private void repositoryItemCalcEditUnitCost_ValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (calc.EditValue != null)
                {
                    drTrans["UnitCost"] = calc.EditValue;
                    var ucost = drTrans["UnitCost"];


                    if (!Convert.IsDBNull(drTrans["Quantity"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["Quantity"]) * Convert.ToDecimal(calc.Value);
                    }
                    if (!Convert.IsDBNull(drTrans["PackedQty"]))
                    {
                        if (Convert.ToInt32(drTrans["PackedQty"]) > 0)
                        {
                            if (Convert.ToString(drTrans["UnitOfMeasure"]).Trim() == Convert.ToString(drTrans["StockPackageType"]).Trim())
                            {
                                if (!Convert.IsDBNull(drTrans["PackageId"]))
                                {
                                    // package = new xp.Package();
                                    package = xp.Package.GetByPackageId(Convert.ToInt32(drTrans["PackageId"]));
                                    if (package.NumberOfContents == 1)
                                    {
                                        drTrans["PackedUnitCost"] = Convert.ToDecimal(drTrans["UnitCost"]);
                                        drTrans["PackedTotalCost"] = Math.Round(Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(drTrans["PackedQty"]), 2);
                                    }
                                }
                            }
                        }
                        // drTrans["Quantity"] = Convert.ToDecimal(package.NumberOfContents) * Convert.ToDecimal(drTrans["PackedQty"]);
                        // if (package != null)
                        //    if (!Convert.IsDBNull(drTrans["PackedUnitCost"]))
                        //    {
                        //        drTrans["PackedUnitCost"] = Convert.ToDecimal(drTrans["UnitCost"]) / package.NumberOfContents;
                        //        drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(drTrans["PackedQty"]);
                        //    }


                        //if (!Convert.IsDBNull(drTrans["UnitCost"]))
                        //{
                        //    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                        //}
                    }

                    Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
                    //gridView1.PostEditor();
                    //gridView1.UpdateCurrentRow();
                }
            }
        }

        private void xctlStockTransactionDetail_Load(object sender, EventArgs e)
        {
            this.measurementUnitTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.packageTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.packageTypeTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.brandTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            LoadRef();
        }


        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.measurementUnitTableAdapter.Fill(this.enterpriseDataset.MeasurementUnit);
                //this.stockGenericDescriptionViewTableAdapter.Fill(this.enterpriseDataset.StockGenericDescriptionView);
                //this.stockViewByDescriptionTableAdapter.Fill(this.enterpriseDataset.StockViewByDescription);
                this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
                this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
                this.brandTableAdapter.Fill(this.enterpriseDataset.Brand);
                SelectedData result = Session.ExecuteQuery("Select Description,StockId,PartNumber from Stock");
                this.xpDataViewStock.LoadData(result);
                //string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewGenericDescription) + " FROM StockGenericDescriptionView ";

                SelectedData result2 = Session.ExecuteQuery("Select Distinct StockGenericDescription,StockGenericDescriptionView.StockGenericDescriptionId, StockGenericDescriptionView.Description from StockGenericDescriptionView INNER JOIN Stock ON StockGenericDescriptionView.StockGenericDescriptionId = Stock.StockGenericDescriptionId ORDER BY StockGenericDescriptionView.StockGenericDescription");
                //SelectedData result2 = Session.ExecuteQuery(strSQL);
                this.xpDataViewGenericDescription.LoadData(result2);
                this.stockViewTableAdapter.Fill(this.enterpriseDataset.StockView);
                this.repositoryItemMcSearchLookUpEditPRBranch.DataSource = Globals.BranchLookUp;

                this.AddKeyColumn();
                this.SourceXPOobjectName = "PurchaseOrderDetailForStock";


                foreach (SelectStatementResultRow row in result2.ResultSet[0].Rows)
                {
                    DataRow stRow = this.enterpriseDataset.StockView.NewStockViewRow();
                    stRow["Description"] = row.Values[0];
                    stRow["StockGenericDescriptionId"] = row.Values[1];
                    this.enterpriseDataset.StockView.Rows.Add(stRow);
                    stRow = null;
                }
                this.enterpriseDataset.StockView.AcceptChanges();

                LoadCostCenter();
            }



        }
        public void GetPRStockDetails(Int32 purchaseRequestId)
        {
            if (this.colDescription.ColumnEdit != null)
                this.colDescription.ColumnEdit.ReadOnly = true;


            this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            int num = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                    {
                        num++;
                        drStock["OrderNumber"] = num;

                    }
                    else
                    {
                        drStock.Delete();
                    }
                else
                    drStock.Delete();

            }

            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();


            foreach (DataRow dr in this.enterpriseDataset.PRStockDetailsByGenericDescriptionView)

            {
                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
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

                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                    {
                        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);

                        if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
                            drs["Description"] = Convert.ToString(dr["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
                        else
                            drs["Description"] = Convert.ToString(dr["StockGenericDescription"]);
                    }
                }
                drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);

                drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];

                drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
                if (!Convert.IsDBNull(dr["UnitCostTax"]))
                    drs["UnitCostTax"] = Convert.ToDecimal(dr["UnitCostTax"]);
                //  if (!Convert.IsDBNull(dr["UnitCostTaxIncluded"]))
                //    drs["UnitCostTaxIncluded"] = Convert.ToDecimal(dr["UnitCostTaxIncluded"]);
                if (!Convert.IsDBNull(dr["TotalCost"]))
                    drs["TotalCost"] = Convert.ToDecimal(drs["TotalCost"]);
                if (!Convert.IsDBNull(drs["PackedQty"]))
                    dr["PackedQty"] = Convert.ToInt32(drs["PackedQty"]);
                if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                    drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                if (!Convert.IsDBNull(dr["PackedUnitCostTax"]))
                    drs["PackedUnitCostTax"] = Convert.ToDecimal(dr["PackedUnitCostTax"]);

                drs["TotalCost"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]);
                if (!Convert.IsDBNull(dr["PackedQty"]))
                {
                    drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
                }
                if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                {
                    drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                    drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                }

                if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))
                    drs["TotalCostTaxIncluded"] = Convert.ToDecimal(dr["TotalCostTaxIncluded"]);
                if (!Convert.IsDBNull(dr["TotalCostTaxExcluded"]))
                    drs["TotalCostTaxExcluded"] = Convert.ToDecimal(dr["TotalCostTaxExcluded"]);
                if (!Convert.IsDBNull(dr["VATAmount"]))
                    drs["VAT_InputAmount"] = Convert.ToDecimal(dr["VATAmount"]);


                drs["UnitPrice"] = Convert.ToDecimal(dr["UnitPrice"]);        
        
                drs["TotalPrice"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitPrice"]);



                if (!Convert.IsDBNull(dr["DeliveryPlace"]))
                    drs["DeliveryPlace"] = Convert.ToString(dr["DeliveryPlace"]);


                if (!Convert.IsDBNull(dr["HostBranchId"]))
                    drs["PurchaseRequestBranchId"] = Convert.ToInt32(dr["HostBranchId"]);

          
                    drs["OrderNumber"] = num;
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            }


            StockCount = this.stockTransactionDetailBindingSource.Count;


        }
        public void GetPRStockDetailsViaXPDataView(Int32 purchaseRequestId, bool ExcludeWithPO=true)
        {
            if (this.colDescription.ColumnEdit != null)
                this.colDescription.ColumnEdit.ReadOnly = true;

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPRDetailsView) + " FROM PRStockDetailsView ";

            strSQL += " WHERE PurchaseRequestId=" + purchaseRequestId + (ExcludeWithPO? " AND PurchaseOrderId Is Null":"" );

            this.xpDataViewPRDetailsView.LoadData(new Session().ExecuteQuery(strSQL));


            // this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            //  this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //  this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            int num = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                    {
                        num++;
                        drStock["OrderNumber"] = num;

                    }
                    else
                    {
                        drStock.Delete();
                    }
                else
                    drStock.Delete();

            }

            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

            foreach (DataViewRecord dr in this.xpDataViewPRDetailsView)
            {
                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
                xp.Stock stock = null;
                if (!Convert.IsDBNull(dr["StockId"]))
                {

                    int genStockId = 0;
                    drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                    stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    if (stock != null)
                    {
                        drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                        drs["Description"] = Convert.ToString(stock.Description);
                        drs["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                    }

                    if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                        genStockId = Convert.ToInt32(dr["StockGenericDescriptionId"]);

                    if (genStockId == 0)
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
                    {
                        if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                        {
                            if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                            {
                                drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                                drs["StockId"] = DBNull.Value;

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
                    }
                }
                else
                {
                    if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                    {
                        if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                        {
                            drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                            drs["StockId"] = DBNull.Value;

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
                }
                
                drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);

                drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];

                //get Sold Price
                drs["UnitPrice"] = Convert.ToDecimal(dr["UnitPrice"]);
                if (!Convert.IsDBNull(dr["UnitPriceIsTaxIncluded"]))
                    drs["UnitPriceIsTaxIncluded"] = Convert.ToBoolean(dr["UnitPriceIsTaxIncluded"]);
                   if (!Convert.IsDBNull(dr["TotalPrice"]))
                    drs["TotalPrice"] = Convert.ToDecimal(dr["TotalPrice"]);

                drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
                if (!Convert.IsDBNull(dr["UnitCostTax"]))
                    drs["UnitCostTax"] = Convert.ToDecimal(dr["UnitCostTax"]);
                //  if (!Convert.IsDBNull(dr["UnitCostTaxIncluded"]))
                //    drs["UnitCostTaxIncluded"] = Convert.ToDecimal(dr["UnitCostTaxIncluded"]);
                if (!Convert.IsDBNull(dr["TotalCost"]))
                    drs["TotalCost"] = Convert.ToDecimal(dr["TotalCost"]);
                //if (!Convert.IsDBNull(dr["PackedQty"]))
                //    drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
                //if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                //    drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                //if (!Convert.IsDBNull(dr["PackedUnitCostTax"]))
                //    drs["PackedUnitCostTax"] = Convert.ToDecimal(dr["PackedUnitCostTax"]);

                // drs["TotalCost"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]);
                //if (!Convert.IsDBNull(dr["PackedQty"]))
                //{
                //    drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
                //}
                //if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                //{
                //    drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                //    drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                //}

                //if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))
                //    drs["TotalCostTaxIncluded"] = Convert.ToDecimal(dr["TotalCostTaxIncluded"]);
                //if (!Convert.IsDBNull(dr["TotalCostTaxExcluded"]))
                //    drs["TotalCostTaxExcluded"] = Convert.ToDecimal(dr["TotalCostTaxExcluded"]);
                //if (!Convert.IsDBNull(dr["VATAmount"]))
                //    drs["VAT_InputAmount"] = Convert.ToDecimal(dr["VATAmount"]);

                if (!Convert.IsDBNull(dr["DeliveryPlace"]))
                {
                    string dp = Convert.ToString(dr["DeliveryPlace"]);
                    if (dp != string.Empty)
                        drs["DeliveryPlace"] = Convert.ToString(dr["DeliveryPlace"]);
                    else
                        drs["DeliveryPlace"] = Convert.ToString(dr["BranchCode"]);
                }
                //  if (!Convert.IsDBNull(dr["Remarks"]))
                //    drs["Remarks"] = Convert.ToString(dr["Remarks"]);

                if (!Convert.IsDBNull(dr["HostBranchId"]))
                    drs["PurchaseRequestBranchId"] = Convert.ToInt32(dr["HostBranchId"]);

                if (!Convert.IsDBNull(dr["CostCenterId"]))
                    drs["CostCenterId"] = Convert.ToInt32(dr["CostCenterId"]);

                drs["OrderNumber"] = num;
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            }

            StockCount = this.stockTransactionDetailBindingSource.Count;

            this.enterpriseDataset.StockTransactionDetail.ToList().ForEach(row => row.ComputeItemCost());
        }
        public void GetPQStockDetails(Int32 priceQuotationId)
        {
            int num = 0;
            this.colDescription.ColumnEdit = null;
            this.stockQuotationDetailedByPQViewTableAdapter.FillByPriceQuotationId(this.enterpriseDataset.StockQuotationDetailedByPQView, priceQuotationId);
            // this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //int num = 0;StockQuotationDetailedByPQView
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                    {
                        num++;
                        drStock["OrderNumber"] = num;

                    }
                    else
                    {
                        drStock.Delete();
                    }
                else
                    drStock.Delete();

            }

            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

            foreach (DataRow dr in this.enterpriseDataset.StockQuotationDetailedByPQView.Rows)
            {

                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
                drs["StockQuotationId"] = Convert.ToInt32(dr["StockQuotationId"]);
                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                    drs["Description"] = dr["StockGenericDescription"];
                }
                if (!Convert.IsDBNull(dr["StockBrandId"]))
                    drs["BrandId"] = Convert.ToInt32(dr["StockBrandId"]);
                drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);
                if (!Convert.IsDBNull(dr["StockId"]))
                    if (Convert.ToInt32(dr["StockId"]) > 0)
                    {

                        drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                        drs["Description"] = dr["Description"];
                    }
                drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                //drs["UnitOfMeasure"] = dr["UnitOfMeasure"];
                // drs["OrderNumber"] = this.enterpriseDataset.StockTransactionDetail.Rows.Count + 1;
                drs["PackageId"] = Convert.ToInt32(dr["PackageId"]);
                if (Convert.ToInt32(dr["PackageId"]) > 0)
                {
                    package = new xp.Package();
                    package = package.Load(Convert.ToInt32(dr["PackageId"]));
                    drs["StockPackageType"] = package.StockPackageType;

                }
                drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
                drs["TotalCost"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]);
                if (!Convert.IsDBNull(dr["PackedQty"]))
                {
                    drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
                }
                if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                {
                    drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                    drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                }
                drs["OrderNumber"] = num;

                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);

            }




        }

        public void GetPOStockDetails(Int32 purchaseOrderId)
        {
            int num = 0;
            this.colDescription.ColumnEdit = null;
            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //int num = 0;StockQuotationDetailedByPQView
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            this.xpDataViewPrepaymentVoucher.WhereClause = $" VoucherId IN (Select PrepaymentVoucherId from PurchaseOrderDetailForStock where PurchaseOrderId={purchaseOrderId}) OR ";
            this.xpDataViewPrepaymentVoucher.WhereClause += $"DocumentId IN (SELECT value FROM STRING_SPLIT((SELECT Top (1) PrepaymentDocumentIds FROM PurchaseOrderDetailForStock WHERE (NOT (PrepaymentDocumentIds IS NULL)) AND (PurchaseOrderId ={purchaseOrderId}) ),','))";
             this.xpDataViewPrepaymentVoucher.LoadData();

            // ShowColumns();
            //    if (!Convert.IsDBNull(drStock["IsSelected"]))
            //        if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
            //        {
            //            num++;
            //            drStock["OrderNumber"] = num;

            //        }
            //        else
            //        {
            //            drStock.Delete();
            //        }
            //    else
            //        drStock.Delete();

            //}

            //this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            this.AddKeyColumn();
            this.SourceXPOobjectName = "PurchaseOrderDetailForStock";

            foreach (DataRow dr in this.enterpriseDataset.PurchaseOrderDetailforStockView.Rows)
            {

                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();

                if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
                {
                    drs["Primary_Key"] = dr["PurchaseOrderStockId"];
                    drs["PurchaseOrderStockId"] = dr["PurchaseOrderStockId"];
                }

                xp.Stock stock = null; 
                if (!Convert.IsDBNull(dr["StockId"]))
                {
                    stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    // = GetStockViewId(stock.StockId);
                }

                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]) && stock == null)
                {
                    drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                    if (!Convert.IsDBNull(dr["StockGenericDescription"]))
                        drs["Description"] = dr["StockGenericDescription"];
                }
                else
                    drs["Description"] = stock.Description;


                if (stock != null || !Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
                        drs["PurchaseOrderStockId"] = Convert.ToInt32(dr["PurchaseOrderStockId"]);

                    if (!Convert.IsDBNull(dr["PurchaseRequestBranchId"]))
                        drs["PurchaseRequestBranchId"] = Convert.ToInt32(dr["PurchaseRequestBranchId"]);

                    //if (!Convert.IsDBNull(dr["PurchaseRequestId"]))
                    //    drs["PurchaseRequestId"] = Convert.ToInt32(dr["PurchaseRequestId"]);

                    if (!Convert.IsDBNull(dr["PurchaseRequestDetailId"]))
                    {
                         drs["PurchaseRequestDetailId"] = Convert.ToInt32(dr["PurchaseRequestDetailId"]);
                      PurchaseRequestDetail purchaseRequestDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(dr["PurchaseRequestDetailId"]));
                        if (purchaseRequestDetail != null)
                        {
                            if (purchaseRequestDetail.UnitPrice != null)
                                drs["UnitPrice"] = purchaseRequestDetail.UnitPrice;
                         
                            drs["UnitPriceIsTaxIncluded"] = purchaseRequestDetail.UnitPriceIsTaxIncluded;
                            
                            if (purchaseRequestDetail.TotalPrice != null)
                                drs["TotalPrice"] = purchaseRequestDetail.TotalPrice;
                        }

                    }

                    if (!Convert.IsDBNull(dr["IsPurchaseRequestBranchPaid"]))
                        drs["IsPurchaseRequestBranchPaid"] = Convert.ToBoolean(dr["IsPurchaseRequestBranchPaid"]);
                    if (!Convert.IsDBNull(dr["PrepaymentVoucherId"]))
                        if (Convert.ToInt32(dr["PrepaymentVoucherId"]) > 0)
                        {
                            drs["VoucherId"] = Convert.ToInt32(dr["PrepaymentVoucherId"]);
                            drs["IsPrePayment"] = true;
                        }

                    if (!Convert.IsDBNull(dr["PrepaymentDocumentIds"]))
                        if (Convert.ToString(dr["PrepaymentDocumentIds"])!= "")
                        {
                            drs["PrepaymentDocumentIds"] = dr["PrepaymentDocumentIds"];
                            drs["IsPrePayment"] = true;
                        }


                    if (!Convert.IsDBNull(dr["PartNumber"]))
                        drs["PartNumber"] = Convert.ToString(dr["PartNumber"]);

                    if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]) && stock == null)
                    {
                        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                        if (!Convert.IsDBNull(dr["StockGenericDescription"]))
                            drs["Description"] = dr["StockGenericDescription"];
                    }
                    else
                        drs["Description"] = stock.Description;

                    //if (!Convert.IsDBNull(dr["BrandId"]))
                    //    drs["BrandId"] = Convert.ToInt32(dr["BrandId"]);
                    if (!Convert.IsDBNull(dr["UnitOfMeasure"]))
                        drs["UnitOfMeasure"] = stock.UnitOfMeasure;
                    if (stock.StockBrandId != null)
                    {
                        drs["BrandId"] = stock.StockBrandId;
                    }
                    if (!Convert.IsDBNull(dr["StockId"]))
                        if (Convert.ToInt32(dr["StockId"]) > 0)
                        {
                            drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                            if (!Convert.IsDBNull(dr["Description"]))
                                drs["Description"] = dr["Description"];
                        }

                    if (!Convert.IsDBNull(dr["IsTaxIncluded"]))
                        drs["IsTaxIncluded"] = Convert.ToBoolean(dr["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(dr["UnitCostIsTaxIncluded"]))
                        drs["UnitCostIsTaxIncluded"] = Convert.ToBoolean(dr["UnitCostIsTaxIncluded"]);
                    if (!Convert.IsDBNull(dr["Quantity"]))
                        drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                    //drs["UnitOfMeasure"] = dr["UnitOfMeasure"];
                    // drs["OrderNumber"] = this.enterpriseDataset.StockTransactionDetail.Rows.Count + 1;
                    if (!Convert.IsDBNull(dr["PackageId"]))
                    {
                        drs["PackageId"] = Convert.ToInt32(dr["PackageId"]);
                        if (Convert.ToInt32(dr["PackageId"]) > 0)
                        {
                            package = new xp.Package();
                            package = package.Load(Convert.ToInt32(dr["PackageId"]));
                            if (package != null)
                                drs["StockPackageType"] = package.StockPackageType;

                        }
                    }

                    if (!Convert.IsDBNull(dr["UnitCostIsTaxIncluded"]))
                        drs["UnitCostIsTaxIncluded"] = Convert.ToBoolean(dr["UnitCostIsTaxIncluded"]);
                    if (!Convert.IsDBNull(dr["RetailPrice"]))
                        drs["RetailPrice"] = Convert.ToDecimal(dr["RetailPrice"]);
                    if (!Convert.IsDBNull(dr["UnitPriceDiscount"]))
                        drs["UnitPriceDiscount"] = Convert.ToDecimal(dr["UnitPriceDiscount"]);

                    if (!Convert.IsDBNull(dr["UnitCost"]))
                        drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);

                    if (!Convert.IsDBNull(dr["UnitCostTax"]))
                    {
                        drs["UnitCostTax"] = Convert.ToDecimal(dr["UnitCostTax"]);
                        if (Convert.ToDecimal(dr["UnitCostTax"]) > 0)
                            drs["UnitCostIsTaxIncluded"] = true;
                        else
                            drs["UnitCostIsTaxIncluded"] = false;
                    }
                    if (!Convert.IsDBNull(dr["UnitCostTaxIncluded"]))
                        drs["UnitCostTaxIncluded"] = Convert.ToDecimal(dr["UnitCostTaxIncluded"]);
                    if (!Convert.IsDBNull(dr["TotalCost"]))
                        drs["TotalCost"] = Convert.ToDecimal(drs["TotalCost"]);
                    if (!Convert.IsDBNull(drs["PackedQty"]))
                        dr["PackedQty"] = Convert.ToInt32(drs["PackedQty"]);
                    if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                        drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                    if (!Convert.IsDBNull(dr["PackedUnitCostTax"]))
                        drs["PackedUnitCostTax"] = Convert.ToDecimal(dr["PackedUnitCostTax"]);

                    drs["TotalCost"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]);
                    if (!Convert.IsDBNull(dr["PackedQty"]))
                    {
                        drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
                    }
                    if (!Convert.IsDBNull(dr["PackedUnitCost"]))
                    {
                        drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                        if (!Convert.IsDBNull(dr["PackedTotalCost"]))
                            drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                    }

                    if (!Convert.IsDBNull(dr["TotalCostTaxIncluded"]))
                    {
                        drs["TotalCostTaxIncluded"] = Convert.ToDecimal(dr["TotalCostTaxIncluded"]);
                        if (!Convert.IsDBNull(dr["PackedQty"]))
                            if (Convert.ToDecimal(dr["PackedQty"]) > 0)
                            {
                                var value = Convert.ToDecimal(dr["TotalCostTaxIncluded"]);
                                drs["PackedTotalCostTaxIncluded"] = Convert.ToDecimal(dr["TotalCostTaxIncluded"]);
                            }
                    }
                    if (!Convert.IsDBNull(dr["TotalCostTaxExcluded"]))
                        drs["TotalCostTaxExcluded"] = Convert.ToDecimal(dr["TotalCostTaxExcluded"]);

                    //if (!Convert.IsDBNull(dr["VATAmount"]))
                    //{
                    //    drs["VAT_InputAmount"] = Convert.ToDecimal(dr["VATAmount"]);
                    //    //if (!Convert.IsDBNull(dr["DeliveryPlace"]))
                    //    //    drs["DeliveryPlace"] =Convert.ToString(dr["DeliveryPlace"]);
                    //    //if (!Convert.IsDBNull(dr["Remarks"]))
                    //    //    drs["Remarks"] =Convert.ToString(dr["Remarks"]);
                    //    if (Convert.ToDecimal(dr["VATAmount"]) > 0)
                    //        drs["IsTaxIncluded"] = true;
                    //    else
                    //        drs["IsTaxIncluded"] = false;
                    //}
                    //else
                    //{
                    //    drs["IsTaxIncluded"] = false;
                    //    drs["VAT_InputAmount"] = 0;
                    //}

                    if (!Convert.IsDBNull(dr["Remarks"]))
                        drs["Remarks"] = Convert.ToString(dr["Remarks"]);

                    if (!Convert.IsDBNull(dr["DeliveryPlace"]))
                        drs["DeliveryPlace"] = Convert.ToString(dr["DeliveryPlace"]);


                    if (!Convert.IsDBNull(dr["CostCenterId"]))
                        drs["CostCenterId"] = Convert.ToInt32(dr["CostCenterId"]);


                    drs["OrderNumber"] = num;

                    drs["IsSelected"] = true;


                    Globals.ComputeCost(ref drs);

                    this.HasPOItems = true;
                }
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);

            }

            StockCount = this.stockTransactionDetailBindingSource.Count;

        }

        public void AddPoItem(int stockId)
        {
            xp.Stock stock = xp.Stock.GetByStockId(Convert.ToInt32(stockId));
            DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
            drs["IsTaxIncluded"] = true;
            drs["UnitCostIsTaxIncluded"] = false;
            //xp.Stock stock = new xp.Stock();

            //    // = GetStockViewId(stock.StockId);

            //if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
            //   drs["PurchaseOrderStockId"] = Convert.ToInt32(stock.StockId);
            //if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]) && stock == null)
            //{
            //    drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
            //    drs["Description"] = dr["StockGenericDescription"];
            //}
            //else
            drs["Description"] = stock.Description;

            //if (!Convert.IsDBNull(dr["BrandId"]))
            //    drs["BrandId"] = Convert.ToInt32(dr["BrandId"]);
            //   if (!Convert.IsDBNull(dr["UnitOfMeasure"]))
            drs["UnitOfMeasure"] = stock.UnitOfMeasure;
            if (stock.StockBrandId != null)
            {
                drs["BrandId"] = stock.StockBrandId;
            }
            //if (!Convert.IsDBNull(dr["StockId"]))
            //    if (Convert.ToInt32(dr["StockId"]) > 0)
            //    {
            drs["StockId"] = Convert.ToInt32(stock.StockId);
            //    drs["Description"] = dr["Description"];
            //}
            //if (!Convert.IsDBNull(dr["Quantity"]))
            //    drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
            //drs["UnitOfMeasure"] = dr["UnitOfMeasure"];
            // drs["OrderNumber"] = this.enterpriseDataset.StockTransactionDetail.Rows.Count + 1;
            if (stock.PackageId != null)
            {
                if (stock.PackageId > 0)
                {
                    drs["PackageId"] = Convert.ToInt32(stock.PackageId);

                    package = new xp.Package();
                    package = package.Load(Convert.ToInt32(stock.PackageId));
                    if (package != null)
                        drs["StockPackageType"] = package.StockPackageType;

                }
            }
            drs["OrderNumber"] = this.enterpriseDataset.StockTransactionDetail.Rows.Count + 1;
            drs["IsSelected"] = true;
            this.HasPOItems = true;
            this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);

        }

        public void ImportCSV()
        {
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

        private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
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
            else
            {
                if (this.enterpriseDataset.Package.Rows.Count > 0)
                {
                    if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() != drTrans["UnitOfMeasure"].ToString().Trim())
                    {
                        this.enterpriseDataset.Package.Rows[0].Delete();
                    }
                }
            }
        }

        private void repositoryItemSpinEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = sender as SpinEdit;
            DataRowView drTrans = this.gridView1.GetFocusedRow() as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["PackageId"]))
                {
                    package = new xp.Package();
                    package = package.Load(Convert.ToInt32(drTrans["PackageId"]));
                    drTrans["Quantity"] = Convert.ToInt32(package.NumberOfContents) * Convert.ToDecimal(spin.EditValue);
                    if (!Convert.IsDBNull(drTrans["PackedUnitCost"]))
                    {
                        drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(spin.EditValue);
                        drTrans["UnitCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) / package.NumberOfContents;
                    }
                }
                if (!Convert.IsDBNull(drTrans["UnitCost"]) && !Convert.IsDBNull(drTrans["Quantity"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                }

                Globals.ComputeCost(ref drTrans);

            }
        }

        private void repositoryItemCalcEditPackUcost_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.gridView1.GetFocusedRow() as DataRowView;
            if (drTrans != null && calc.EditValue!=null)
            {
                drTrans["PackedUnitCost"] = calc.EditValue;
                if (!Convert.IsDBNull(drTrans["PackedQty"]))
                {
                    drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedQty"]) * Convert.ToDecimal(calc.Value);
                    if (!Convert.IsDBNull(drTrans["PackageId"]))
                    {
                        package = new xp.Package();
                        package = package.Load(Convert.ToInt32(drTrans["PackageId"]));
                        drTrans["UnitCost"] = Convert.ToDecimal(calc.Value) / package.NumberOfContents;
                    }
                    if (!Convert.IsDBNull(drTrans["Quantity"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                    }
                }

                Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
                // gridView1.PostEditor();
                // gridView1.UpdateCurrentRow();
            }
        }

        private void repositoryItemLookUpEditPackage_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            if (lokup.EditValue != null)
            {
                DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                package = new xp.Package();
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

                    Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
                    gridView1.PostEditor();
                    gridView1.UpdateCurrentRow();
                }
            }
        }

        private void repositoryItemLookUpEditStockInventory_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            xp.Stock stock = new xp.Stock();
            stock = stock.Session.GetObjectByKey(stock.ClassInfo, Convert.ToInt32(lokup.EditValue)) as xp.Stock;
            if (stock.UnitOfMeasure != null)
                drTrans["UnitOfMeasure"] = stock.UnitOfMeasure;
            drTrans["StockId"] = stock.StockId;
            drTrans["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
            if (stock.StockBrandId != null)
                drTrans["BrandId"] = stock.StockBrandId;
            Enterprise.Types.GeneratedTypes.XPO.Package pack = new xp.Package();
            pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1);
            drTrans["PackageId"] = pack.PackageId;
            drTrans["Contents"] = pack.NumberOfContents;
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();
        }

        private void repositoryItemLookUpEditPQStock_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            DataRow dr = this.enterpriseDataset.StockQuotationDetailedByPQView.FindByStockQuotationId(Convert.ToInt32(lokup.EditValue)) as DataRow;
            DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;

            // DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
            drs["StockQuotationId"] = Convert.ToInt32(dr["StockQuotationId"]);
            if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
            {
                drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                drs["Description"] = dr["StockGenericDescription"];
            }
            if (!Convert.IsDBNull(dr["StockBrandId"]))
                drs["BrandId"] = Convert.ToInt32(dr["StockBrandId"]);
            drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);
            if (!Convert.IsDBNull(dr["StockId"]))
                if (Convert.ToInt32(dr["StockId"]) > 0)
                {

                    drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                    drs["Description"] = dr["Description"];
                }
            drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
            drs["UnitOfMeasure"] = dr["UnitOfMeasure"];
            drs["OrderNumber"] = this.enterpriseDataset.StockTransactionDetail.Rows.Count + 1;
            drs["PackageId"] = Convert.ToInt32(dr["PackageId"]);
            drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
            drs["TotalCost"] = Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]);
            if (!Convert.IsDBNull(dr["PackedQty"]))
            {
                drs["PackedQty"] = Convert.ToInt32(dr["PackedQty"]);
            }
            if (!Convert.IsDBNull(dr["PackedUnitCost"]))
            {
                drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
            }
            // this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);

        }

        public Int32 AddIfNotExist(Nullable<Int32> stockBrandId, String unitOfMeasure, string OtherSpecs, Int32 stockGenericDescriptionId)
        {
            XPCollection xpStock;
            xp.Stock ExistingStock;
            xp.StockGenericDescription stockGenericDescription;
            string UoM = "";
            string brandName = "";

            if (stockBrandId != 0)
                brandName = " AND StockBrandId=" + stockBrandId;
            if (unitOfMeasure != null)
                UoM = " AND UnitOfMeasure='" + unitOfMeasure + "'";
            if (brandName != "")
            {
                string criteria1 = "StockGenericDescriptionId=" + stockGenericDescriptionId.ToString() + brandName + UoM;


                xpStock = new XPCollection(new Session(), typeof(xp.Stock), CriteriaOperator.Parse(criteria1));
            }
            else
            {
                string criteria2 = "StockGenericDescriptionId=" + stockGenericDescriptionId.ToString() + brandName + UoM;
                xpStock = new XPCollection(new Session(), typeof(xp.Stock), CriteriaOperator.Parse(criteria2));
            }

            if (xpStock.Count == 0)
            {
                stockGenericDescription = new xp.StockGenericDescription();
                stockGenericDescription = stockGenericDescription.Session.GetObjectByKey(stockGenericDescription.ClassInfo, Convert.ToInt32(stockGenericDescriptionId)) as xp.StockGenericDescription;
                xp.Stock stock = new xp.Stock();
                xp.StockClass stockClass = new xp.StockClass();
                xp.StockCategory stockCategory;
                stock.StockGenericDescriptionId = stockGenericDescriptionId;
                stockClass = stockClass.Session.GetObjectByKey(stockClass.ClassInfo, stockGenericDescription.StockClassId) as xp.StockClass;
                stock.StockClassId = stockGenericDescription.StockClassId;
                if (stockGenericDescription.StockBrandId!=null)
                stock.StockBrandId = stockGenericDescription.StockBrandId;
                if (stockGenericDescription.StockModel!=null)
                stock.StockModel = stockGenericDescription.StockModel;
                stock.Specs = stockGenericDescription.Specs;
                if (OtherSpecs != "")
                    stock.Specs += " " + OtherSpecs;

                //stock.Description = stockClass.ClassName;
               if (unitOfMeasure != "")
                   stock.UnitOfMeasure = unitOfMeasure.ToString();
                if (stockGenericDescription.StockCategoryId != null)
                {
                    //    stockCategory = new xp.StockCategory();
                    //    stockCategory = stockCategory.Session.GetObjectByKey(stockCategory.ClassInfo, stockGenericDescription.StockCategoryId) as xp.StockCategory;
                    stock.StockCategoryId = stockGenericDescription.StockCategoryId;
                    //    stock.Description += ", " + stockCategory.CategoryName;
                }
                //if (stock.Specs != "")
               // if (stockGenericDescription.Description!=null)
                stock.Description += stockGenericDescription.Description; // " " + stock.Specs;
              //  else
              //  stock.Description = stockGenericDescription.

                if (stockBrandId != 0)
                {
                    stock.StockBrandId = stockBrandId;
                    xp.Brand brand = new xp.Brand();
                    brand = brand.Session.GetObjectByKey(brand.ClassInfo, stockBrandId) as xp.Brand;
                    stock.Description += ", " + brand.BrandName;
                }
                if (!string.IsNullOrEmpty(stockGenericDescription.StockModel))
                    stock.Description += " " + stockGenericDescription.StockModel;

                if (string.IsNullOrEmpty(stockGenericDescription.Specs))
                    stock.Description += " " + stockGenericDescription.Specs;


                Package package = new Package();
                package = package.GetByPackageTypeAndContents(unitOfMeasure.Trim(), Convert.ToDecimal(1));
                if (package != null)
                    stock.PackageId = package.PackageId;

                stock.IsActive = true;
                stock.Save();
                stock.Reload();
                if (stock.StockClassId != null && stock.StockBrandId != null)
                {
                    if (Convert.ToInt32(stock.StockClassId) > 0)
                        if (Convert.ToInt32(stock.StockBrandId) > 0)
                            StockClassBrand.AddIfNotExist((int)stock.StockClassId, (int)stock.StockBrandId);
                }

                stockClass = null;
                stockCategory = null;
                stockGenericDescription = null;
                xpStock = null;

                return stock.StockId;
            }

            if (xpStock.Count == 1)
            {
                ExistingStock = xpStock[0] as xp.Stock;
                return ExistingStock.StockId;
            }
            return 0;

        }


        public Int32 AddIfNotExist(Nullable<Int32> stockBrandId, String unitOfMeasure, string OtherSpecs, string stockDescription, string stockModel=null)
        {
            XPCollection xpStock;
            xp.Stock ExistingStock;
            //xp.StockGenericDescription stockGenericDescription;
            string UoM = "";
            string brandName = "";
            string stockmodel = "";

            if (stockBrandId != 0)
                brandName = " AND StockBrandId=" + stockBrandId;

            if (!string.IsNullOrEmpty(stockModel))
                stockModel = " AND stockModel=" + stockModel;

            if (unitOfMeasure != null)
                UoM = " AND UnitOfMeasure='" + unitOfMeasure + "'";
            if (brandName != "")
            {
                string criteria1 = "StockGenericDescriptionId IS NULL " + brandName + stockModel + UoM;


                xpStock = new XPCollection(new Session(), typeof(xp.Stock), CriteriaOperator.Parse(criteria1));
            }
            else
            {
                string criteria2 = "StockGenericDescriptionId IS NULL " + brandName + stockModel + UoM;
                xpStock = new XPCollection(new Session(), typeof(xp.Stock), CriteriaOperator.Parse(criteria2));
            }

            if (xpStock.Count == 0)
            {
                //  stockGenericDescription = new xp.StockGenericDescription();
                //  stockGenericDescription = stockGenericDescription.Session.GetObjectByKey(stockGenericDescription.ClassInfo, Convert.ToInt32(stockGenericDescriptionId)) as xp.StockGenericDescription;
                xp.Stock stock = new xp.Stock();
                xp.StockClass stockClass = new xp.StockClass();
                // xp.StockCategory stockCategory;
                // stock.StockGenericDescriptionId = stockGenericDescriptionId;
                //stockClass = stockClass.Session.GetObjectByKey(stockClass.ClassInfo, stockGenericDescription.StockClassId) as xp.StockClass;
                // stock.StockClassId = stockGenericDescription.StockClassId;
                stock.Specs = "";// stockGenericDescription.Specs;
                if (OtherSpecs != "")
                    stock.Specs += " " + OtherSpecs;

                stock.Description = stockDescription;
                if (unitOfMeasure != "")
                    stock.UnitOfMeasure = unitOfMeasure.ToString();
                //if (stockGenericDescription.StockCategoryId != null)
                //{
                //    stockCategory = new xp.StockCategory();
                //    stockCategory = stockCategory.Session.GetObjectByKey(stockCategory.ClassInfo, stockGenericDescription.StockCategoryId) as xp.StockCategory;
                //    stock.StockCategoryId = stockGenericDescription.StockCategoryId;
                //    stock.Description += ", " + stockCategory.CategoryName;
                //}
                    if (stockBrandId != 0)
                {
                    stock.StockBrandId = stockBrandId;
                    xp.Brand brand = new xp.Brand();
                    brand = brand.Session.GetObjectByKey(brand.ClassInfo, stockBrandId) as xp.Brand;
                    stock.Description += ", Brand: " + brand.BrandName;
                }

                if (!string.IsNullOrEmpty(stockModel))
                    {
                    stock.StockModel= stockModel;
                    stock.Description += ", Model: " + stockModel.Trim();
                }

      if (stock.Specs != "")
                    stock.Description += " " + stock.Specs;

      
                Package package = new Package();
                package = package.GetByPackageTypeAndContents(unitOfMeasure.Trim(), Convert.ToDecimal(1));
                if (package != null)
                    stock.PackageId = package.PackageId;

                stock.IsActive = true;
                stock.Save();
                stock.Reload();
                stockClass = null;
                // stockCategory = null;
                //stockGenericDescription = null;
                xpStock = null;
                return stock.StockId;
            }

            if (xpStock.Count == 1)
            {
                ExistingStock = xpStock[0] as xp.Stock;
                return ExistingStock.StockId;
            }
            return 0;

        }




        public void AddBrandName()
        {
            // this.colBrandId.
            //if (this.repositoryItemLookUpEditBrandName.Text != "")
            //{
            //    Brand stockBrand = new Brand();
            //    stockBrand.WhereClause.BrandName = this.repositoryItemLookUpEditBrandName.Text;
            //    List<Brand> stockBrandList = stockBrand.Find();
            //    if (stockBrandList.Count == 0)
            //    {
            //        if (MessageBox.Show("About to append " + this.repositoryItemLookUpEditBrandName.Text + " in the stock Brand list ", "Update Brand List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            //        {
            //            stockBrand = new Brand();
            //            stockBrand.BrandName = this.repositoryItemLookUpEditBrandName.Text;
            //            stockBrand.Save();
            //            //brandBindingSource.DataSource = brand.ToList();
            //        }
            //    }
            //    else
            //    {
            //        stockBrand.Load(stockBrandList[0].BrandId);
            //    }
            //    if (stockClass != null)
            //    {
            //        StockClassBrand stockClassBrand = new StockClassBrand();
            //        stockClassBrand.BrandId = stockBrand.BrandId;
            //        stockClassBrand.StockClassId = stockClass.StockClassId;
            //        stockClassBrand.Save();
            //        stockClassBrand = null;
            //        this.stockClassBrandViewTableAdapter.FillByStockClassId(this.enterpriseDataset1.StockClassBrandView, stockClass.StockClassId);
            //        this.repositoryItemLookUpEditBrandName.EditValue = stockBrand.BrandId;
            //    }

            //}

        }

        private void repositoryItemSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lokup = sender as SearchLookUpEdit;
            xp.Stock stock = new xp.Stock();
            stock = stock.Load(Convert.ToInt32(lokup.EditValue));
            //DataRow dr = this.enterpriseDataset.Stock.FindByStockId(Convert.ToInt32(lokup.EditValue)) as DataRow;
            DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;

            // DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
            //  drs["StockQuotationId"] = Convert.ToInt32(dr["StockQuotationId"]);
            if (stock != null)
            {
                if (!Convert.IsDBNull(stock.StockGenericDescriptionId))
                {
                    drs["StockGenericDescriptionId"] = Convert.ToInt32(stock.StockGenericDescriptionId);
                    drs["Description"] = stock.Description;
                }
                if (!Convert.IsDBNull(stock.StockBrandId))
                    drs["BrandId"] = Convert.ToInt32(stock.StockBrandId);

                if (stock.PartNumber != null)
                    drs["PartNumber"] = stock.PartNumber;

                drs["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                //if (!Convert.IsDBNull(dr["StockId"]))
                //    if (Convert.ToInt32(dr["StockId"]) > 0)
                //    {

                drs["StockId"] = Convert.ToInt32(stock.StockId);
                drs["Description"] = stock.Description.ToString();
                //  if (colStockPackageType.Visible)
                // {
                drs["StockPackageType"] = Convert.ToString(stock.UnitOfMeasure);
                this.packageTableAdapter.FillByUnitOfMeasure(this.enterpriseDataset.Package, Convert.ToString(stock.UnitOfMeasure));
                if (this.enterpriseDataset.Package.Rows.Count == 1)
                {
                    DataRow dr = this.enterpriseDataset.Package.Rows[0];
                    if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == Convert.ToString(stock.UnitOfMeasure).Trim())
                        drs["PackageId"] = dr["PackageId"];
                }
                else
                {
                    foreach (DataRow pk in this.enterpriseDataset.Package.Rows)
                    {
                        if (!Convert.IsDBNull(pk["NumberOfContents"]))
                            if (Convert.ToInt32(pk["NumberOfContents"]) == 1)
                                drs["PackageId"] = pk["PackageId"];

                    }
                }

                if (!Convert.IsDBNull(drs["PartNumber"]))
                {
                    XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId((int)stock.StockId, (int)Globals.DefaultBranch.WarehouseId, (int)stock.PackageId);
                    if (invList.Count == 1)
                    {
                        var retailPrice = ((StockInventory)invList[0]).RetailPrice;
                        if (Convert.ToDecimal(retailPrice) > 0)
                        {
                            drs["RetailPrice"] = Convert.ToDecimal(retailPrice);
                            if (stock.PrimaryVendorId != null)
                                if (stock.PrimaryVendorId == this.CurrentProvider.ProviderId)
                                {
                                    var vendorDiscountList = VendorDiscount.GetByProviderIdAndBranchId(this.CurrentProvider.ProviderId, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                                    if (vendorDiscountList != null)
                                    {
                                        bool IsMatchStock = true;
                                        bool IsMatchStockClass = true;
                                        bool IsMatchStockCategory = true;
                                        bool IsMatchStockPartNumber = true;
                                        bool IsMatchStockFamily = true;
                                        foreach (VendorDiscount vendorDiscount in vendorDiscountList)
                                        {
                                            if (vendorDiscount.StockId != null)
                                                if (stock.StockId != vendorDiscount.StockId)
                                                {
                                                    IsMatchStock = false;
                                                    break;
                                                }
                                            if (vendorDiscount.StockClassId != null)
                                                if (vendorDiscount.StockClassId != stock.StockClassId)
                                                {
                                                    IsMatchStockClass = false;
                                                    break;
                                                }
                                            if (vendorDiscount.StockCategoryId != null)
                                                if (vendorDiscount.StockCategoryId != stock.StockCategoryId)
                                                {
                                                    IsMatchStockCategory = false;
                                                    break;
                                                }
                                            if (vendorDiscount.StockFamilyId != null)
                                                if (vendorDiscount.StockFamilyId != stock.StockFamilyId)
                                                {
                                                    IsMatchStockFamily = false;
                                                    break;
                                                }
                                            if (vendorDiscount.PartNumber != null)
                                                if (vendorDiscount.PartNumber.Trim() != stock.PartNumber.Trim())
                                                {
                                                    IsMatchStockPartNumber = false;
                                                    break;
                                                }
                                            if (IsMatchStock && IsMatchStockFamily && IsMatchStockClass && IsMatchStockCategory && IsMatchStockPartNumber)
                                            {
                                                var unitPriceDiscount = (Convert.ToDecimal(drs["RetailPrice"]) * vendorDiscount.PercentDiscount);
                                                drs["UnitCost"] = Convert.ToDecimal(drs["RetailPrice"]) - unitPriceDiscount ;
                                                drs["Discount"] = vendorDiscount.PercentDiscount * 100;
                                                drs["UnitPriceDiscount"] = unitPriceDiscount;
                                            }
                                        }


                                    }
                                }

                        }
                  
                    
                    }
                }


                //}
                //} 
            }

        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {

        }

        private void repositoryItemLookUpEditPackage_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue != null)
            {

                DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;
                string packType = drs["StockPackageType"].ToString();
                if (packType != null)
                {
                    package = new xp.Package();
                    package = package.GetByPackageTypeAndContents(packType, Convert.ToDecimal(e.DisplayValue));
                    if (package == null)
                    {
                        if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the Bundle Contents list ", "Update Bundle Contents List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                        {
                            package = new xp.Package();
                            package.UnitOfMeasure = drs["UnitOfMeasure"].ToString();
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

        private void repositoryItemLookUpEditBrandName_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            brandName = new xp.Brand();
            //stockBrand.WhereClause.BrandName = lokup.Text;
            XPCollection stockBrandList = brandName.GetByBrandName(e.DisplayValue.ToString());
            if (stockBrandList.Count == 0)
            {
                if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the stock Brand list ", "Update Brand List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    //stockBrand = new Brand();
                    brandName.BrandName = e.DisplayValue.ToString();
                    brandName.Save();
                    //brandBindingSource.DataSource = brand.ToList();
                    this.brandTableAdapter.Fill(this.enterpriseDataset.Brand);
                    e.Handled = true;
                }
            }
            else
            {
                brandName = stockBrandList[0] as xp.Brand;

            }


            //if (stockClass != null)
            //{
            //    xp.StockClassBrand stockClassBrand = new xp.StockClassBrand();
            //    XPCollection stockBrands = stockClassBrand.GetByStockClassIdAndBrandId(stockClass.StockClassId, brandName.BrandId);  //stockClassBrand = new StockClassBrand();
            //    if (stockBrands.Count == 0)
            //    {
            //        stockClassBrand.BrandId = brandName.BrandId;
            //        stockClassBrand.StockClassId = stockClass.StockClassId;
            //        stockClassBrand.Save();
            //        stockClassBrand = null;
            //    }
            //    this.stockClassBrandViewTableAdapter.FillByStockClassId(this.enterpriseDataset.StockClassBrandView, stockClass.StockClassId);
            //    // this.colBrandId.ColumnEdit..EditValue  = stockBrand.BrandId;
            //}
        }

        private void repositoryItemLookUpEditUoM_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            xp.MeasurementUnit UoM;
            UoM = new xp.MeasurementUnit();
            //stockBrand.WhereClause.UoM = lokup.Text;
            XPCollection stockMeasurementUnitList = UoM.GetUoMListByUoM(e.DisplayValue.ToString());
            if (stockMeasurementUnitList.Count == 0)
            {
                if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the stock MeasurementUnit list ", "Update MeasurementUnit List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    //stockBrand = new Brand();
                    UoM.UnitOfMeasure = e.DisplayValue.ToString();
                    UoM.Save();
                    //brandBindingSource.DataSource = brand.ToList();
                    this.measurementUnitTableAdapter.Fill(this.enterpriseDataset.MeasurementUnit);
                    e.Handled = true;
                }
            }
            else
            {
                UoM = stockMeasurementUnitList[0] as xp.MeasurementUnit;

            }

        }

        private void repositoryItemSearchLookUpEditGenericStock_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lokup = sender as SearchLookUpEdit;
            xp.StockGenericDescription stock = new xp.StockGenericDescription();
            //stock = stock.Load(Convert.ToInt32(lokup.EditValue));            

            DataRow dr = this.enterpriseDataset.StockView.FindByStockViewId(Convert.ToInt32(lokup.EditValue)) as DataRow;
            DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;

            drs["Description"] = Convert.DBNull;

            if (dr != null)
                if (!Convert.IsDBNull(dr["StockId"]))
                {

                    drs["Description"] = lokup.Text;

                    xp.Stock stockDef = new xp.Stock();
                    stockDef = stockDef.Session.GetObjectByKey(stockDef.ClassInfo, Convert.ToInt32(dr["StockId"])) as xp.Stock;
                    this.packageTableAdapter.FillByStockId(this.enterpriseDataset.Package, Convert.ToInt32(dr["StockId"]));

                    xp.Package pack = new xp.Package();

                    pack = pack.GetByUnitOfMeasureAndContents(stockDef.UnitOfMeasure, 1);
                    if (pack != null)
                        drs["PackageId"] = pack.PackageId;
                    pack = null;
                    xp.PackageType packtyp = new xp.PackageType();
                    packtyp = packtyp.Load(stockDef.UnitOfMeasure);
                    if (packtyp != null)
                    {
                        drs["StockPackageType"] = packtyp.StockPackageType;
                        this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, packtyp.StockPackageType);

                    }
                    packtyp = null;
                    drs["StockId"] = stockDef.StockId;

                    if (stockDef.UnitOfMeasure != null)
                        drs["UnitOfMeasure"] = stockDef.UnitOfMeasure;
                    else
                        drs["UnitOfMeasure"] = Convert.DBNull;
                    drs["StockGenericDescriptionId"] = stockDef.StockGenericDescriptionId;
                    if (stockDef.StockBrandId != null)
                        drs["BrandId"] = stockDef.StockBrandId;
                    else
                        drs["BrandId"] = Convert.DBNull;
                }
                else
                {
                    drs["StockId"] = Convert.DBNull;
                    //if (stock != null)
                    //{
                    //    if (!Convert.IsDBNull(stock.StockGenericDescriptionId))
                    //    {
                    drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                    drs["Description"] = lokup.Text;
                    drs["Specs"] = Convert.DBNull;

                    drs["BrandId"] = Convert.DBNull;
                    drs["UnitOfMeasure"] = Convert.DBNull;

                    //    }
                    //}
                }

        }


        public bool HasItemsSelected()
        {
            int numItemsSelected = 0;
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                    {
                        numItemsSelected++;
                    }

            }

            if (numItemsSelected > 0)
                return true;
            else
            {
                MessageBox.Show("No Item/s selected.");
                return false;
            }
        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Name == "toolStripMenuItemClearNonPOItems")
            {

                int num = 0;
                this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
                foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
                {
                    if (!Convert.IsDBNull(drStock["IsSelected"]))
                        if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                        {
                            num++;
                            drStock["OrderNumber"] = num;
                        }
                        else
                        {
                            drStock.Delete();
                        }
                    else
                        drStock.Delete();

                }



            }
        }

        private void repositoryItemLookUpEditPackageType_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the bundle list ", "Update Bundle List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //stockBrand = new Brand();
                xp.PackageType packType = new xp.PackageType();

                packType.StockPackageType = e.DisplayValue.ToString();
                packType.Save();
                //brandBindingSource.DataSource = brand.ToList();
                this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
                e.Handled = true;

            }
        }

        private void repositoryItemCheckEditPOItemsSelected_EditValueChanged(object sender, EventArgs e)
        {
            CheckEdit sndr = sender as CheckEdit;
            if (Convert.ToBoolean(sndr.EditValue))
                if (!this.HasPOItems)
                    this.HasPOItems = true;
            this.gridView1.SelectRow(hndl);
        }

        private void repositoryItemSearchLookUpEditGenericStock_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            xdlgStock dlg = new xdlgStock();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStock) + " FROM Stock"; 
                SelectedData result = Session.ExecuteQuery(strSQL);
                this.xpDataViewStock.LoadData(result);
                strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewGenericDescription) + " FROM StockGenericDescriptionView order by StockGenericDescription"; 
                SelectedData result2 = Session.ExecuteQuery(strSQL);
                this.xpDataViewGenericDescription.LoadData(result2);
                e.NewValue = dlg.StockId;
            }


        }



        private void repositoryItemSearchLookUpEditStockView_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataRow stockId;
            stockId = repositoryItemSearchLookUpEditStockView.GetFocusedDataRow();         // drs["StockId"] = Convert.ToInt32(stockId);
        }

        private void repositoryItemSearchLookUpEditStockView_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            var stockId = repositoryItemSearchLookUpEditStockView.GetRowCellValue(e.RowHandle, gridColumnStockId);

        }
        int hndl;
        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            hndl = e.RowHandle;
            //  drv = this.gridView1.GetFocusedRow() as DataViewRecord;
            DataRowView drTrans = this.gridView1.GetFocusedRow() as DataRowView;

            //   DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;       
            //      this.gridView1.SelectRow(this.gridView1.cu)

        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            if (e.Column.FieldName == "StockPackageType")
            {
                if (e.RepositoryItem.Name != "")
                {
                    GridView gv = sender as GridView;
                    var stockId = gv.GetRowCellValue(e.RowHandle, gv.Columns["StockId"]);
                    string packageType = gv.GetRowCellValue(e.RowHandle, gv.Columns["StockPackageType"]) as string;
                    if (packageType == null)
                    {
                        //if (e.RepositoryItem.Name == "repositoryItemCalcEditPackQty" || e.RepositoryItem.Name == "repositoryItemCalcEditPackUcost" || e.RepositoryItem.Name == "repositoryItemLookUpEditPackage")
                        //{
                        //    e.RepositoryItem.ReadOnly = true;
                        //}
                        // this.colPackageId.OptionsColumn.AllowEdit = false;
                        // this.colPackedUnitCost.OptionsColumn.AllowEdit = false;
                        // this.colPackedQty.OptionsColumn.AllowEdit = false;



                    }
                    else
                    {
                        //if (e.RepositoryItem.Name == "repositoryItemCalcEditPackQty" || e.RepositoryItem.Name == "repositoryItemCalcEditPackUcost" || e.RepositoryItem.Name == "repositoryItemLookUpEditPackage")
                        //{

                        //    e.RepositoryItem.ReadOnly = false;
                        //}
                        // this.colPackageId.OptionsColumn.AllowEdit = true;
                        //  this.colPackedUnitCost.OptionsColumn.AllowEdit = true;
                        //  this.colPackedQty.OptionsColumn.AllowEdit = true;


                    }
                    if (e.RepositoryItem.Name == "repositoryItemTextEditSpecs" || e.RepositoryItem.Name == "repositoryItemTextEditReadOnly")
                    {
                        if (stockId != null)
                            if (e.RepositoryItem.Name == "repositoryItemTextEditSpecs")
                            {
                                if (!Convert.IsDBNull(stockId))
                                {
                                    if (Convert.ToInt32(stockId) > 0)
                                        e.RepositoryItem = repositoryItemTextEditReadOnly;
                                }

                            }
                            else
                                e.RepositoryItem = repositoryItemTextEditSpecs;

                    }

                }
            }
            //if (e.Column.FieldName == "UnitCostIsTaxIncluded")
            //    Globals.ComputeCost(this.gridView1, e);


        }

        private int GetStockViewId(int stockId)
        {
            int retval = 0;
            foreach (DataRow item in this.enterpriseDataset.StockView.Rows)
            {
                if (!Convert.IsDBNull(item["StockId"]))
                    if (Convert.ToInt32(item["StockId"]) == stockId)
                    {
                        retval = Convert.ToInt32(item["StockViewId"]);
                        break;
                    }

            }

            return retval;
        }

        private void repositoryItemCalcEditPackQty_ParseEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {

        }

        public bool IsItemsOk()
        {
            foreach (DataRowView dr in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(dr["IsSelected"]))
                {
                    if (Convert.ToBoolean(dr["IsSelected"]))
                    {
                        if (Convert.IsDBNull(dr["StockId"]))
                        {
                            if (Convert.IsDBNull(dr["UnitOfMeasure"]))
                            {
                                MessageBox.Show("Stock ->" + dr["StockGenericDescriptionId"].ToString() + " has no Unit of Measurement. Please provide UoM"); return false;

                            };
                        }
                    }
                }
            }
            return true;
        }

        private void loadStockFromPacakageToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void repositoryItemCalcEditPackQty_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                drTrans["PackedQty"] = calc.EditValue;
                if (!Convert.IsDBNull(drTrans["PackageId"]))
                {
                    package = new xp.Package();
                    package = package.Load(Convert.ToInt32(drTrans["PackageId"]));

                    drTrans["Quantity"] = Convert.ToDecimal(package.NumberOfContents) * Convert.ToDecimal(calc.Value);

                    if (!Convert.IsDBNull(drTrans["PackedUnitCost"]))
                    {
                        if (package.NumberOfContents > 0)
                        {
                            drTrans["UnitCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) / package.NumberOfContents;
                            drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(calc.Value);

                        }
                    }
                }
                if (!Convert.IsDBNull(drTrans["UnitCost"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                }

                Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
                // gridView1.PostEditor();
                // gridView1.UpdateCurrentRow();

            }
        }

        private void repositoryItemCalcEditQty_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            //            focusedrow.Row.AcceptChanges();
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                drTrans["Quantity"] = calc.EditValue;
                Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
                //Globals.ComputeCost(ref focusedrow);
                //  gridView1.PostEditor();
                //  gridView1.UpdateCurrentRow();
            }

        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            //DataRow row = e.Row as DataRow;
            //if (row["StockPackageType"]==null)
            //{
            //    row["PackageId"] = null;

            //}    
            StockCount = this.stockTransactionDetailBindingSource.Count;
        }

        public  DataRowView focusedRow
        {
            get;
            set;
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            hndl = e.FocusedRowHandle;
            focusedRow = this.gridView1.GetFocusedRow() as DataRowView;
            //DataRowView focusedrow = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if ((focusedRow != null))
                if (!Convert.IsDBNull(focusedRow["StockPackageType"]))
                {
                    string uom = focusedRow["StockPackageType"].ToString();

                    this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(focusedRow["StockPackageType"]));
                }
          

        }

        private void repositoryItemLookUpEditUoM_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            string val = lokup.EditValue.ToString();
            // focusedrow = this.gridView1.GetFocusedRow() as DataRowView;
            DataRowView focusedrow = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (focusedrow != null)
                if (!Convert.IsDBNull(focusedrow["StockPackageType"]))
                {
                    if (focusedrow["StockPackageType"].ToString().ToUpper() != val.ToUpper())
                    {
                        focusedrow["StockPackageType"] = val;
                        this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(focusedrow["StockPackageType"]));
                        if (this.enterpriseDataset.Package.Rows.Count == 1)
                        {
                            DataRow dr = this.enterpriseDataset.Package.Rows[0];
                            if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == val)
                                focusedrow["PackageId"] = dr["PackageId"];
                        }
                    }
                }
                else
                {
                    focusedrow["StockPackageType"] = val;
                    this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(focusedrow["StockPackageType"]));
                    if (this.enterpriseDataset.Package.Rows.Count == 1)
                    {
                        DataRow dr = this.enterpriseDataset.Package.Rows[0];
                        if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == val)
                            focusedrow["PackageId"] = dr["PackageId"];
                    }

                }

        }

        private void repositoryItemCheckEditIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;
            focusedrow["IsTaxIncluded"] = chk.Checked;
            Globals.ComputeCost(ref focusedrow);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();

        }

        private void repositoryItemCheckEditUnitCostIsTaxIncluded_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedrow["UnitCostIsTaxIncluded"] = chk.Checked;
            Globals.ComputeCost(ref focusedrow, IsBundleMode: IsBundleMode);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();
        }

        private void repositoryItemLookUpEdit_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);
        }

        private void repositoryItemLookUpEdit_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            // Enterprise.Controls.InheritedControls.GridView view = sender as Enterprise.Controls.InheritedControls.GridView;
            GridView view = sender as GridView;
            //if (e.HitInfo.InDataRow)
            //{
            //    if (e.Menu != null)
            //  {
            if (!IsBundleMode)
                e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode ON", toolStripToggleBundleModeItem_Click));
            else
                e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode OFF", toolStripToggleBundleModeItem_Click));

            e.Menu.Items.Add(new DXMenuItem("Delete Selected Item/s", removeFromListToolStripMenuItem_Click));
            e.Menu.Items.Add(new DXMenuItem("Clear Items", clearItemsToolStripMenuItem_Click));
            //e.Menu.Items.Add(new DXMenuItem("Reload Stock Items", reloadStockItemsToolStripMenuItem_Click));
            //e.Menu.Items.Add(new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click));
            //e.Menu.Items.Add(new DXMenuItem("Add/Exclude Items", addExcludeSpecificsToolStripMenuItem_Click));
            // e.Menu.Items.Add(new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click));
            //   }

           // e.Menu.Items.Add(new DXMenuItem("Clear All Except Selected", clearAllExceptThisToolStripMenuItem_Click));
           // e.Menu.Items.Add(new DXMenuItem("Clear All Except Marked Selected", clearAllExceptSelected));

            view.GridView_PopupMenuShowing(sender, e);

            //}
        }


        private void clearAllExceptThisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var preSelectedRows = gridView1.GetSelectedRows();
                DataRowView selectedRow = gridView1.GetFocusedRow() as DataRowView;

                gridView1.SelectAll();
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();

                for (var i = 0; i < preSelectedRows.Length; i++)
                {
                    DataRowView drv = gridView1.GetRow(preSelectedRows[i]) as DataRowView;
                    drs.Add(drv);
                }

                //Delete from Source
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        bool IsSelected = false;
                        foreach (DataRowView dt in drs)
                        {
                            if (dr.Equals(dt))
                            {
                                dr["IsSelected"] = true;
                                IsSelected = true;
                                break;
                            }
                        }
                    }
                }

                bool IsAllClear = false;

                //while (!IsAllClear)
                //{
                //    IsAllClear = true;
                //    this.gridView1.SelectAll();
                //    selectedRows = gridView1.GetSelectedRows();
                //    for (var i = 0; i < selectedRows.Length; i++)
                //    {
                //        DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                //        // var dr = drs[i] as DataRowView;
                //        if (dr != null)
                //        {
                //            if (!Convert.ToBoolean(dr["IsSelected"]))
                //            {
                //                if (!Convert.IsDBNull(dr["VoucherDetailId"]))
                //                {
                //                    var vdtl = new VoucherDetail();
                //                    vdtl = vdtl.Load(Convert.ToInt32(dr["VoucherDetailId"]));
                //                    vdtl.Delete();
                //                    vdtl.Session.PurgeDeletedObjects();
                //                }
                //                //   int a = Convert.ToInt32(dr["SeqNo"]);
                //                //   int b = Convert.ToInt32(selectedRow["SeqNo"]);
                //                //   if (a != b )
                //                dr.Delete();
                //                IsAllClear = false;
                //            }
                //        }
                //    }


                //}


                //this.gridView1.SelectAll();
                //selectedRows = gridView1.GetSelectedRows();
                //for (var i = 0; i < selectedRows.Length; i++)
                //{
                //    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                //    // var dr = drs[i] as DataRowView;
                //    if (dr != null)
                //    {
                //        dr["IsSelected"] = false;
                //    }
                //}
                enterpriseDataset.StockTransactionDetail.AcceptChanges();

                drs = null;
                selectedRows = null;
            }


        }

        private void clearAllExceptSelected(object sender, EventArgs e)
        {
            var selectedRows = gridView1.GetSelectedRows();
            var drs = new ArrayList();

            //if (gridView1.SelectedRowsCount > 0)
            //{
            //    var preSelectedRows = gridView1.GetSelectedRows();
            //    DataRowView selectedRow = gridView1.GetFocusedRow() as DataRowView;

            //    gridView1.SelectAll();


            //    for (var i = 0; i < preSelectedRows.Length; i++)
            //    {
            //        DataRowView drv = gridView1.GetRow(preSelectedRows[i]) as DataRowView;
            //        drs.Add(drv);
            //    }

            //    //Delete from Source
            //    for (var i = 0; i < selectedRows.Length; i++)
            //    {
            //        DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

            //        // var dr = drs[i] as DataRowView;
            //        if (dr != null)
            //        {
            //            bool IsSelected = false;
            //            foreach (DataRowView dt in drs)
            //            {
            //                if (dr.Equals(dt))
            //                {
            //                    dr["IsSelected"] = true;
            //                    IsSelected = true;
            //                    break;
            //                }
            //            }
            //        }
            //    }
            //}

            bool IsAllClear = false;

            while (!IsAllClear)
            {
                IsAllClear = true;
                this.gridView1.SelectAll();
                selectedRows = gridView1.GetSelectedRows();
                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                    // var dr = drs[i] as DataRowView;
                    if (dr != null)
                    {
                        if (!Convert.IsDBNull(dr["IsSelected"]))
                            if (!Convert.ToBoolean(dr["IsSelected"]))
                            {
                                if (!Convert.IsDBNull(dr["PurchaseOrderStockId"]))
                                {
                                    //PurchaseOrderDetailForStock vdtl = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(dr["PurchaseOrderStockId"]));
                                    //vdtl.Delete();
                                    //vdtl.Session.PurgeDeletedObjects();
                                }
                                else
                                    dr.Delete();
                                IsAllClear = false;
                            }
                    }
                }
            }

            this.gridView1.SelectAll();
            selectedRows = gridView1.GetSelectedRows();
            for (var i = 0; i < selectedRows.Length; i++)
            {
                DataRowView dr = gridView1.GetRow(selectedRows[i]) as DataRowView;

                // var dr = drs[i] as DataRowView;
                if (dr != null)
                {
                   // dr["IsSelected"] = false;
                }
            }
            enterpriseDataset.StockTransactionDetail.AcceptChanges();

            drs = null;
            selectedRows = null;
        }



        private void gridView1_ColumnChanged(object sender, EventArgs e)
        {
            if (!this.colStockPackageType.Visible)
            {
                this.colPackageId.Visible = false;
                this.colPackedQty.Visible = false;
                this.colPackedUnitCost.Visible = false;
                this.colPackedTotalCost.Visible = false;
                this.colPackedTotalCostTaxExcluded.Visible = false;
                this.colPackedTotalCostTaxIncluded.Visible = false;

                //this.colPackageId.Visible = false;
                this.colQuantity.Visible = true;
                this.colUnitCost.Visible = true;
                this.colTotalCost.Visible = true;
                this.colTotalCostTaxExcluded.Visible = true;
                this.colTotalCostTaxIncluded.Visible = true;


            }
            else
            {
                this.colPackageId.Visible = true;
                this.colPackedQty.Visible = true;
                this.colPackedUnitCost.Visible = true;
                this.colPackedTotalCost.Visible = true;
                this.colPackedTotalCostTaxExcluded.Visible = true;
                this.colPackedTotalCostTaxIncluded.Visible = true;

                this.colQuantity.Visible = false;
                this.colUnitCost.Visible = false;
                this.colTotalCost.Visible = false;
                this.colTotalCostTaxExcluded.Visible = false;
                this.colTotalCostTaxIncluded.Visible = false;


            }


        }

        private void toolStripToggleBundleModeItem_Click(object sender, EventArgs e)
        {
            IsBundleMode = !IsBundleMode;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private bool IsPrimaryKeyInserted = false;
        public string SourceXPOobjectName
        {
            get; set;
        }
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

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            DataRowView currentRow = gridView1.GetFocusedRow() as DataRowView;

            // currentRow["IsModified"] = true;
            //Globals.ComputeCost(this.gridView1, e);

            switch (e.Column.FieldName)
            {
                case "Quantity":
                    {
                        Globals.ComputeCost(ref currentRow);

                        // Globals.ComputePrice(this.gridView1, e);

                    }
                    break;
                case "IsTaxIncluded":
                    {
                        Globals.ComputeCost(ref currentRow);

                        // Globals.ComputePrice(this.gridView1, e);

                    }
                    break;
                case "IsUnitCostTaxIncluded":
                    {
                        Globals.ComputeCost(this.gridView1, e);
                        // Globals.ComputePrice(this.gridView1, e);

                    }
                    break;
                case "UnitCost":
                    {
                        Globals.ComputeCost(ref currentRow);
                        // Globals.ComputePrice(this.gridView1, e);

                    }
                    break;
            }
        }

                    private void gridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
           //GridView view = sender as GridView;

           //if (e.Column.FieldName=="IsPrePayment")
           // {
           //     var voucherId = view.GetRowCellValue(e.RowHandle, "VoucherId");
           //     if (!Convert.IsDBNull(voucherId))
           //     {
           //         var prePaymentCV = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(voucherId));
           //         if (prePaymentCV!=null)
           //         {
           //             var chk = CheckRegister.GetByVoucherId((int)prePaymentCV.VoucherId);    
           //             if (chk!=null)
           //             {
           //                 if (chk.CheckNumber!=null)
           //                     if (!string.IsNullOrEmpty(chk.CheckNumber))
           //                     {
                                 
           //                     }
           //             }
           //         }
                        

           //     }

           // }
      
           
           //   DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;


            // currentRow["IsModified"] = true;

            //   switch (e.Column.FieldName)
            //     {
            //       case "UnitCostIsTaxIncluded":
            //           {
            //            Globals.ComputeCost(this.gridView1, e);
            // Globals.ComputePrice(this.gridView1, e);

            //         }
            //          break;
            //}
        }

        private void repositoryItemCheckEditUnitCostIsTaxIncluded_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;

            focusedrow["UnitCostIsTaxIncluded"] = chk.Checked;
            Globals.ComputeCost(ref focusedrow);
        }

        private void gridControl1_VisibleChanged(object sender, EventArgs e)
        {


        }

        private void gridView1_Layout(object sender, EventArgs e)
        {
            ShowColumns(false);
        }

        public void ShowColumns(bool IsCheck)
        {
            if (IsCheck)
            {
                colStockPackageType.Visible = false;

                foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
                {
                    if (!Convert.IsDBNull(drStock["PackedQty"]))
                        if (Convert.ToDecimal(drStock["PackedQty"]) > 0)
                            colStockPackageType.Visible = true;
                }

            }
            if (!this.colStockPackageType.Visible)
            {
                this.colPackageId.Visible = false;
                this.colPackedQty.Visible = false;
                this.colPackedUnitCost.Visible = false;
                this.colPackedTotalCost.Visible = false;
                this.colPackedUnitCostTax.Visible = false;
                this.colPackedUnitCostTaxExcluded.Visible = false;
                this.colPackedUnitCostTaxIncluded.Visible = false;
                this.colPackedTotalCostTaxExcluded.Visible = false;
                this.colPackedTotalCostTaxIncluded.Visible = false;

                //this.colPackageId.Visible = false;
                this.colQuantity.Visible = true;
                this.colUnitCost.Visible = true;
                if (colIsTaxIncluded.Visible)
                {
                    this.colUnitCostTaxExcluded.Visible = true;
                    this.colUnitCostTax.Visible = true;
                    this.colUnitCostTaxIncluded.Visible = true;
                    this.colTotalCostTaxExcluded.Visible = true;
                    this.colTotalCostTaxIncluded.Visible = true;
                }
                else
                {
                    this.colUnitCostTaxExcluded.Visible = false;
                    this.colUnitCostTax.Visible = false;
                    this.colUnitCostTaxIncluded.Visible = false;
                    this.colTotalCostTaxExcluded.Visible = false;
                    this.colTotalCostTaxIncluded.Visible = false;
                }
                this.colTotalCost.Visible = true;
            }
            else
            {
                this.colPackageId.Visible = true;
                this.colPackedQty.Visible = true;
                this.colPackedUnitCost.Visible = true;
                if (colIsTaxIncluded.Visible)
                {
                    this.colPackedUnitCostTaxExcluded.Visible = true;
                    this.colPackedUnitCostTaxIncluded.Visible = true;
                    this.colPackedTotalCostTaxExcluded.Visible = true;
                    this.colPackedUnitCostTax.Visible = true;
                    this.colPackedTotalCostTaxIncluded.Visible = true;
                }
                this.colPackedTotalCost.Visible = true;

                this.colQuantity.Visible = false;
                this.colUnitCost.Visible = false;
                this.colUnitCostTaxExcluded.Visible = false;
                this.colUnitCostTax.Visible = false;
                this.colUnitCostTaxIncluded.Visible = false;
                this.colTotalCost.Visible = false;
                this.colTotalCostTaxExcluded.Visible = false;
                this.colTotalCostTaxIncluded.Visible = false;

            }

        }

        public void RestoreLayout(string name)
        {
            formName = name;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        public void SaveLayout(string name)
        {
            formName = name;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            // McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        public void ClearEntries()
        {
            this.enterpriseDataset.StockTransactionDetail.Clear();
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            this.LoadRef();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void repositoryItemCheckEditPOItemsSelected_CheckStateChanged(object sender, EventArgs e)
        {
            CheckEdit chk = sender as CheckEdit;
            DataRowView focusedrow = this.gridView1.GetFocusedRow() as DataRowView;
            focusedrow["IsSelected"] = chk.Checked;
            //Globals.ComputeCost(ref focusedrow);
            gridView1.PostEditor();
            gridView1.UpdateCurrentRow();
        }

        private void repositoryItemCalcEditPercentDiscount_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                drTrans["UnitCost"] = Convert.ToDecimal(drTrans["RetailPrice"]) - (Convert.ToDecimal(drTrans["RetailPrice"]) * Convert.ToDecimal(calc.EditValue) / 100);
                drTrans["Discount"] = Convert.ToDecimal(calc.EditValue);
                Globals.ComputeCost(ref drTrans, IsBundleMode: IsBundleMode);
            }
        }

        private void repositoryItemCalcEditRetailPrice_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            var retailPrice = calc.EditValue;
            if (Convert.ToDecimal(retailPrice) > 0)
            {
                focusedRow = this.gridView1.GetFocusedRow() as DataRowView;
               var stock = Stock.GetByStockId(Convert.ToInt32(focusedRow["StockId"]));
                focusedRow["RetailPrice"] = Convert.ToDecimal(retailPrice);
                if (stock.PrimaryVendorId != null)
                    if (stock.PrimaryVendorId == this.CurrentProvider.ProviderId)
                    {
                        var vendorDiscountList = VendorDiscount.GetByProviderIdAndBranchId(this.CurrentProvider.ProviderId, Enterprise.Controls.Globals.DefaultBranch.BranchId);
                        if (vendorDiscountList != null)
                        {
                            bool IsMatchStock = true;
                            bool IsMatchStockClass = true;
                            bool IsMatchStockCategory = true;
                            bool IsMatchStockPartNumber = true;
                            bool IsMatchStockFamily = true;
                            foreach (VendorDiscount vendorDiscount in vendorDiscountList)
                            {
                                if (vendorDiscount.StockId != null)
                                    if (stock.StockId != vendorDiscount.StockId)
                                    {
                                        IsMatchStock = false;
                                        break;
                                    }
                                if (vendorDiscount.StockClassId != null)
                                    if (vendorDiscount.StockClassId != stock.StockClassId)
                                    {
                                        IsMatchStockClass = false;
                                        break;
                                    }
                                if (vendorDiscount.StockCategoryId != null)
                                    if (vendorDiscount.StockCategoryId != stock.StockCategoryId)
                                    {
                                        IsMatchStockCategory = false;
                                        break;
                                    }
                                if (vendorDiscount.StockFamilyId != null)
                                    if (vendorDiscount.StockFamilyId != stock.StockFamilyId)
                                    {
                                        IsMatchStockFamily = false;
                                        break;
                                    }
                                if (vendorDiscount.PartNumber != null)
                                    if (vendorDiscount.PartNumber.Trim() != stock.PartNumber.Trim())
                                    {
                                        IsMatchStockPartNumber = false;
                                        break;
                                    }
                                if (IsMatchStock && IsMatchStockFamily && IsMatchStockClass && IsMatchStockCategory && IsMatchStockPartNumber)
                                {
                                    var unitPriceDiscount = (Convert.ToDecimal(focusedRow["RetailPrice"]) * vendorDiscount.PercentDiscount);
                                    focusedRow["UnitCost"] = Convert.ToDecimal(focusedRow["RetailPrice"]) - unitPriceDiscount;
                                    focusedRow["Discount"] = vendorDiscount.PercentDiscount * 100;
                                    focusedRow["UnitPriceDiscount"] = unitPriceDiscount;
                                }
                            }


                        }
                    }

            }

        }

        private void repositoryItemMcSearchLookUpEditPRBranch_EditValueChanging(object sender, DevExpress.XtraEditors.Controls.ChangingEventArgs e)
        {
            SearchLookUpEdit source = sender as SearchLookUpEdit;
            if (source.EditValue != null)
            {
                if (focusedRow != null)
                    if (!Convert.IsDBNull(focusedRow["VoucherId"]))
                    {
                        if (Convert.ToInt32(focusedRow["VoucherId"]) > 0)
                        {
                            var poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(Convert.ToInt32(focusedRow["PurchaseOrderStockId"]));
                            if (poItem.PrepaymentVoucherId != null)
                            {
                                if (poItem.IsPurchaseRequestBranchPaid)
                                {
                                    MessageBox.Show("Cannot change PR branch because the prepayment voucher was already paid to the supplier");
                                    e.Cancel = true;
                                }
                                else
                                {
                                    xp.VoucherHeader voucherAffectedByBranchRemoval = xp.VoucherHeader.GetByVoucherId(Convert.ToInt32(poItem.PrepaymentVoucherId));

                                    //if voucher was changed                             
                                    //Cancel affected prepayment voucher

                                    if (!voucherAffectedByBranchRemoval.IsCancelled)
                                    {
                                        bool isOKToProceedCancelVoucher = true;
                                        if (voucherAffectedByBranchRemoval.IsChecked)
                                        {
                                            MessageBox.Show("Cannot remove prepayment because it was already marked CHECKED.");
                                            isOKToProceedCancelVoucher = false;
                                        }
                                        else
                                        {

                                            var chk = CheckRegister.GetByVoucherId((int)voucherAffectedByBranchRemoval.VoucherId);
                                            if (chk != null)
                                                if (chk.CheckNumber != null)
                                                    if (chk.CheckNumber.Trim() != string.Empty)
                                                    {
                                                        MessageBox.Show("Cannot remove prepayment because the check number for this prepayment CV is already SET. Please contact finance officer");
                                                        isOKToProceedCancelVoucher = false;
                                                        //var pers = PersonnelView.GetByPersonnelId(10029);
                                                        //if (pers.Phone != null)
                                                        //    if ((pers.Phone.Trim() != string.Empty))
                                                        //    {
                                                        //        string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherAffectedByBranchRemoval.TotalAmount + " to " + order.PrepaymentAmount +
                                                        //         "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)prepaymentVoucherDocumentId).DocNo + "/" +
                                                        //                   Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherAffectedByBranchRemoval.DocumentId).DocNo;
                                                        //        SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: branch.BranchId, isSystemGenerated: true, session: session);

                                                        //    }
                                                    }

                                        }

                                        if (isOKToProceedCancelVoucher)
                                        {
                                            e.Cancel = false;
                                        }
                                        else
                                            e.Cancel = true;

                                    }

                                    voucherAffectedByBranchRemoval = null;


                                }

                            }
                        }
                    }
                    else
                        e.Cancel = false;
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
            }

        }

        public string SelectedHostBranchIds
        { get; set; }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
              //  if (!Globals.LoggedPersonnel.AccountIsRoaming)
               //     this.xpDataViewCostCenter.WhereClause = "IsActive=1";// AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
              //  this.xpDataViewCostCenter.WhereClause = "IsActive = 1";// AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }
            this.xpDataViewCostCenter.LoadData();
            this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;



        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            GridView view = sender as GridView;

            DataRow row = e.Row as DataRow;
            var voucherId = view.GetRowCellValue(e.RowHandle, "VoucherId");
            if (row != null)
                if (!Convert.IsDBNull(row["IsPrePayment"]))
                {
                    if (!Convert.IsDBNull(voucherId))
                    {
                        var prePaymentCV = VoucherHeaderView.GetByVoucherId(Convert.ToInt32(voucherId));
                        if (prePaymentCV != null)
                        {
                            var chk = CheckRegister.GetByVoucherId((int)prePaymentCV.VoucherId);
                            if (chk != null)
                            {
                                if (chk.CheckNumber != null)
                                    if (!string.IsNullOrEmpty(chk.CheckNumber))
                                    {
                                        if (!Convert.ToBoolean(row["IsPrePayment"]))
                                        {
                                            MessageBox.Show("This PO item is tied to " + prePaymentCV.DocNo + " which was already processed. Please notify Finance for changes of this CV");
                                            e.Valid = false;
                                        }
                                    }
                            }
                        }


                    }

                }

        }

        private void repositoryItemMcSearchLookUpEditCostCenter_BeforePopup(object sender, EventArgs e)
        {
            focusedRow = this.gridView1.GetFocusedRow() as DataRowView;
            if (focusedRow != null)
            {
                if (!Convert.IsDBNull(focusedRow["PurchaseRequestBranchId"]))
                {
                    var filterCriteria1 = new BinaryOperator("HostBranchId", Convert.ToInt32(focusedRow["PurchaseRequestBranchId"]), BinaryOperatorType.Equal);
                    var filterCriteria2 = new BinaryOperator("IsActive",true, BinaryOperatorType.Equal);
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

        private void repositoryItemMcSearchLookUpEditCostCenter_Closed(object sender, DevExpress.XtraEditors.Controls.ClosedEventArgs e)
        {
            if (focusedRow != null)
            {
                if (!Convert.IsDBNull(focusedRow["PurchaseRequestBranchId"]))
                {
                    xpDataViewCostCenter.Filter = null;// "[HostBranchId]=" + Convert.ToInt32(focusedRow["PurchaseRequestBranchId"]);
                }
                else
                    xpDataViewCostCenter.Filter = null;// "[HostBranchId]=" + Convert.ToInt32(Globals.DefaultBranch.BranchId);
            }

        }
    }
}

