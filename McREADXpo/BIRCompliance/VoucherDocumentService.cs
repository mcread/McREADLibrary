using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class VoucherDocumentService
    {
        public void CreateVoucherDocument(VoucherHeader voucher, int userId, int? branchId)
        {
            var session = voucher.Session;
            var docType = session.Query<DocumentType>().First(dt => dt.IsVoucher && dt.DocCode == voucher.DocCode);

            var documentLog = new DocumentLog(session)
            {
                DocCode = docType.DocCode,
                TransactionDate = voucher.TransactionDate,
                Created = DateTime.Now,
                CreatedBy = userId,
                HostBranchId = branchId,
                CompanyId = voucher.CompanyId
            };

            var numberingService = new DocumentNumberingService(session);
            documentLog.SeriesNumber = numberingService.GetNextDocumentNumber(docType.DocCode, branchId);

            BIRDocumentHelper.EnsureBIRCompliance(documentLog, docType);
            documentLog.Save();

            // Link to voucher
            voucher.DocumentId = documentLog.DocumentId;
            voucher.Save();
        }
    }
}
