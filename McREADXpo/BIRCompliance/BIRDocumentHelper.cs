using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public static class BIRDocumentHelper
    {
        public static void EnsureBIRCompliance(DocumentLog document, DocumentType docType)
        {
            if (docType.IsVoucher)
            {
                // Additional validation for voucher documents
                if (string.IsNullOrEmpty(document.SeriesNumber))
                    throw new BIRComplianceException("Voucher documents require series numbers");

                if (document.TransactionDate == default)
                    throw new BIRComplianceException("Transaction date is required");
            }
        }

        public static string GenerateBIRDocumentReference(DocumentType docType, BranchDocumentCounter branchCounter)
        {
            // Implement BIR-required document reference format
            return $"{docType.Prefix}-{branchCounter.LastSeries.ToString().PadLeft(branchCounter.NumDigits, '0')}";
        }
    }
}
