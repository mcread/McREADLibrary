using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class JournalHeader
    {
        public JournalHeader Load(Int32 JournalHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, JournalHeaderId) as JournalHeader;

        }

        public void CancelEntry()
        {
            this.IsCancelled = true;
            this.Save();
        }

        public JournalHeader GetByDocumentId(Int32 documentId)
        {
            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection JournalHeaderList = new XPCollection(new Session(), typeof(JournalHeader), CriteriaOperator.Parse(criteria));

            return JournalHeaderList[0] as JournalHeader;
        }

    }
}
