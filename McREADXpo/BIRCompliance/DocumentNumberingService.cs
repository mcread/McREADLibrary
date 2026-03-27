using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class DocumentNumberingService0
    {
        private readonly object _lockObject = new object();

        public string GetNextNumber(string docCode, int? branchId)
        {
            lock (_lockObject)
            {
                // Implement thread-safe numbering
            }
        }
    }

    public class DocumentNumberingService
    {
        private readonly Session _session;

        public DocumentNumberingService(Session session)
        {
            _session = session;
        }


        public string GetNextDocumentNumber(string docCode, int? branchId)
        {
            if (branchId.HasValue)
            {
                var branchCounter = _session.Query<BranchDocumentCounter>()
                    .FirstOrDefault(b => b.DocCode == docCode && b.BranchId == branchId.Value);

                if (branchCounter != null)
                {
                    branchCounter.LastSeries++;
                    branchCounter.LastDocReference = BIRDocumentHelper.GenerateBIRDocumentReference(
                        GetDocumentType(docCode), branchCounter);
                    branchCounter.Save();
                    return branchCounter.LastDocReference;
                }
            }

            // Fallback to master document type
            var docType = GetDocumentType(docCode);
            docType.LastSeries++;
            docType.LastDocReference = $"{docType.Prefix}-{docType.LastSeries.ToString().PadLeft(docType.NumDigits, '0')}";
            docType.Save();
            return docType.LastDocReference;
        }
    }
}
