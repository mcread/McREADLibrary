using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class VoucherProcessingService
    {
        public void ProcessVoucher(VoucherHeader voucher, int userId)
        {
            // Document creation
            var docService = new VoucherDocumentService();
            docService.CreateVoucherDocument(voucher, userId, voucher.HostBranchId);

            // BIR-specific processing
            if (voucher.IsTaxRelevant)
            {
                var birLogger = new BIRVoucherLogger();
                birLogger.LogTaxRelevantChanges(voucher);
            }

            // Audit trail
            voucher.LogVoucherModification("Create", userId);
            DocumentLog.Find(voucher.Session, voucher.DocumentId)
                .LogDocumentChange("Voucher Created", userId.ToString());
        }
    }
}
