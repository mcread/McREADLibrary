using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;

namespace McREAD.Interfaces.EnterpriseTypes
{
    public interface IDocumentType
    {
        String GetDocNo(String docCode, string lastDocReference = null);
        String GetDocNo(DocumentType doctype, string lastDocReference = null);
        String GetNextDocNo(String docCode, int currentSeries = 0, bool IsDonotSaveSeries = false);
        String GetNextDocNo(ref DocumentType doctype, int suggestedNextSeries = 0);
        string GetNextDocReference();
        DocumentType Load(string docCode);
        DocumentType GetByDocCode(string docCode, Session session = null);
        bool IsDocumentCheckRequired(string docCode, Session session = null);
        String SetDocNo(String docCode, int currentSeries, string lastDocReference = null, bool IsSaveSeries = true);
        XPDataView GetLookUpDocumentTypes(bool IsVoucherOnly = false);


    }
}
