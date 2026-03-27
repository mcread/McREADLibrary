using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using McREAD.Interfaces.Enum;
using McREAD.Interfaces.ParameterClasses;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlRRHeader
    {
        void Clear();
        StockReceipt SaveRRHeader(out int? previousProviderId, out decimal? previousTotalCost, bool IsEditOnly = false, string referenceDoc2 = null, DevExpress.Xpo.Session session = null);
        SalesReturn SaveSRHeader(out int? previousProviderId, out decimal? previousTotalCost, bool IsEditOnly = false, string referenceDoc2 = null, DevExpress.Xpo.Session session = null);
        StockBeginningBalanceHeader SaveBBHeader(bool IsEdit = false);
        void GetNextDocNo();
        void LoadRefAsync(bool IsEdit);
        void SetStatusMessage(int actionTaken, string docType);
        bool IsValid();
        bool CheckAccountOk();
        void SetDefaultReceiptMode(string mode);
        void CheckStockReceiptStatus(string statusMode, bool IsDisableRest = false);
        void CheckStockReceiptStatus(StockInventoryMovementMode statusMode, bool IsDisableRest = false);
        void ChangeStockReceiptModeStatus(string statusMode, bool IsShown);
        void ChangeStockReceiptModeStatus(StockInventoryMovementMode statusMode, bool IsShown);
        void xctlEntityType1_OnCustomerSelectedEvent(object sender, EventArgs e);
        void SetReferenceDoc(string ReferenceDoc);
        void EnablePOReference(bool IsEnable);
        void SetDRid(int deliveryId);
   //     void LiquidatePrepayment(zctlStockTransactionDetails ctlStockTransDetails, StockReceipt stockReceipt, PurchaseOrder po, int prePaymentVoucherDocumentId, ref decimal AmountToBeLiquidated, out int hostBranchId, ref decimal VAT_InputAmount, out int? liquidationVoucherId, bool IsEditRR = false, Globals.AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null);
   //     void AdjustSales(zctlStockTransactionDetails ctlStockTransDetails, SalesReturn salesReturn, SalesHeader salesHeader, int salesVoucherDocumentId, ref decimal AmountToBeAdjusted, out int hostBranchId, ref decimal VAT_OutputAmount, out int? adjustmentVoucherId, bool IsEditRR = false);
        bool AddAccountsPayable(StockReceipt stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poDocLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, ref int? AP_VoucherId, ref AccountTransactionDetails liquidationTransactionAccount, string poReferenceNumbers = null, string apRemarks = null, string vAT_InputRemarks = null, string apDetails = null, int? costCenterId = null);
        bool UpdateAccountsPayable(int? apVoucherId, StockReceipt stockReceipt, DocumentInfoView rrDocLog, DocumentInfoView poLog, decimal netCost, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, string poReferenceNumbers = null, string apRemarks = null, string vAT_InputRemarks = null);
    }
}
