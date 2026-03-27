using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IDocumentTypeCodes
    {
         string AcknowledgementReceiptDocumentCode { get; set; }
         string OfficialReceiptDocumentCode { get; set; }
         string CollectionReceiptDocumentCode { get; set; }
         string DailyCashPositionDocumentCode { get; set; }
         string ChargeSalesInvoiceDocumentCode { get; set; }
         string CashSalesInvoiceDocumentCode { get; set; }
         string PettyCashVoucherDocumentCode { get; set; }
         string CheckVoucherDocumentCode { get; set; }
         string FundTransferDocumentCode { get; set; }
         string AccountsPayableDocumentCode { get; set; }
         string AccountsReceivableDocumentCode { get; set; }
         string CreditMemoDocumentCode { get; set; }
         string DebitMemoDocumentCode { get; set; }
         string DeliveryReceiptDocumentCode { get; set; }
         string SalesOrderDocumentCode { get; set; }
         string CommercialDeliveryReceiptDocumentCode { get; set; }
         string WithdrawalSlipDocumentCode { get; set; }
         string PurchaseOrderDocumentCode { get; set; }
         string PurchaseReturnDocumentCode { get; set; }
         string PurchaseRequestDocumentCode { get; set; }
         string CashVoucherDocumentCode { get; set; }
         string GeneralJournalDocumentCode { get; set; }
         string StockReceivingDocumentCode { get; set; }
         string SalesReturnDocumentCode { get; set; }
         string StockReturnDocumentCode { get; set; }
         string JobOrderDocumentCode { get; set; }
         string StockAdjustmentDocumentCode { get; set; }
         string PriceQuotationDocumentCode { get; set; }
    }
}
