using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public static class DocumentAuditExtensions
    {
        public static void LogDocumentChange(this DocumentLog document,
            string action,
            string changedBy,
            string changedFields = null)
        {
            var session = document.Session;
            var auditLog = new TransactionLog(session)
            {
                DocumentId = document.DocumentId,
                PersonnelId = Convert.ToInt32(changedBy),
                TransactionDate = DateTime.Now,
                Description = $"Document {document.DocCode}-{document.SeriesNumber} {action}",
                Action = action,
                FormCaption = "Document Management",
                MAC_Address = NetworkHelper.GetMacAddress()
            };

            if (!string.IsNullOrEmpty(changedFields))
            {
                auditLog.Description += $"\nChanged fields: {changedFields}";
            }

            auditLog.Save();
        }
    }
}
