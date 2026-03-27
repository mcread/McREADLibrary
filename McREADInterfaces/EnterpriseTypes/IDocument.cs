using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enterprise.Types.GeneratedTypes.XPO;

namespace McREAD.Interfaces.EnterpriseTypes
{
    public interface IDocumentLog
    {
        DocumentLog GetByDocumentId(Int32 id, Session session = null);
        DocumentLog GetByDocNo(string docNo, Session session = null);
        string GetByDocNoByDocumentId(Int32 DocumentId, Session session = null);
        DocumentLog GetByReferenceDoc(int branchId, string docCode, string referenceDoc, Session session = null);
        DocumentLog GetByReferenceDoc2(int branchId, string docCode, string referenceDoc, Session session = null);
        int GetNextDocNo(String docCode, Int32 personnelId, DateTime transactionDate, Int32 branchId, Session session = null, int currentSeries = 0, string lastDocReference = null, string DocReference2 = null, string ForcedDocNo = null, bool IsSaveSeries = true);
        Int32 GetNextDocNo(String docCode, Personnel personnel, DateTime transactionDate, Int32 branchId, Session session, string lastDocReference = null);
        void ChangeDocumentInfo(int documentId, string transactionDate = null, int currentSeries = 0, string referenceDoc1 = null, string referenceDoc2 = null, string docCode = null, Session session = null);
        void CancelDocument(int documentId, Session session);


    }
}
