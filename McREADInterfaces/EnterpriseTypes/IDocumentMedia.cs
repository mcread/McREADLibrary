using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.EnterpriseTypes
{
    public interface IDocumentMedia
    {
        XPCollection GetByDocumentId(int DocumentId, Session session = null);
        DocumentMedia GetByDocumentMediaId(int documentMediaId, Session session = null);
        DocumentMedia UpdateReferencedByDocumentIds(int? referencedByDocumentId, bool isRemove = false);

    }
}
