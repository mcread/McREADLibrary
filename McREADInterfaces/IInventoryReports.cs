using DevExpress.Xpo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    public interface IInventoryReports
    {
        void GenerateReportDocument(ReportData reportData);

        Task GenerateReportDocumentAsync(ReportData reportData, TaskCompletionSource<bool> previewShownTcs = null);

        void PrintIssuance(int DocumentId);

        void PreviewIssuance(int DocumentId);

        void PrintStatementOfAccount(int DocumentId, bool IsPreview = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false);

        void PrintPurchaseOrder(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false);

        void PrintBarcodeByPurchaseOrderDetailId(int purchaseOrderDetailId, bool IsViewOnly = true, bool IsDesign = false);

        void PrintBarcodeByPurchaseOrderId(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false);

        void PrintBarcodeByStockReceiptDetailId(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false);

        void PrintBarcodeSerialNumbers(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false);

        void PrintBarcodeSerialNumbers(int documentId, bool IsViewOnly = true, bool IsDesign = false);

        void PrintBarcodeByStockReceiptDocumentId(int documentId, bool IsViewOnly = true, bool IsDesign = false);

        void PrintStockReceipt(int DocumentId);

        void PrintPurchaseRequest(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsSuppressPreparedBySignature = false, bool IsSuppressApprovedBySignature = false, Session session = null);

        void PrintDeliveryReceipt(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null);

        void PrintCommercialDeliveryReceipt(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true, bool IsPrintPriceInfo = true);

        void PrintSalesOrder(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true);

        void PrintChargeInvoice(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true);

        void PrintCashSalesInvoice(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = false);

        void PreviewStockReceipt(int DocumentId);

        void PreviewSalesReturn(int DocumentId, bool IsPrint = false, bool IsDesign = false);

        Task DesignIssuance(int DocumentId);

        Task DesignStockReceipt(int DocumentId);

        Task DesignDeliveryReceipt(int DocumentId);


        void PrintStockRequest(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null);

    }
}
