using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enterprise.Types.GeneratedTypes.XPO;

namespace McREAD.Interfaces
{
    public class ReportData
    {
        public DocumentType DocumentType { get; set; }
        public string ReportType { get; set; } // e.g., "CheckVoucher", "PurchaseOrder"
        public Dictionary<string, object> Parameters { get; set; } // Dynamic parameters
        public int CompanyId { get; set; } // To identify client-specific templates
        public int BranchId { get; set; }

    }


    public class DocumentData
    {
        public DocumentType DocumentType { get; set; }
        public string ReportType { get; set; } // e.g., "CheckVoucher", "PurchaseOrder"
        public Dictionary<string, object> Parameters { get; set; } // Dynamic parameters
        public int CompanyId { get; set; } // To identify client-specific templates
        public int BranchId { get; set; }
        public int DocumentId { get; set; }
        public int ActionTakenByPersonnelId { get; set; } = 0;
        public byte ActionTobeTakenId { get; set; } = 0;
        public DateTime ActionDate { get; set; }
        public string Remarks { get; set; }
    }
}
