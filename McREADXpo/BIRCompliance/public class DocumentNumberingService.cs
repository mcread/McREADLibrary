using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class DocumentNumberingService
    {
        private readonly Session _session;

        public DocumentNumberingService(Session session)
        {
            _session = session;
        }

        public DocumentNumberResult GenerateDocumentNumber(DocumentNumberRequest request)
        {
            // Implement all numbering logic here
        }
    }

    public class DocumentNumberRequest
    {
        public string DocCode { get; set; }
        public int? BranchId { get; set; }
        public int? SuggestedSeries { get; set; }
        public bool SaveSeries { get; set; } = true;
        public string LastDocReference { get; set; }
    }

    public class DocumentNumberResult
    {
        public string DocumentNumber { get; set; }
        public string FullReference { get; set; }
        public int NextSeries { get; set; }
        public bool IsBranchSeries { get; set; }
    }
}
